using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TodoBackend.Models;

namespace TodoBackend.Tests.Models
{
    [TestClass]
    public class SubtaskModelTests
    {
        [TestMethod]
        public void Subtask_CanBeInstantiated_WithDefaultValues()
        {
            // Arrange & Act
            var subtask = new Subtask();

            // Assert
            Assert.AreEqual(0, subtask.Id);
            Assert.AreEqual(0, subtask.TodoId);
            Assert.AreEqual(string.Empty, subtask.Text);
            Assert.AreEqual(false, subtask.Complete);
            Assert.AreEqual(0, subtask.Order);
            Assert.IsTrue(subtask.CreatedAt != DateTime.MinValue);
            Assert.IsTrue(subtask.UpdatedAt != DateTime.MinValue);
            Assert.IsNull(subtask.Todo);
        }

        [TestMethod]
        public void Subtask_PropertiesCanBeSetAndRetrieved()
        {
            // Arrange
            var subtask = new Subtask();
            var testText = "Test Subtask";
            var testTodoId = 5;
            var testComplete = true;
            var testOrder = 3;
            var testCreatedAt = DateTime.UtcNow.AddDays(-1);
            var testUpdatedAt = DateTime.UtcNow;

            // Act
            subtask.Id = 1;
            subtask.TodoId = testTodoId;
            subtask.Text = testText;
            subtask.Complete = testComplete;
            subtask.Order = testOrder;
            subtask.CreatedAt = testCreatedAt;
            subtask.UpdatedAt = testUpdatedAt;

            // Assert
            Assert.AreEqual(1, subtask.Id);
            Assert.AreEqual(testTodoId, subtask.TodoId);
            Assert.AreEqual(testText, subtask.Text);
            Assert.AreEqual(testComplete, subtask.Complete);
            Assert.AreEqual(testOrder, subtask.Order);
            Assert.AreEqual(testCreatedAt, subtask.CreatedAt);
            Assert.AreEqual(testUpdatedAt, subtask.UpdatedAt);
        }

        [TestMethod]
        public void Subtask_CanBeAssociatedWithTodo()
        {
            // Arrange
            var todo = new Todo { Id = 1, Text = "Main Task" };
            var subtask = new Subtask
            {
                Id = 1,
                TodoId = 1,
                Text = "Related Subtask",
                Order = 1
            };

            // Act
            subtask.Todo = todo;

            // Assert
            Assert.IsNotNull(subtask.Todo);
            Assert.AreEqual(todo.Id, subtask.Todo.Id);
            Assert.AreEqual(todo.Text, subtask.Todo.Text);
        }

        [TestMethod]
        public void Subtask_OrderProperty_AcceptsPositiveIntegers()
        {
            // Arrange
            var subtask = new Subtask();

            // Act & Assert
            subtask.Order = 1;
            Assert.AreEqual(1, subtask.Order);

            subtask.Order = 100;
            Assert.AreEqual(100, subtask.Order);
        }

        [TestMethod]
        public void Subtask_CompleteProperty_CanBeToggledBetweenTrueAndFalse()
        {
            // Arrange
            var subtask = new Subtask();

            // Act & Assert
            subtask.Complete = true;
            Assert.IsTrue(subtask.Complete);

            subtask.Complete = false;
            Assert.IsFalse(subtask.Complete);
        }
    }
}