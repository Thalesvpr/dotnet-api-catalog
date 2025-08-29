# ADR-001: Arquitetura Pragmática Root-Level

**Status:** ✅ Aceito  
**Data:** 2025-08-28

## Decisão

Estrutura pragmática na raiz do repositório:

```
dotnet-api-catalog/
├── Domain/                # Entidades, VOs, Interfaces
├── Application/           # Services, DTOs, Validators  
├── Infrastructure/        # EF Core, Repositories
├── Presentation/          # Controllers, API, Middleware
├── UnitTests/            # Testes unitários
└── docs/                 # Documentação, ADRs
```

**Tecnologias:**
- **.NET 9.0** - versão mais recente
- **Clean Architecture** simplificada (4 camadas)
- **TDD-first** como metodologia

## Justificativa

- **Produtividade > Purismo:** Foco em entregar valor
- **Menos fricção:** Paths curtos e diretos
- **Padrão conhecido:** Time se adapta rapidamente
- **Portfolio-ready:** Demonstra pragmatismo técnico