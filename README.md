# CleanArchitecture_NET5

POC de gestão de Contratos de Sinistros em Clean Architecture.

## Estrutura
- `src/Domain`: regras de domínio
- `src/Application`: casos de uso e contratos
- `src/Infrastructure`: persistência/integrações
- `src/Web`: API ASP.NET Core
- `tests/UnitTests`: testes unitários
- `tests/IntegrationTests`: testes de integração

## Pré-requisitos
- .NET SDK 8+
- Docker (opcional para PostgreSQL local)

## Executar banco local
```bash
docker compose up -d postgres
```

## Rodar build e testes
```bash
./scripts/test.sh
```

## Status atual
Primeiro incremento de implementação:
- bootstrap da solução .NET 8;
- entidade de domínio `Contract` com workflow de status e regra de transição;
- testes unitários do workflow e teste de integração smoke;
- docker-compose com PostgreSQL.
