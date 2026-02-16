using Microsoft.EntityFrameworkCore;
using TodoBackend.Data;
using TodoBackend.Models;
using Xunit;

namespace TodoBackend.Tests.Integration
{
    public class SubtaskRepositoryTests : IDisposable
    {
        private readonly TodoDbContext _context;
        private readonly SubtaskRepository _repository;
        private readonly TodoRepository _todoRepository;

        public SubtaskRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<TodoDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TodoDbContext(options);
            _repository = new SubtaskRepository(_context);
            _todoRepository = new TodoRepository(_context);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateSubtaskWithCorrectOrder()
        {
            // Arrange
            var todo = new Todo { Text = "Test Todo", Priority = "Medium" };
            await _todoRepository.CreateAsync(todo);

            var subtask = new Subtask
            {
                TodoId = todo.Id,
                Text = "Test Subtask",
                Complete = false,
                Order = 1
            };

            // Act
            var result = await _repository.CreateAsync(subtask);

            // Assert
            Assert.NotEqual(0, result.Id);
            Assert.Equal("Test Subtask", result.Text);
            Assert.Equal(1, result.Order);
            Assert.False(result.Complete);
        }

        [Fact]
        public async Task CreateAsync_ShouldSetNextOrderWhenOrderIsZero()
        {
            // Arrange
            var todo = new Todo { Text = "Test Todo", Priority = "Medium" };
            await _todoRepository.CreateAsync(todo);

            // Create first subtask with explicit order
            await _repository.CreateAsync(new Subtask
            {
                TodoId = todo.Id,
                Text = "First Subtask",
                Order = 1
            });

            // Create second subtask without explicit order
            var secondSubtask = new Subtask
            {
                TodoId = todo.Id,
                Text = "Second Subtask",
                Order = 0 // Should be auto-assigned
            };

            // Act
            var result = await _repository.CreateAsync(secondSubtask);

            // Assert
            Assert.Equal(2, result.Order);
        }

        [Fact]
        public async Task GetByTodoIdAsync_ShouldReturnOrderedSubtasks()
        {
            // Arrange
            var todo = new Todo { Text = "Test Todo", Priority = "Medium" };
            await _todoRepository.CreateAsync(todo);

            await _repository.CreateAsync(new Subtask
            {
                TodoId = todo.Id,
                Text = "Third Subtask",
                Order = 3
            });

            await _repository.CreateAsync(new Subtask
            {
                TodoId = todo.Id,
                Text = "First Subtask",
                Order = 1
            });

            await _repository.CreateAsync(new Subtask
            {
                TodoId = todo.Id,
                Text = "Second Subtask",
                Order = 2
            });

            // Act
            var result = await _repository.GetByTodoIdAsync(todo.Id);

            // Assert
            var subtasks = result.ToList();
            Assert.Equal(3, subtasks.Count);
            Assert.Equal("First Subtask", subtasks[0].Text);
            Assert.Equal("Second Subtask", subtasks[1].Text);
            Assert.Equal("Third Subtask", subtasks[2].Text);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateSubtaskProperties()
        {
            // Arrange
            var todo = new Todo { Text = "Test Todo", Priority = "Medium" };
            await _todoRepository.CreateAsync(todo);

            var subtask = new Subtask
            {
                TodoId = todo.Id,
                Text = "Original Text",
                Complete = false,
                Order = 1
            };

            await _repository.CreateAsync(subtask);

            // Update properties
            subtask.Text = "Updated Text";
            subtask.Complete = true;
            subtask.Order = 2;

            // Act
            var result = await _repository.UpdateAsync(subtask);

            // Assert
            Assert.Equal("Updated Text", result.Text);
            Assert.True(result.Complete);
            Assert.Equal(2, result.Order);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteSubtask()
        {
            // Arrange
            var todo = new Todo { Text = "Test Todo", Priority = "Medium" };
            await _todoRepository.CreateAsync(todo);

            var subtask = new Subtask
            {
                TodoId = todo.Id,
                Text = "Subtask to Delete",
                Order = 1
            };

            await _repository.CreateAsync(subtask);
            var subtaskId = subtask.Id;

            // Act
            var result = await _repository.DeleteAsync(subtaskId);

            // Assert
            Assert.True(result);
            Assert.False(await _repository.ExistsAsync(subtaskId));
        }

        [Fact]
        public async Task DeleteByTodoIdAsync_ShouldDeleteAllSubtasksForTodo()
        {
            // Arrange
            var todo = new Todo { Text = "Test Todo", Priority = "Medium" };
            await _todoRepository.CreateAsync(todo);

            await _repository.CreateAsync(new Subtask
            {
                TodoId = todo.Id,
                Text = "Subtask 1",
                Order = 1
            });

            await _repository.CreateAsync(new Subtask
            {
                TodoId = todo.Id,
                Text = "Subtask 2",
                Order = 2
            });

            // Act
            var result = await _repository.DeleteByTodoIdAsync(todo.Id);

            // Assert
            Assert.True(result);
            var remainingSubtasks = await _repository.GetByTodoIdAsync(todo.Id);
            Assert.Empty(remainingSubtasks);
        }

        [Fact]
        public async Task GetNextOrderAsync_ShouldReturnCorrectNextOrder()
        {
            // Arrange
            var todo = new Todo { Text = "Test Todo", Priority = "Medium" };
            await _todoRepository.CreateAsync(todo);

            await _repository.CreateAsync(new Subtask
            {
                TodoId = todo.Id,
                Text = "Subtask 1",
                Order = 1
            });

            await _repository.CreateAsync(new Subtask
            {
                TodoId = todo.Id,
                Text = "Subtask 3",
                Order = 3
            });

            // Act
            var nextOrder = await _repository.GetNextOrderAsync(todo.Id);

            // Assert
            Assert.Equal(4, nextOrder); // Should be max order + 1
        }

        [Fact]
        public async Task GetNextOrderAsync_ShouldReturnOneWhenNoSubtasks()
        {
            // Arrange
            var todo = new Todo { Text = "Test Todo", Priority = "Medium" };
            await _todoRepository.CreateAsync(todo);

            // Act
            var nextOrder = await _repository.GetNextOrderAsync(todo.Id);

            // Assert
            Assert.Equal(1, nextOrder);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}