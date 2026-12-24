using CartWise.Api.Entities;

namespace CartWise.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    void Add(User user);
    Task SaveChangesAsync();
}
