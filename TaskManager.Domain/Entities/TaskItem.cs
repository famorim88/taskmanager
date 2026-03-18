using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TaskManager.Domain.Enums;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public TaskStatus Status { get; set; }
        public Priority Prioridade { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime? DataConclusao { get; set; }

        public Guid UsuarioId { get; set; }
        public User User { get; set; } = null!;
    }
}
