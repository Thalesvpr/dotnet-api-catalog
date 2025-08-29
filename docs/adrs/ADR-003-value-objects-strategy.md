# ADR-003: Domain Value Objects Strategy

**Status:** ✅ Aceito  
**Data:** 2025-08-28

## Decisão

**Implementação de Value Objects imutáveis para garantir consistência do domínio:**

### 🎯 **Value Objects Core**

Três Value Objects fundamentais para o domínio:

1. **Email** - Identificação e autenticação
2. **Money** - Valores monetários com validação  
3. **ProductName** - Nomes de produtos com regras de negócio

### 📋 **Princípios dos Value Objects**

- **Imutabilidade:** Readonly properties, sem setters
- **Validação no construtor:** Fail-fast principle
- **Equality por valor:** Override Equals/GetHashCode
- **Self-validation:** Não aceita estados inválidos
- **Exceptions para falhas:** ArgumentException/ArgumentNullException

## Sub-ADRs: Especificações por Value Object

### ADR-003.1: Email Value Object

**Responsabilidade:** Garantir emails válidos no sistema

**Validação:**
- Not null/empty/whitespace
- Contém '@' symbol  
- Formato básico: algo@dominio
- Máximo 254 caracteres (RFC compliant)

**API:**
```csharp
var email = new Email("admin@catalog.com");
string value = email.Value; // readonly
```

**Uso principal:** JWT claims, user identification

---

### ADR-003.2: Money Value Object

**Responsabilidade:** Representar valores monetários com precisão

**Validação:**
- Amount > 0 (não aceita valores negativos/zero)
- Currency não nulo (default "BRL")
- Precisão decimal (2 casas decimais)
- Range válido: 0.01 a 1,000,000.00

**API:**
```csharp
var price = new Money(99.99m, "BRL");
decimal amount = price.Amount; // readonly
string currency = price.Currency; // readonly
```

**Operadores:** +, -, ==, != (same currency)

**Uso principal:** Product prices, order totals

---

### ADR-003.3: ProductName Value Object

**Responsabilidade:** Nomes de produtos com regras de negócio

**Validação:**
- Not null/empty/whitespace
- Trim automático
- Mínimo 1 caractere, máximo 200
- Sem caracteres especiais perigosos (<, >, &)
- Capitalização automática (primeira letra maiúscula)

**API:**
```csharp
var name = new ProductName("iphone 15 pro");
string value = name.Value; // "iPhone 15 Pro" (formatted)
```

**Uso principal:** Product entity, search, display

## Justificativa

### ✅ **Por que Value Objects?**

1. **Type Safety:** Evita primitive obsession (string, decimal everywhere)
2. **Domain Expressiveness:** Email vs string é mais claro  
3. **Validation Centralized:** Regras em um lugar só
4. **Immutability:** Thread-safe, sem side effects
5. **Rich Domain Model:** DDD best practice

### ✅ **Por que essas validações específicas?**

- **Email simples:** Demo-friendly, não RFC completo
- **Money positivo:** Business rule (não vendemos produtos grátis)
- **ProductName formatado:** UX consistency, search-friendly

## Trade-offs

### 👍 **Vantagens**
- **Bugs prevented:** Invalid states impossible
- **Code clarity:** Intent explicit in types
- **Reusability:** Same validation everywhere
- **Testing easier:** Isolated validation logic

### 👎 **Desvantagens**
- **More classes:** More files to maintain
- **Performance overhead:** Object creation vs primitives
- **Learning curve:** Team needs to understand VO concept
- **Serialization complexity:** JSON/EF mapping needed

## Implementation Guidelines

### Padrão de construção:
```csharp
public class ValueObjectName
{
    public string/decimal/etc Value { get; }
    
    public ValueObjectName(input)
    {
        // Validation logic
        // Throw if invalid
        Value = processedInput;
    }
    
    // Equality members
    // ToString override
}
```

### Testes obrigatórios:
- Valid input → Success
- Invalid input → Exception  
- Equality by value
- Immutability verified

### Commits esperados:
- `test: red Email should validate format`
- `feat: green Email value object with validation`  
- `refactor: extract Email validation constants`

