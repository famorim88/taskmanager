using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Application.DTO;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository) => _repository = repository;

        public async Task<UserResponse> CreateAsync(UserCreateRequest request, CancellationToken ct)
        {
            var user = await _repository.CreateAsync(request.Nome, request.Email, request.Password, ct);

            return new UserResponse(user.Id, user.Nome, user.Email);
        }

        public async Task<IEnumerable<UserResponse>> GetAllAsync(CancellationToken ct)
        {
            return (await _repository.GetAllAsync(ct))
                .Select(u => new UserResponse(u.Id, u.Nome, u.Email)).ToList();
        }
    }
}
