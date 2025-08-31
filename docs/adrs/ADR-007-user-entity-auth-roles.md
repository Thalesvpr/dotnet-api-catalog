# ADR-007: User Entity — autenticação com roles
**Status:** 🟡 Proposed  
**Data:** 2025-08-29

## Contexto
Precisamos de uma entidade User para autenticação básica com controle de acesso por roles (User/Admin).

## Decisão proposta
Implementar **User Entity** com:
- `Email` (value object) como identificação única
- `Password` (value object) para autenticação
- `UserRole` enum (User, Admin) para autorização
- Herança de `BaseEntity` (audit + soft delete)
- Validação de argumentos obrigatórios

## O que fica fora / evitado
- **Change password** por ora (implementar depois se necessário)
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
- User criado com Email + Password + Role default (User)
- Construtor alternativo com Role específico (Admin)
- Validação de argumentos nulos
- Herda comportamentos de BaseEntity (Id, timestamps, soft delete)
- Equality por Id (via BaseEntity)