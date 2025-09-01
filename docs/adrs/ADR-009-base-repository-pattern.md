# ADR-009: BaseRepository Pattern — interface genérica para entities
**Status:** 🟡 Proposed  
**Data:** 2025-08-31

## Contexto
Precisamos padronizar operações de persistência para todas as entities com BaseEntity, evitando duplicação de código.

## Decisão proposta
Implementar **BaseRepository<T>** com:
- **IBaseRepository<T>** interface genérica onde T : BaseEntity
- **Operações CRUD** padrão (GetById, GetAll, Add, Update, Delete)
- **Soft delete automático** - filtro IsDeleted = false por padrão
- **Async methods** para todas as operações
- **Specification pattern** para queries complexas
- **Paginação** built-in para grandes datasets

## O que fica fora / evitado
- **Sync methods** (apenas async para consistência)
- **Hard delete** público (apenas soft delete exposto)
- **Raw SQL** no repositório base (usar specifications)
- **Eager loading** automático (configurar por necessidade)

## Racional (curto)
- Reduz boilerplate em repositórios específicos
- Garante consistência no tratamento de soft delete
- Specification permite queries complexas sem quebrar encapsulamento
- Async por padrão melhora scalabilidade

## Consequências
**+** Menos código duplicado; comportamento consistente; queries type-safe  
**–** Abstração pode esconder otimizações específicas; overhead em queries simples

## Interface proposta
**Generic constraint `where T : BaseEntity`:**
- Garante que todas entities têm Id, timestamps e IsDeleted
- Permite filtro automático IsDeleted = false sem reflection
- Type safety em operações de GetById(Guid id)
- Habilita Touch() automático em UpdateAsync
- Reutiliza equals/hashcode por Id da BaseEntity