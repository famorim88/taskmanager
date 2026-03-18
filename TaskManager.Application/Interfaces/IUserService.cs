using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Application.DTO;

namespace TaskManager.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserResponse> CreateAsync(UserCreateRequest request, CancellationToken ct);
        Task<IEnumerable<UserResponse>> GetAllAsync(CancellationToken ct);
    }
}
