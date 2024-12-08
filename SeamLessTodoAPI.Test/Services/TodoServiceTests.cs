using Moq;
using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using SeamLessTodoAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SeamLessTodoAPI.Model;
using SeamLessTodoAPI.DTOs;

namespace SeamLessTodoAPI.Tests.Services
{
    public class TodoServiceTests
    {
        private readonly Mock<IRepository<ToDo>> _mockRepo;
        private readonly Mock<IExternalService> _mockExternalService;
        private readonly Mock<ILogger<TodoService>> _mockLogger;
        private readonly TodoService _todoService;

        public TodoServiceTests()
        {
            _mockRepo = new Mock<IRepository<ToDo>>();
            _mockExternalService = new Mock<IExternalService>();
            _mockLogger = new Mock<ILogger<TodoService>>();
            _todoService = new TodoService(_mockRepo.Object, _mockExternalService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task AddTodoAsync_Should_Add_Todo_When_Weather_Is_Null()
        {
            // Arrange
            var todoDto = new TodoDto
            {
                Todo = "Test Todo",
                Completed = false,
                UserID = 13,
                Category = new CategoryDto { Title = "Work", ParentCategory = "General" },
                Priority = Priority.Medium,
                DueDate = DateTime.Now.AddDays(1),
                Location = null
            };

            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<ToDo>())).Returns(Task.CompletedTask);

            // Act
            var response = await _todoService.AddTodoAsync(todoDto);

            // Assert
            response.Should().NotBeNull();
            response.code.Should().Be(ResponseCode.Ok);
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<ToDo>()), Times.Once);
        }

        [Fact]
        public async Task SearchTodoAsync_Should_Return_All_Items_If_No_Filter_Provided()
        {
            // Arrange
            var todos = new List<ToDo>
            {
                new ToDo { Todo = "Task 1", Priority = Priority.High, DueDate = DateTime.Now },
                new ToDo { Todo = "Task 2", Priority = Priority.Medium, DueDate = DateTime.Now.AddDays(1) }
            };

            _mockRepo.Setup(repo => repo.GetAll()).Returns(todos.AsQueryable());

            // Act
            var result = await _todoService.SearchTodoAsync(null, null, null);

            // Assert
            result.Should().HaveCount(2);
        }
    }
}
