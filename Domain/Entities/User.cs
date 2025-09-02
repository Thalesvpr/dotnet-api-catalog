using Domain.BaseAbstractions;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class User : BaseEntity
{
    public Email Email { get; }
    public Password Password { get; private set; }
    public UserRole Role { get; private set; }
    
    // Construtor privado para EF Core
    public User() {}
    
    public User(Email email, Password password)
    {
        Email = email;
        Password = password;
        Role = UserRole.User;
    }
    public void SetRole(UserRole role)
    {
        Role = role;
        Touch();
    }
    public void ChangePassword(Password newPassword)
    {
        Password = newPassword;
        Touch();
    }
    public bool IsAdmin()
    {
        return Role == UserRole.Admin;
    }
    public void Deactivate()
    {
        MarkAsDeleted();
        Touch();
    }
}