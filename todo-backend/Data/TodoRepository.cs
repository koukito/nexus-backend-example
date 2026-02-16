using Microsoft.EntityFrameworkCore;
using TodoBackend.Interfaces;
using TodoBackend.Models;

namespace TodoBackend.Data
{
    public class TodoRepository : ITodoRepository
    {
        private readonly TodoDbContext _context;

        public TodoRepository(TodoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Todo>> GetAllAsync()
        {
            return await _context.Todos
                .Include(t => t.Subtasks.OrderBy(s => s.Order))
                .OrderBy(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<Todo?> GetByIdAsync(int id)
        {
            return await _context.Todos
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Todo?> GetByIdWithSubtasksAsync(int id)
        {
            return await _context.Todos
                .Include(t => t.Subtasks.OrderBy(s => s.Order))
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Todo> CreateAsync(Todo todo)
        {
            todo.CreatedAt = DateTime.UtcNow;
            todo.UpdatedAt = DateTime.UtcNow;

            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();
            return todo;
        }

        public async Task<Todo> UpdateAsync(Todo todo)
        {
            var existingTodo = await _context.Todos
                .Include(t => t.Subtasks)
                .FirstOrDefaultAsync(t => t.Id == todo.Id);

            if (existingTodo == null)
            {
                throw new InvalidOperationException($"Todo with ID {todo.Id} not found.");
            }

            // Update todo properties
            existingTodo.Text = todo.Text;
            existingTodo.DueDate = todo.DueDate;
            existingTodo.Priority = todo.Priority;
            existingTodo.UpdatedAt = DateTime.UtcNow;

            // Handle subtasks - remove existing ones and add new ones
            // This approach ensures proper handling of subtask ordering and modifications
            _context.Subtasks.RemoveRange(existingTodo.Subtasks);

            // Add new/updated subtasks
            foreach (var subtask in todo.Subtasks)
            {
                subtask.TodoId = existingTodo.Id;
                subtask.CreatedAt = DateTime.UtcNow;
                subtask.UpdatedAt = DateTime.UtcNow;
                existingTodo.Subtasks.Add(subtask);
            }

            await _context.SaveChangesAsync();
            return existingTodo;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null)
            {
                return false;
            }

            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Todos.AnyAsync(t => t.Id == id);
        }
    }
}