using Microsoft.EntityFrameworkCore;
using TodoBackend.Interfaces;
using TodoBackend.Models;

namespace TodoBackend.Data
{
    public class SubtaskRepository : ISubtaskRepository
    {
        private readonly TodoDbContext _context;

        public SubtaskRepository(TodoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Subtask>> GetByTodoIdAsync(int todoId)
        {
            return await _context.Subtasks
                .Where(s => s.TodoId == todoId)
                .OrderBy(s => s.Order)
                .ToListAsync();
        }

        public async Task<Subtask?> GetByIdAsync(int id)
        {
            return await _context.Subtasks
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Subtask> CreateAsync(Subtask subtask)
        {
            subtask.CreatedAt = DateTime.UtcNow;
            subtask.UpdatedAt = DateTime.UtcNow;

            // If order is not specified, set it to the next available order
            if (subtask.Order == 0)
            {
                subtask.Order = await GetNextOrderAsync(subtask.TodoId);
            }

            _context.Subtasks.Add(subtask);
            await _context.SaveChangesAsync();
            return subtask;
        }

        public async Task<Subtask> UpdateAsync(Subtask subtask)
        {
            var existingSubtask = await _context.Subtasks.FindAsync(subtask.Id);
            if (existingSubtask == null)
            {
                throw new InvalidOperationException($"Subtask with ID {subtask.Id} not found.");
            }

            // Update properties
            existingSubtask.Text = subtask.Text;
            existingSubtask.Complete = subtask.Complete;
            existingSubtask.Order = subtask.Order;
            existingSubtask.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingSubtask;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subtask = await _context.Subtasks.FindAsync(id);
            if (subtask == null)
            {
                return false;
            }

            _context.Subtasks.Remove(subtask);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteByTodoIdAsync(int todoId)
        {
            var subtasks = await _context.Subtasks
                .Where(s => s.TodoId == todoId)
                .ToListAsync();

            if (!subtasks.Any())
            {
                return false;
            }

            _context.Subtasks.RemoveRange(subtasks);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Subtasks.AnyAsync(s => s.Id == id);
        }

        public async Task<int> GetNextOrderAsync(int todoId)
        {
            var maxOrder = await _context.Subtasks
                .Where(s => s.TodoId == todoId)
                .MaxAsync(s => (int?)s.Order);

            return (maxOrder ?? 0) + 1;
        }
    }
}