using TaskManager.Domain.Enums;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Application.DTO
{
    public record TaskCreateRequest(string Titulo, string Descricao, Priority Prioridade, Guid UsuarioId);
    public record TaskResponse(Guid Id, string Titulo, TaskStatus Status, Priority Prioridade);
}
