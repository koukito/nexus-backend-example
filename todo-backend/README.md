# Todo Backend - Data Access Layer

This directory contains the Data Access Layer (DAL) implementation for the Todo application using Entity Framework Core and SQL Server.

## Structure

- **Models/**: Entity models representing database tables
  - `Todo.cs`: Main todo item entity
  - `Subtask.cs`: Subtask entity with foreign key relationship to Todo

- **Data/**: Repository implementations and DbContext
  - `TodoDbContext.cs`: Entity Framework DbContext configuration
  - `TodoRepository.cs`: Repository for Todo entity CRUD operations
  - `SubtaskRepository.cs`: Repository for Subtask entity CRUD operations

- **Interfaces/**: Repository interfaces for dependency injection
  - `ITodoRepository.cs`: Interface for Todo repository
  - `ISubtaskRepository.cs`: Interface for Subtask repository

- **Extensions/**: Service registration extensions
  - `ServiceCollectionExtensions.cs`: Helper methods for DI registration

## Database Schema

### Todos Table
- `Id` (INT, PRIMARY KEY, IDENTITY)
- `Text` (VARCHAR(500), NOT NULL)
- `DueDate` (DATETIME2, NULLABLE)
- `Priority` (VARCHAR(10), NOT NULL, DEFAULT 'Medium')
- `CreatedAt` (DATETIME2, NOT NULL, DEFAULT GETUTCDATE())
- `UpdatedAt` (DATETIME2, NOT NULL, DEFAULT GETUTCDATE())

### Subtasks Table
- `Id` (INT, PRIMARY KEY, IDENTITY)
- `TodoId` (INT, NOT NULL, FOREIGN KEY)
- `Text` (VARCHAR(500), NOT NULL)
- `Complete` (BIT, NOT NULL, DEFAULT 0)
- `Order` (INT, NOT NULL)
- `CreatedAt` (DATETIME2, NOT NULL, DEFAULT GETUTCDATE())
- `UpdatedAt` (DATETIME2, NOT NULL, DEFAULT GETUTCDATE())

## Features

### TodoRepository
- `GetAllAsync()`: Retrieve all todos with their subtasks
- `GetByIdAsync(int id)`: Get a specific todo by ID
- `GetByIdWithSubtasksAsync(int id)`: Get todo with ordered subtasks
- `CreateAsync(Todo todo)`: Create a new todo with subtasks
- `UpdateAsync(Todo todo)`: Update todo and replace all subtasks
- `DeleteAsync(int id)`: Delete todo (cascades to subtasks)
- `ExistsAsync(int id)`: Check if todo exists

### SubtaskRepository
- `GetByTodoIdAsync(int todoId)`: Get ordered subtasks for a todo
- `GetByIdAsync(int id)`: Get specific subtask by ID
- `CreateAsync(Subtask subtask)`: Create new subtask with auto-ordering
- `UpdateAsync(Subtask subtask)`: Update existing subtask
- `DeleteAsync(int id)`: Delete specific subtask
- `DeleteByTodoIdAsync(int todoId)`: Delete all subtasks for a todo
- `ExistsAsync(int id)`: Check if subtask exists
- `GetNextOrderAsync(int todoId)`: Get next order number for new subtasks

## Key Design Decisions

1. **Explicit Ordering**: Subtasks use an explicit `Order` field to maintain user-defined ordering
2. **Cascade Delete**: Deleting a todo automatically deletes its subtasks
3. **UTC Timestamps**: All timestamps are stored in UTC for consistency
4. **Async/Await**: All operations are asynchronous for better scalability
5. **Repository Pattern**: Clean separation of data access from business logic

## Usage

### Registration in DI Container
```csharp
services.AddTodoDataServices(connectionString);
```

### Example Usage
```csharp
public class TodoService
{
    private readonly ITodoRepository _todoRepository;

    public TodoService(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<Todo> CreateTodoWithSubtasksAsync(string text, string priority)
    {
        var todo = new Todo
        {
            Text = text,
            Priority = priority,
            Subtasks = new List<Subtask>
            {
                new Subtask { Text = "First step", Order = 1 },
                new Subtask { Text = "Second step", Order = 2 }
            }
        };

        return await _todoRepository.CreateAsync(todo);
    }
}
```

## Testing

The implementation includes comprehensive integration tests using Entity Framework InMemory database:
- `TodoRepositoryTests.cs`: Tests for todo CRUD operations
- `SubtaskRepositoryTests.cs`: Tests for subtask operations and ordering

Run tests with:
```bash
dotnet test
```