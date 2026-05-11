using Moving.Ai;
using Moving.Application;
using Moving.Application.Abstractions;
using Moving.Application.Contracts;
using Moving.Infra;

var builder = WebApplication.CreateBuilder(args);

var httpPort = builder.Configuration["API_HTTP_PORT"] ?? "5080";
var httpsPort = builder.Configuration["API_HTTPS_PORT"] ?? "7080";
builder.WebHost.UseUrls($"http://0.0.0.0:{httpPort}", $"https://0.0.0.0:{httpsPort}");

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
	options.AddPolicy("FrontendDev", policy =>
	{
		policy
			.SetIsOriginAllowed(origin =>
			{
				if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
				{
					return false;
				}

				return uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
					|| uri.Host.Equals("127.0.0.1");
			})
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});

builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfra(builder.Configuration);
builder.Services.AddAi(builder.Configuration);

var app = builder.Build();

app.UseCors("FrontendDev");

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
	try
	{
		var inventoryService = scope.ServiceProvider.GetRequiredService<IInventoryService>();
		await inventoryService.InitializeAsync(CancellationToken.None);
	}
	catch (Exception ex)
	{
		app.Logger.LogWarning(ex, "Inicializacao do schema falhou. Verifique o Postgres antes de usar os endpoints de dados.");
	}
}

app.MapGet("/", () => Results.Ok(new { service = "moving-api", status = "online" }));
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/boxes", async (IInventoryService service, CancellationToken ct) =>
{
	var result = await service.GetBoxesAsync(ct);
	return Results.Ok(result);
});

app.MapGet("/api/items", async (IInventoryService service, CancellationToken ct) =>
{
	var result = await service.GetItemsAsync(ct);
	return Results.Ok(result);
});

app.MapPost("/api/items", async (AddItemRequest request, IInventoryService service, CancellationToken ct) =>
{
	try
	{
		var item = await service.AddItemAsync(request, ct);
		return Results.Created($"/api/items/{item.Id}", item);
	}
	catch (ArgumentException ex)
	{
		return Results.BadRequest(new { error = ex.Message });
	}
});

app.MapPost("/api/query", async (AskLocationRequest request, IInventoryService service, CancellationToken ct) =>
{
	var response = await service.AskLocationAsync(request, ct);
	return Results.Ok(response);
});

app.Run();
