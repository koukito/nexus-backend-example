using TodoBackend.Models;

namespace TodoBackend.Interfaces
{
    public interface ISubtaskRepository
    {
        Task<IEnumerable<Subtask>> GetByTodoIdAsync(int todoId);
        Task<Subtask?> GetByIdAsync(int id);
        Task<Subtask> CreateAsync(Subtask subtask);
        Task<Subtask> UpdateAsync(Subtask subtask);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteByTodoIdAsync(int todoId);
        Task<bool> ExistsAsync(int id);
        Task<int> GetNextOrderAsync(int todoId);
    }
}