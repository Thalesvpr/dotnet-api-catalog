# ADR-007: User Entity — autenticação com roles
**Status:** ✅ Accepted  
**Data:** 2025-08-29

## Contexto
Precisamos de uma entidade User para autenticação básica com controle de acesso por roles (User/Admin).

## Decisão
Implementado **User Entity** com:
- `Email` (value object) como identificação única
- `Password` (value object) para autenticação
- `UserRole` enum (User, Admin) para autorização
- Herança de `BaseEntity` (audit + soft delete)
- Validação de argumentos obrigatórios
- **Comportamentos de domínio rico** com Touch automático

## Comportamentos de domínio rico
**Operações com Touch automático:**
- `ChangePassword(Password)` — altera senha + auditoria
- `PromoteToAdmin()` — eleva para admin + auditoria
- `SetRole(UserRole)` — define role específico + auditoria

**Queries de estado:**
- `IsAdmin()` — verifica se é admin
- `CanPerformAdminActions()` — business rule para autorização
- `HasRole(UserRole)` — verifica role específico

**Lifecycle:**
- `Deactivate()` — MarkAsDeleted + Touch
- `Reactivate()` — Restore + Touch

## O que fica fora / evitado
- **Multiple roles** (enum simples suficiente para MVP)
- **Email verification** (fora do escopo de login básico)
- **Profile data** (nome, avatar, etc - implementar quando necessário)

## Racional (curto)
- Email como identificação única natural
- Role enum simples para controle de acesso básico
- Herança de BaseEntity para audit trail automático
- Validação fail-fast nos construtores

## Consequências
**+** Base sólida para autenticação; roles para autorização; audit trail automático  
**–** Estrutura simples pode precisar evoluir; sem features avançadas de usuário

## Critérios de aceitação
**Criação:**
- User criado com Email + Password + Role default (User)
- Validação de argumentos nulos

**Comportamentos:**
- Todas operações de mudança fazem Touch automático
- Queries de estado funcionam corretamente

**Herança:**
- Herda comportamentos de BaseEntity (Id, timestamps, soft delete)
- Equality por Id (via BaseEntity)

## Implementação realizada
**Criação:**
- ✅ User criado com Email + Password + Role default (User)
- ✅ Validação de argumentos nulos

**Comportamentos:**
- ✅ PromoteToAdmin() com Touch automático
- ✅ SetRole(UserRole) com Touch automático  
- ✅ ChangePassword(Password) com Touch automático
- ✅ IsAdmin() query method
- ✅ Deactivate() com MarkAsDeleted + Touch
- 🟡 Reactivate() (pendente se necessário)
- 🟡 CanPerformAdminActions() (pendente se necessário)
- 🟡 HasRole(UserRole) (pendente se necessário)

**Herança:**
- ✅ Herda comportamentos de BaseEntity (Id, timestamps, soft delete)
- ✅ Equality por Id (via BaseEntity)

**Commits:** feat (User) [GREEN] - construtor, PromoteToAdmin, SetRole, ChangePassword, IsAdmin, Deactivate