using Microsoft.EntityFrameworkCore;
using Todo.Api.Data;
using Todo.Api.Models;

namespace Todo.Api.Repositories;

public sealed class UserRepository(
    TodoDbContext dbContext)
    : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await dbContext.Users
            .AnyAsync(user => user.Email == email);
    }

    public async Task<User> CreateAsync(User user)
    {
        dbContext.Users.Add(user);

        await dbContext.SaveChangesAsync();

        return user;
    }
}