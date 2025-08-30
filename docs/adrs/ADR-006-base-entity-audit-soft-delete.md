# ADR-006: BaseEntity with Audit and Soft Delete

**Status:** 🟡 Proposed  
**Data:** 2025-08-29

## Contexto

Precisamos definir a estrutura base para todas as entities do domínio. As entities precisam de identidade única, rastreamento de mudanças e capacidade de exclusão lógica para suportar funcionalidades de auditoria e recuperação de dados.

## Opções Consideradas

### Opção 1: Entity Simples
- Apenas Id como identificador
- Sem audit trail
- Hard delete apenas

### Opção 2: Entity com Audit Básico
- Id + CreatedAt/UpdatedAt
- Sem soft delete
- Touch manual para updates

### Opção 3: Entity Completa (RECOMENDADA)
- Id auto-gerado + audit trail completo
- Soft delete com restore
- Touch para updates manuais
- Timestamps UTC para consistência

## Critérios de Decisão

**Funcionalidade:**
- Rastreabilidade de mudanças (auditoria)
- Recuperação de dados excluídos
- Identificação única global
- Consistência temporal (timezone)

**Arquitetura:**
- Reutilização em todas entities
- Padrão consistente no domínio
- Preparação para sistemas distribuídos
- Facilidade de implementação

**Performance:**
- Overhead de storage aceitável
- Queries eficientes com filtros
- Memory footprint controlado

## Decisão

**PENDENTE** - Implementar BaseEntity com audit trail completo e soft delete.

**Recursos propostos:**
- Id como Guid auto-gerado
- CreatedAt/UpdatedAt timestamps
- Touch() para updates manuais
- SoftDelete()/Restore() para exclusão lógica
- DateTime.UtcNow para consistência
- Equality por Id + tipo da entity

## Consequências

### Positivas
- Audit trail automático em todas entities
- Capacidade de recovery de dados
- Consistência temporal e de identidade
- Base sólida para funcionalidades futuras

### Negativas
- Overhead de 3 DateTime por entity
- Complexidade adicional nas queries (filtrar IsDeleted)
- Guid consome mais memória que int

## Implementação

### Critérios de Aceitação
- Auto-generation de Id e timestamps
- Touch atualiza UpdatedAt corretamente
- Soft delete funciona com restore
- Equality funciona por Id entre mesmo tipo
- Testes cobrem todos os cenários
