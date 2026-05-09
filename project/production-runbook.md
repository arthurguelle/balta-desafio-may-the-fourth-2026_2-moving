# Runbook de Producao

## Objetivo
Subir API + Frontend + Postgres em containers com um comando.

## Arquivos de suporte
1. compose.production.yml
2. backend/Moving.Api/Dockerfile
3. frontend/Moving.Frontend/Dockerfile
4. frontend/Moving.Frontend/nginx.conf
5. .dockerignore

## Pre-requisitos
1. Docker Desktop ativo
2. Engine Linux funcional
3. Porta 5080 livre para API
4. Porta 8088 livre para Frontend
5. Porta 5432 livre para Postgres

## Subida
```powershell
docker compose -f compose.production.yml up -d --build
```

## Verificacao
1. API: http://localhost:5080/health
2. Frontend: http://localhost:8088
3. Postgres: localhost:5432

## Derrubar ambiente
```powershell
docker compose -f compose.production.yml down
```

## Derrubar ambiente e volume de dados
```powershell
docker compose -f compose.production.yml down -v
```

## Ajustes de ambiente
Use variaveis do .env.example para customizar:
1. POSTGRES_DB, POSTGRES_USER, POSTGRES_PASSWORD
2. LMSTUDIO__BASEURL, LMSTUDIO__MODEL, LMSTUDIO__APIKEY
3. RAG__EMBEDDINGDIMENSIONS, RAG__TOPK, RAG__MINSCORE

## Troubleshooting
1. Se Docker retornar erro 500 no daemon: reinicie Docker Desktop e troque para Linux Containers.
2. Se a API responder 500 em /api/*: confirme que Postgres subiu e aceitou conexoes.
3. Se consulta IA estiver fraca: ajustar RAG__MINSCORE e validar LM Studio.
