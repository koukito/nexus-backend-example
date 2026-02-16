using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TodoBackend.Models;

namespace TodoBackend.Tests.Models
{
    [TestClass]
    public class TodoModelTests
    {
        [TestMethod]
        public void Todo_CanBeInstantiated_WithDefaultValues()
        {
            // Arrange & Act
            var todo = new Todo();

            // Assert
            Assert.AreEqual(0, todo.Id);
            Assert.AreEqual(string.Empty, todo.Text);
            Assert.IsNull(todo.DueDate);
            Assert.AreEqual(Priority.Medium, todo.Priority);
            Assert.IsTrue(todo.CreatedAt != DateTime.MinValue);
            Assert.IsTrue(todo.UpdatedAt != DateTime.MinValue);
            Assert.IsNotNull(todo.Subtasks);
            Assert.AreEqual(0, todo.Subtasks.Count);
        }

        [TestMethod]
        public void Todo_PropertiesCanBeSetAndRetrieved()
        {
            // Arrange
            var todo = new Todo();
            var testText = "Test Todo Item";
            var testDueDate = DateTime.UtcNow.AddDays(7);
            var testPriority = Priority.High;
            var testCreatedAt = DateTime.UtcNow.AddDays(-1);
            var testUpdatedAt = DateTime.UtcNow;

            // Act
            todo.Id = 1;
            todo.Text = testText;
            todo.DueDate = testDueDate;
            todo.Priority = testPriority;
            todo.CreatedAt = testCreatedAt;
            todo.UpdatedAt = testUpdatedAt;

            // Assert
            Assert.AreEqual(1, todo.Id);
            Assert.AreEqual(testText, todo.Text);
            Assert.AreEqual(testDueDate, todo.DueDate);
            Assert.AreEqual(testPriority, todo.Priority);
            Assert.AreEqual(testCreatedAt, todo.CreatedAt);
            Assert.AreEqual(testUpdatedAt, todo.UpdatedAt);
        }

        [TestMethod]
        public void Todo_CanHaveSubtasks()
        {
            // Arrange
            var todo = new Todo { Id = 1, Text = "Main Task" };
            var subtask1 = new Subtask { Id = 1, TodoId = 1, Text = "Subtask 1", Order = 1 };
            var subtask2 = new Subtask { Id = 2, TodoId = 1, Text = "Subtask 2", Order = 2 };

            // Act
            todo.Subtasks.Add(subtask1);
            todo.Subtasks.Add(subtask2);

            // Assert
            Assert.AreEqual(2, todo.Subtasks.Count);
            Assert.IsTrue(todo.Subtasks.Contains(subtask1));
            Assert.IsTrue(todo.Subtasks.Contains(subtask2));
        }

        [TestMethod]
        public void Priority_EnumHasCorrectValues()
        {
            // Assert
            Assert.IsTrue(Enum.IsDefined(typeof(Priority), Priority.Low));
            Assert.IsTrue(Enum.IsDefined(typeof(Priority), Priority.Medium));
            Assert.IsTrue(Enum.IsDefined(typeof(Priority), Priority.High));
        }
    }
}