# ADR-008: Estratégia de Persistência — EF Core com PostgreSQL
**Status:** 🟡 Proposed  
**Data:** 2025-08-31

## Contexto
Precisamos definir a estratégia de persistência para entities do domínio, incluindo tecnologia, patterns e testes.

## Decisão proposta
Adotar **EF Core** como ORM principal com:
- **PostgreSQL** como database de produção
- **InMemory** database para testes unitários
- **BaseRepository<T>** pattern para operações comuns
- **Unit of Work** para transações e coordenação
- **Async patterns** por padrão (Task-based)
- **Soft delete** automático nos filtros

## O que fica fora / evitado
- **Dapper** (complexidade extra desnecessária para MVP)
- **SQL Server** (PostgreSQL mais adequado para cloud/containers)
- **NoSQL** (estrutura relacional adequada para domínio atual)
- **Sync methods** (async por padrão para escalabilidade)

## Racional (curto)
- EF Core oferece produtividade com type safety
- PostgreSQL: open source, performático, cloud-friendly
- InMemory para testes rápidos sem infraestrutura
- BaseRepository reduz boilerplate e padroniza queries
- UoW garante consistência transacional

## Consequências
**+** Produtividade alta; type safety; migrations automáticas; testabilidade  
**–** Overhead do ORM; curva de aprendizado EF; dependência externa

## Stack técnico
**Produção:**
- EF Core + PostgreSQL
- Connection pooling
- Migrations automáticas
- Performance logging

**Testes:**
- EF Core InMemory provider
- Test databases isolados
- Seed data automático

**Patterns:**
- Repository pattern com BaseRepository
- Unit of Work para transações
- Specification pattern para queries complexas
