# Plano Incremental — Contratos de Sinistros

## Fase 0 — Diagnóstico e alinhamento
- [x] Levantar estado atual do repositório.
- [x] Definir convenções operacionais no `AGENTS.md`.
- [x] Publicar plano incremental com milestones, entregáveis e critérios.

## Fase 1 — MVP (TDD + CI local)
### Milestone 1: Esqueleto da solução
- [x] Criar solution .NET 8 com projetos `Domain`, `Application`, `Infrastructure`, `Web`, `UnitTests`, `IntegrationTests`.
- [x] Adicionar referências entre camadas respeitando Clean Architecture.
- [x] Configurar padrões base: nullable, analyzers, style, Directory.Build.props.

### Milestone 2: Infra local
- [x] Criar `docker-compose` com PostgreSQL (e pgAdmin opcional).
- [ ] Configurar EF Core + migrations + inicialização local.
- [x] Script de bootstrap local (`make`/`bash`) para subir ambiente + rodar testes.

### Milestone 3: Identidade e segurança base
- [ ] Implementar login/logout + emissão de JWT e refresh token.
- [ ] RBAC com perfis `Admin`, `Operador`, `Auditor`.
- [ ] Cobrir autenticação/autorização com testes unitários e integração.

### Milestone 4: Contratos de Sinistros
- [ ] Entidade `ContratoSinistro` + regras de domínio.
- [ ] Casos de uso CRUD com validação.
- [ ] Listagem com filtros (status, período, texto, tags, prioridade) e paginação server-side.
- [ ] Endpoints `/v1/contracts` com DTOs e `ProblemDetails`.

### Milestone 5: Workflow + auditoria
- [ ] Implementar máquina de estados (`Draft`, `EmAnalise`, `EmAprovacao`, `Aprovado`, `Rejeitado`, `Encerrado`).
- [ ] Garantir transições válidas + idempotência.
- [ ] Registrar trilha de auditoria completa (quem/quando/o quê).

### Milestone 6: Documentos
- [ ] Upload/download seguro com validação de tipo e tamanho.
- [ ] Armazenamento local seguro com abstração para futura troca por S3.
- [ ] Vínculo de documento ao contrato + eventos de auditoria.

### Milestone 7: Qualidade e CI local
- [ ] Testes unitários e integração mínimos cobrindo fluxos críticos.
- [ ] Pipeline local (build + test + lint/analyzers).
- [ ] README com comandos de execução e troubleshooting.

## Fase 2 — Hardening (pré-produção)
- [ ] Rate limiting em endpoints sensíveis.
- [ ] Security headers e políticas de segurança.
- [ ] Sanitização/validação de entrada e proteção contra vetores comuns.
- [ ] Health checks e readiness/liveness.
- [ ] Serilog estruturado com `correlationId` e mascaramento de PII.
- [ ] Estratégia de retenção/exclusão lógica (LGPD).
- [ ] Scripts de migração e seed para ambientes.
- [ ] ADRs essenciais de arquitetura/segurança.

## Fase 3 — IA + n8n (após MVP estável)
- [ ] Versionar prompts em `/prompts`.
- [ ] Endpoint de resumo de contrato com guardrails anti-alucinação.
- [ ] Webhook n8n ao entrar em `EmAprovacao`.
- [ ] Reprocessamento idempotente de falhas em job.
- [ ] Testes de contrato para integrações sem dados sensíveis.

## Critérios de pronto por milestone
1. Build e testes verdes.
2. Sem regressão de segurança.
3. Logs e auditoria adequados.
4. Documentação atualizada.
