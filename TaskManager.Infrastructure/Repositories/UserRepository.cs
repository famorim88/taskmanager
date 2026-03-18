using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Context;

namespace TaskManager.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context) => _context = context;
        public async Task<User> CreateAsync(string nome, string email, string password, CancellationToken ct)
        {
            var user = new User
            {
                Nome = nome,
                Email = email,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(password)
            };

            await _context.Users.AddAsync(user, ct);
            await _context.SaveChangesAsync(ct);

            return user;
        }
        public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Users.AsQueryable().ToListAsync();
        }
    }
}
