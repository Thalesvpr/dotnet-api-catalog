namespace Domain.BaseAbstractions;

public abstract class BaseValueObject
{
    protected abstract IEnumerable<object> GetEqualityComponents();
}