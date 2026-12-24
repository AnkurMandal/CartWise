using CartWise.Api.Data;
using CartWise.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(int id) => db.Users.FirstOrDefaultAsync(u => u.Id == id);

    public Task<User?> GetByEmailAsync(string email) => db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public void Add(User user) => db.Users.Add(user);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
