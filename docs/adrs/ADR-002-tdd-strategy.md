# ADR-002: Estratégia TDD-First Obrigatória

**Status:** ✅ Aceito  
**Data:** 2025-08-28

## Decisão

**TDD-First obrigatório com ciclo rigoroso:**

### 🔴 **Ciclo TDD**
```
RED → GREEN → REFACTOR (com commits específicos)
```

### 📁 **Organização dos Testes**
```
UnitTests/
├── Domain/
│   ├── Entities/
│   ├── ValueObjects/        # Email, Money, ProductName
│   └── Services/
└── Application/
    ├── Services/
    └── Validators/
```

### 🛠️ **Stack de Testes**
- **xUnit** - Test runner padrão .NET
- **FluentAssertions** - Asserts expressivos
- **Moq** - Mocking framework

### 📊 **Cobertura**
- **80% line coverage** no core (Domain + Application)

## Convenção de Commits
- `test: red ProductValidator should validate empty name`
- `feat: green implement validation logic`
- `refactor: extract validation constants`
