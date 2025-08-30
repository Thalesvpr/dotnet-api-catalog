# ADR-005: Password Value Object Addition

**Status:** ✅ Aceito  
**Data:** 2025-08-29

## Decisão

**Adição do Password Value Object ao domínio seguindo o padrão dos demais VOs.**

### 📋 **Password Value Object**

**Responsabilidade:** Representar senhas com validação básica

**Validação:**
- Not null/empty/whitespace
- Mínimo 6 caracteres
- Máximo 100 caracteres

**API:**
```csharp
var password = new Password("minhasenha123");
string value = password.Value; // readonly
```

**Herança:** Extends BaseValueObject

## Justificativa

Seguir o padrão estabelecido nos ADRs anteriores:
- Consistency com Email VO
- Type safety vs string primitiva
- Validation centralizada
- Herança de BaseValueObject para igualdade

## Implementação

**Arquivos:**
- `Domain/ValueObjects/Password.cs`
- `UnitTests/Domain/ValueObjects/PasswordTests.cs`

**Testes:**
- Valid password → Success
- Invalid inputs → Exception
- Equality by value

---

**Impacto:** 🟢 Baixo  
**Esforço:** 🟢 Baixo