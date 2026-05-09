# Moving Control Deck

Projeto Fullstack + IA do desafio May The Fourth 2026.

Objetivo:
1. Cadastrar objetos em caixas numeradas.
2. Perguntar em linguagem natural onde um objeto foi guardado.
3. Receber a resposta com a caixa correta e destaque visual no frontend.

## Arquitetura

Estrutura principal:
1. backend
- Moving.Api: Minimal API em .NET 10
- Moving.Application: regras de aplicação
- Moving.Core: entidades de dominio
- Moving.Infra: persistencia Postgres e busca semantica
- Moving.Ai: integracao com LM Studio para embeddings

2. frontend
- Moving.Frontend: Blazor WebAssembly

3. database
- scripts SQL e inicializacao de banco

4. project
- documentacao de planejamento, Figma e refinamento de prompt

## Pre-requisitos

1. .NET SDK 10
2. Docker Desktop com engine Linux ativo
3. LM Studio ativo em http://localhost:1234/v1 (opcional para embeddings reais)

## Variaveis de ambiente

Use .env.example como base.

Campos principais:
1. APP_ENV
2. CONNECTIONSTRINGS__DEFAULT
3. LMSTUDIO__BASEURL
4. LMSTUDIO__MODEL
5. LMSTUDIO__APIKEY
6. RAG__EMBEDDINGDIMENSIONS
7. RAG__TOPK
8. RAG__MINSCORE

## Execucao local

1. Subir Postgres

```powershell
docker compose up -d
```

2. Subir API

```powershell
dotnet run --project backend/Moving.Api/Moving.Api.csproj
```

3. Subir Frontend

```powershell
dotnet run --project frontend/Moving.Frontend/Moving.Frontend.csproj
```

4. Acessar
1. Swagger API: http://localhost:5080/swagger
2. Frontend: URL exibida pelo dotnet run do Blazor

## Endpoints principais

1. GET /api/boxes
2. GET /api/items
3. POST /api/items
4. POST /api/query

Exemplo de cadastro:

```json
{
  "name": "Carregador do notebook",
  "description": "USB-C cinza",
  "boxNumber": 7
}
```

Exemplo de pergunta:

```json
{
  "question": "Em qual caixa esta o carregador do notebook?"
}
```

## RAG e IA

1. Embeddings sao solicitados ao LM Studio via endpoint /embeddings.
2. Se LM Studio estiver indisponivel, o sistema usa fallback deterministico para nao bloquear o fluxo.
3. A recuperacao semantica usa similaridade de cosseno em embeddings salvos no Postgres.

## Prototipo Figma

Arquivos na pasta project:
1. figma-prototype-brief.md
2. figma-design-tokens.json
3. figma-handoff.md

## Observacoes de operacao

1. A API inicia mesmo sem banco disponivel, mas os endpoints de dados exigem Postgres online.
2. Em caso de erro Docker API 500 no Windows, reinicie o Docker Desktop e confirme o contexto desktop-linux.

## Proximos passos

1. Pipeline de testes de integracao automatizados.
2. Melhoria da busca semantica com pgvector nativo.

## Build e Container (Producao)

Subida completa com build de imagens:

```powershell
docker compose -f compose.production.yml up -d --build
```

Endpoints esperados:
1. Frontend: http://localhost:8088
2. API health: http://localhost:5080/health

Encerrar ambiente:

```powershell
docker compose -f compose.production.yml down
```

Runbook detalhado:
1. project/production-runbook.md
