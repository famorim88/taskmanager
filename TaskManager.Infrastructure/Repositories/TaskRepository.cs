using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Context;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context) => _context = context;

        public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct)
            => await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);

        public async Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetFilteredAsync(
            TaskStatus? status, Priority? priority, Guid? userId, int page, int size, CancellationToken ct)
        {
            var query = _context.Tasks.AsQueryable();

            if (status.HasValue) query = query.Where(t => t.Status == status);
            if (priority.HasValue) query = query.Where(t => t.Prioridade == priority);
            if (userId.HasValue) query = query.Where(t => t.UsuarioId == userId);

            var total = await query.CountAsync(ct);
            var items = await query.OrderByDescending(t => t.DataCriacao)
                                   .Skip((page - 1) * size)
                                   .Take(size)
                                   .ToListAsync(ct);

            return (items, total);
        }

        public async Task AddAsync(TaskItem task, CancellationToken ct) => await _context.Tasks.AddAsync(task, ct);

        public Task UpdateAsync(TaskItem task, CancellationToken ct)
        {
            _context.Tasks.Update(task);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(TaskItem task, CancellationToken ct)
        {
            _context.Tasks.Remove(task);
            return Task.CompletedTask;
        }

        public async Task<Dictionary<TaskStatus, int>> GetSummaryByUserIdAsync(Guid userId, CancellationToken ct)
        {
            return await _context.Tasks
                .Where(t => t.UsuarioId == userId)
                .GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct) => await _context.SaveChangesAsync(ct);
    }
}
