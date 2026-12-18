using DinnerHost.Domain.Entities;

namespace DinnerHost.Application.Common.Interface.Persistance;

public interface IUserRepository
{
    Task<User?> GetUserByEmail(string email);
    Task Add(User user);
}