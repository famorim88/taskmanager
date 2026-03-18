using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Application.DTO
{
    public record UserCreateRequest(string Nome, string Email, string Password);
    public record UserResponse(Guid Id, string Nome, string Email);
}
