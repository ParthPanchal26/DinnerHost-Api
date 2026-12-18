using DinnerHost.Application.Common.Interface.Persistance;
using DinnerHost.Domain.Entities;

namespace DinnerHost.Infrastructure.Persistance;

public class UserRepository : IUserRepository
{

    private readonly List<User> _users = new();

    public async Task Add(User user)
    {
        _users.Add(user);
    }

    public async Task<User?> GetUserByEmail(string email)
    {
        return _users.FirstOrDefault(u => u.Email == email);
    }
}