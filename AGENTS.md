# AGENTS.md — Contratos de Sinistros

Este documento define regras operacionais para agentes/colaboradores que atuam neste repositório.

## Objetivo do projeto
Construir uma aplicação web para gestão de ciclo de vida de Contratos de Sinistros com foco em:
- baixo custo e boa performance;
- segurança e LGPD por padrão;
- observabilidade mínima (logs, métricas, tracing básico);
- UX simples e rápida;
- base preparada para IA e automações (n8n) após estabilização do MVP.

## Stack alvo (padrão)
- Backend: .NET 8 (ASP.NET Core Web API)
- Arquitetura: Clean Architecture (Domain/Application/Infrastructure/Web)
- Banco: PostgreSQL
- Jobs: BackgroundService (migrar para Hangfire se necessário)
- Auth: JWT + refresh token + RBAC por roles/claims
- Armazenamento de arquivos: filesystem local seguro no MVP (com abstração para S3)

## Processo de trabalho obrigatório
1. Trabalhar em pequenos passos: planejamento -> implementação -> testes -> hardening -> documentação.
2. TDD por padrão: adicionar/ajustar testes antes de alterar regra de negócio.
3. Cada commit deve estar "production-ready": build, testes e validações de qualidade passando.
4. Refatoração contínua: evitar arquivos gigantes, duplicação e acoplamento excessivo.
5. Preferir simplicidade e custo baixo; evitar over-engineering no MVP.

## Estrutura esperada da solução
- `src/Domain`
- `src/Application`
- `src/Infrastructure`
- `src/Web`
- `tests/UnitTests`
- `tests/IntegrationTests`
- `docs/` (ADRs, decisões, runbooks)
- `prompts/` (fase IA)

## Requisitos funcionais (MVP)
1. Autenticação/autorização com perfis `Admin`, `Operador`, `Auditor`.
2. CRUD de Contratos com filtros e paginação server-side.
3. Workflow de status com transições válidas e auditoria.
4. Upload/download seguro de documentos e vínculo com contrato.
5. Auditoria completa (quem, quando, o quê mudou), por contrato e por usuário.

## Requisitos não funcionais obrigatórios
- Segurança: SQL injection, XSS, CSRF (quando aplicável), SSRF, path traversal e open redirect mitigados.
- Rate limiting em endpoints sensíveis (login/upload/webhooks).
- Security headers (HSTS, CSP quando aplicável, X-Content-Type-Options, etc.).
- Segredos apenas por variável de ambiente.
- LGPD: minimização de PII, masking de PII em logs, retenção/exclusão lógica preparada.
- Observabilidade: logs estruturados com `correlationId`, health checks.
- Performance: paginação server-side, índices e prevenção de N+1.

## Review guidelines (obrigatório em PR/code review)
1. **Auth em toda rota**: endpoints não públicos devem exigir autenticação e role/claim adequada.
2. **Não logar PII**: nenhum log deve expor CPF, e-mail completo, telefone completo, documentos sensíveis ou payload bruto de anexos.
3. **Validação de upload**: validar extensão/MIME, tamanho máximo, nome seguro, path seguro e varredura opcional futura.
4. **Auditoria obrigatória**: toda mudança relevante em contrato/status/documento deve gerar evento de auditoria.
5. **Validação de entrada**: usar validações explícitas (FluentValidation) e retornar `ProblemDetails` em erros.
6. **Idempotência**: comandos críticos (mudança de status, upload, webhook) devem ser idempotentes.
7. **Segurança por padrão**: sem secrets em código, sem desabilitar TLS/validações, sem bypass de autorização.
8. **Testes**: alteração de regra de negócio sem teste correspondente deve ser bloqueada.
9. **Observabilidade**: novos fluxos devem incluir logs estruturados e correlação.
10. **Documentação atualizada**: README/docs/ADRs devem refletir decisões e comandos de execução.

## Roadmap macro
- **Fase 0**: diagnóstico + plano + convenções.
- **Fase 1 (MVP)**: solução .NET, auth/RBAC, contratos, workflow/auditoria, documentos, testes e CI local.
- **Fase 2 (Hardening)**: rate limiting, headers, sanitização, health checks, migrações/seed, docs.
- **Fase 3 (IA + n8n)**: prompts versionados, endpoint de resumo, webhooks idempotentes, testes de contrato.

## Definition of Done (por feature)
- Testes unitários/integração relevantes passando.
- Pipeline local verde.
- Sem alertas críticos de segurança introduzidos.
- Logs estruturados sem PII.
- Documentação atualizada.
