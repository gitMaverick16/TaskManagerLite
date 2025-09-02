using TaskManagerLite.DTOs;
using TaskManagerLite.Entities;

namespace TaskManagerLite.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetAllAsync(string userId);
        Task<TaskItem?> GetByIdAsync(int id, string userId);
        Task<TaskItem> CreateAsync(TaskCreateDto dto, string userId);
        Task<TaskItem?> UpdateAsync(int id, TaskUpdateDto dto, string userId);
        Task<bool> DeleteAsync(int id, string userId);
    }
}
