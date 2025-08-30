# ADR-006: BaseEntity — auditoria (UTC) e soft delete
**Status:** ✅ Accepted  
**Data:** 2025-08-29

## Contexto
Precisamos de uma base única para entidades com identidade estável, rastreio de mudanças e exclusão reversível.

## Decisão
Adotado **BaseEntity** com:
- `Id` (`Guid`) auto-gerado
- `CreatedAt`/`UpdatedAt` em **UTC**
- `Touch()` para atualizar `UpdatedAt`
- `MarkAsDeleted()` / `Restore()` com flag (`IsDeleted`)
- Igualdade por **Id + tipo** da entidade

## O que fica fora / evitado
- **Hard delete** por padrão (apenas em rotas administrativas específicas)
- `DateTime.Now` (sempre **UTC**)
- Id incremental (`int`) como padrão (usar `Guid` por distribuição)
- Lógica de auditoria duplicada em cada entidade (centralizar na base)

## Racional (curto)
- Auditoria e recuperação são requisitos recorrentes
- UTC evita inconsistências de timezone
- `Guid` simplifica cenários distribuídos e merges entre bancos
- Centralizar reduz divergência e bugs de implementação

## Consequências
**+** Trilha de auditoria uniforme; recuperação pós-exclusão; consistência temporal  
**–** Precisa filtrar `IsDeleted` nas queries; leve overhead de campos extras

## Implementação realizada
- ✅ `Id` e timestamps gerados automaticamente
- ✅ `Touch()` atualiza `UpdatedAt`
- ✅ `MarkAsDeleted()`/`Restore()` alteram estado corretamente
- 🟡 Igualdade por `Id + tipo` (em desenvolvimento)
- ✅ Testes cobrindo criação, toque, soft delete, restore

**Commits:** feat (BaseEntity) [GREEN] - auto-generation, Touch, MarkAsDeleted, Restore

## Próximos passos
- Finalizar igualdade por Id + tipo
- Implementar User entity como prova de conceito
- Documentar padrão de queries com filtro `IsDeleted`