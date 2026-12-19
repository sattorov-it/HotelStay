namespace Application.Interfaces.Services;

public interface ICurrentUserService
{
    /// <summary>Имя сотрудника из JWT-токена.</summary>
    string UserName { get; }
}
