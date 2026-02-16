using Microsoft.EntityFrameworkCore;
using TodoBackend.Data;
using TodoBackend.Models;
using Xunit;

namespace TodoBackend.Tests.Integration
{
    public class TodoRepositoryTests : IDisposable
    {
        private readonly TodoDbContext _context;
        private readonly TodoRepository _repository;

        public TodoRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<TodoDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TodoDbContext(options);
            _repository = new TodoRepository(_context);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateTodoWithSubtasks()
        {
            // Arrange
            var todo = new Todo
            {
                Text = "Test Todo",
                Priority = "High",
                DueDate = DateTime.UtcNow.AddDays(7),
                Subtasks = new List<Subtask>
                {
                    new Subtask { Text = "Subtask 1", Order = 1 },
                    new Subtask { Text = "Subtask 2", Order = 2 }
                }
            };

            // Act
            var result = await _repository.CreateAsync(todo);

            // Assert
            Assert.NotEqual(0, result.Id);
            Assert.Equal("Test Todo", result.Text);
            Assert.Equal("High", result.Priority);
            Assert.Equal(2, result.Subtasks.Count);
        }

        [Fact]
        public async Task GetByIdWithSubtasksAsync_ShouldReturnTodoWithOrderedSubtasks()
        {
            // Arrange
            var todo = new Todo
            {
                Text = "Test Todo",
                Priority = "Medium",
                Subtasks = new List<Subtask>
                {
                    new Subtask { Text = "Second Subtask", Order = 2 },
                    new Subtask { Text = "First Subtask", Order = 1 }
                }
            };

            await _repository.CreateAsync(todo);

            // Act
            var result = await _repository.GetByIdWithSubtasksAsync(todo.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Todo", result.Text);
            Assert.Equal(2, result.Subtasks.Count);
            Assert.Equal("First Subtask", result.Subtasks.First().Text);
            Assert.Equal("Second Subtask", result.Subtasks.Last().Text);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateTodoAndSubtasks()
        {
            // Arrange
            var todo = new Todo
            {
                Text = "Original Todo",
                Priority = "Low",
                Subtasks = new List<Subtask>
                {
                    new Subtask { Text = "Original Subtask", Order = 1 }
                }
            };

            await _repository.CreateAsync(todo);

            // Update the todo
            todo.Text = "Updated Todo";
            todo.Priority = "High";
            todo.Subtasks = new List<Subtask>
            {
                new Subtask { Text = "Updated Subtask", Order = 1 },
                new Subtask { Text = "New Subtask", Order = 2 }
            };

            // Act
            var result = await _repository.UpdateAsync(todo);

            // Assert
            Assert.Equal("Updated Todo", result.Text);
            Assert.Equal("High", result.Priority);
            Assert.Equal(2, result.Subtasks.Count);
            Assert.Contains(result.Subtasks, s => s.Text == "Updated Subtask");
            Assert.Contains(result.Subtasks, s => s.Text == "New Subtask");
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteTodoAndSubtasks()
        {
            // Arrange
            var todo = new Todo
            {
                Text = "Todo to Delete",
                Priority = "Medium",
                Subtasks = new List<Subtask>
                {
                    new Subtask { Text = "Subtask to Delete", Order = 1 }
                }
            };

            await _repository.CreateAsync(todo);
            var todoId = todo.Id;

            // Act
            var result = await _repository.DeleteAsync(todoId);

            // Assert
            Assert.True(result);
            Assert.False(await _repository.ExistsAsync(todoId));
            Assert.Empty(await _context.Subtasks.Where(s => s.TodoId == todoId).ToListAsync());
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllTodosWithSubtasks()
        {
            // Arrange
            await _repository.CreateAsync(new Todo
            {
                Text = "Todo 1",
                Priority = "High",
                Subtasks = new List<Subtask>
                {
                    new Subtask { Text = "Subtask 1", Order = 1 }
                }
            });

            await _repository.CreateAsync(new Todo
            {
                Text = "Todo 2",
                Priority = "Low"
            });

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
            var todoWithSubtasks = result.First(t => t.Text == "Todo 1");
            Assert.Single(todoWithSubtasks.Subtasks);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}