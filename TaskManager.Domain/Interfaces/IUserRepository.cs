
using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User> CreateAsync(string nome, string email, string password, CancellationToken ct);
        Task<IEnumerable<User>> GetAllAsync(CancellationToken ct);
    }
}
