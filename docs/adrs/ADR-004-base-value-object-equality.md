# ADR-004: BaseValueObject Equality Strategy

**Status:** ✅ Aceito  
**Data:** 2025-08-29

## Decisão

**Implementação de igualdade por valor no BaseValueObject para todos os Value Objects do domínio:**

### 🎯 **Objetivo**

Centralizar a lógica de comparação por valor em uma classe base abstrata, garantindo que todos os Value Objects implementem igualdade de forma consistente e correta.

### 📋 **Implementação**

**BaseValueObject como classe abstrata:**
```csharp
public abstract class BaseValueObject
{
    protected abstract IEnumerable<object> GetEqualityComponents();
    
    public override bool Equals(object obj);
    public override int GetHashCode();
    public static bool operator ==(BaseValueObject left, BaseValueObject right);
    public static bool operator !=(BaseValueObject left, BaseValueObject right);
}
```

**Pattern de implementação nos Value Objects:**
```csharp
public class Email : BaseValueObject
{
    public string Value { get; }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
```

### 🔧 **Especificações Técnicas**

**GetEqualityComponents:**
- Método abstrato que cada VO implementa
- Retorna os valores que definem a igualdade
- Usar `yield return` para cada propriedade relevante

**Equals Override:**
- Comparação por referência (same instance) → true
- Comparação com null → false  
- Comparação com tipo diferente → false
- Comparação sequencial dos components

**GetHashCode Override:**
- Combinação dos hash codes dos components
- Usar algoritmo estável e performático
- Objetos iguais → mesmo hash code

**Operadores == e !=:**
- Delegam para método Equals
- Tratam casos de null adequadamente

## Justificativa

### ✅ **Por que centralizar no BaseValueObject?**

1. **DRY Principle:** Evita duplicação de lógica de igualdade
2. **Consistency:** Todos VOs seguem mesmo padrão
3. **Maintainability:** Mudanças na lógica em um lugar só
4. **Correctness:** Implementação testada e validada
5. **Developer Experience:** Menos boilerplate nos VOs

### ✅ **Por que GetEqualityComponents pattern?**

- **Flexibility:** Cada VO define seus próprios critérios
- **Simplicity:** Implementação clara com yield return
- **Performance:** Lazy evaluation, para quando necessário
- **Extensibility:** Fácil adicionar novos componentes

## Casos de Uso

### **Email Equality:**
```csharp
var email1 = new Email("user@domain.com");
var email2 = new Email("user@domain.com");
email1.Equals(email2); // true
email1 == email2;      // true
```

### **Money Equality:**
```csharp
var money1 = new Money(99.99m, "BRL");
var money2 = new Money(99.99m, "BRL");
var money3 = new Money(99.99m, "USD");
money1 == money2; // true (same amount, same currency)
money1 == money3; // false (different currency)
```

### **Collections/Sets Usage:**
```csharp
var emailSet = new HashSet<Email>();
emailSet.Add(new Email("user@domain.com"));
emailSet.Add(new Email("user@domain.com")); // Não duplica
emailSet.Count; // 1
```

## Trade-offs

### 👍 **Vantagens**
- **Zero boilerplate:** VOs só implementam GetEqualityComponents
- **Type safety:** Compilador força implementação
- **Performance:** Hash codes otimizados
- **Collections ready:** Funciona em HashSet, Dictionary, etc
- **Debugging friendly:** ToString pode ser implementado facilmente

### 👎 **Desvantagens**
- **Inheritance coupling:** VOs devem herdar de BaseValueObject
- **Reflection overhead:** Pode ser mais lento que comparação direta
- **Memory allocation:** yield return cria enumerator
- **Learning curve:** Pattern não é trivial para iniciantes

## Implementação Faseada

### **Fase 1: BaseValueObject**
- Implementar classe abstrata
- Testes de comportamento base
- Classe de teste concreta para validação

### **Fase 2: Migração dos VOs existentes**
- Email herda de BaseValueObject
- Implementa GetEqualityComponents
- Testes de igualdade específicos

### **Fase 3: Novos VOs**
- Money com herança automática
- ProductName com herança automática
- Todos novos VOs seguem padrão

## Cenários de Teste Obrigatórios

### **BaseValueObject Tests:**
- Igualdade por valor (same components)
- Diferença por valor (different components)
- Comparação com null
- Comparação com tipo diferente
- Hash code consistency
- Operadores == e !=

### **Integration Tests:**
- Uso em Collections (HashSet, Dictionary)
- Performance com muitos objetos
- Memory leaks em GetEqualityComponents

## Guidelines de Implementação

### **Para Value Objects simples:**
```csharp
protected override IEnumerable<object> GetEqualityComponents()
{
    yield return Value;
}
```

### **Para Value Objects complexos:**
```csharp
protected override IEnumerable<object> GetEqualityComponents()
{
    yield return Amount;
    yield return Currency;
}
```

### **Tratamento de nulls:**
- GetEqualityComponents nunca deve retornar null
- Usar string.Empty ou valores padrão quando apropriado

---

**Impacto:** 🟡 Médio  
**Esforço:** 🟡 Médio  
**Risco:** 🟢 Baixo