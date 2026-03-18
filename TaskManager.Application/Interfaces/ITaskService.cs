using TaskManager.Application.DTO;
using TaskManager.Domain.Enums;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Application.Interfaces
{
    public interface ITaskService
    {
        Task<TaskResponse> CreateAsync(TaskCreateRequest request, CancellationToken ct);
        Task<(IEnumerable<TaskResponse> Items, int Total)> GetAllAsync(TaskStatus? status, Priority? priority, Guid? userId, int page, int size, CancellationToken ct);
    }
}
