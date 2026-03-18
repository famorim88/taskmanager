using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Application.DTO;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository) => _repository = repository;

        public async Task<TaskResponse> CreateAsync(TaskCreateRequest request, CancellationToken ct)
        {
            var task = new TaskItem
            {
                Titulo = request.Titulo,
                Descricao = request.Descricao,
                Prioridade = request.Prioridade,
                UsuarioId = request.UsuarioId,
                Status = TaskStatus.Pendente
            };

            await _repository.AddAsync(task, ct);
            await _repository.SaveChangesAsync(ct);

            return new TaskResponse(task.Id, task.Titulo, task.Status, task.Prioridade);
        }

        public async Task<(IEnumerable<TaskResponse> Items, int Total)> GetAllAsync(
            TaskStatus? status, Priority? priority, Guid? userId, int page, int size, CancellationToken ct)
        {
            var (items, total) = await _repository.GetFilteredAsync(status, priority, userId, page, size, ct);

            var dtos = items.Select(t => new TaskResponse(t.Id, t.Titulo, t.Status, t.Prioridade));

            return (dtos, total);
        }

        public async Task<Dictionary<string, int>> GetUserSummaryAsync(Guid userId, CancellationToken ct)
        {
            var summary = await _repository.GetSummaryByUserIdAsync(userId, ct);
            return summary.ToDictionary(k => k.Key.ToString(), v => v.Value);
        }
    }
}
