using System;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetFilteredAsync(
            TaskStatus? status,
            Priority? priority,
            Guid? userId,
            int page,
            int size,
            CancellationToken ct);
        Task AddAsync(TaskItem task, CancellationToken ct);
        Task UpdateAsync(TaskItem task, CancellationToken ct);
        Task DeleteAsync(TaskItem task, CancellationToken ct);
        Task<Dictionary<TaskStatus, int>> GetSummaryByUserIdAsync(Guid userId, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
