using Xunit;
using Microsoft.EntityFrameworkCore;
using SeamLessTodoAPI.Services;
using System.Threading.Tasks;
using System.Linq;
using FluentAssertions;
using SeamLessTodoAPI.Migrations;
using SeamLessTodoAPI.Model;

namespace SeamLessTodoAPI.Tests.Repositories
{
    public class RepositoryTests
    {
        private readonly AppDbContext _context;
        private readonly Repository<ToDo> _repository;

        public RepositoryTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase("TestDb")
                .Options;

            _context = new AppDbContext(options);
            _repository = new Repository<ToDo>(_context);
        }

        [Fact]
        public async Task GetAllIncluding_Should_Load_Related_Data()
        {
            // Arrange
            var category = new Category { Title = "Work", ParentCategory = "General" };
            var todo = new ToDo { Todo = "Task 1", Category = category };
            _context.Add(todo);
            await _context.SaveChangesAsync();

            // Act
            var result = _repository.GetAllIncluding(t => t.Category).ToList();

            // Assert
            result.Should().HaveCount(1);
            result.First().Category.Should().NotBeNull();
            result.First().Category.Title.Should().Be("Work");
        }

        [Fact]
        public async Task AddAsync_Should_Add_Entity_To_Database()
        {
            // Arrange
            var todo = new ToDo { Todo = "New Task", Priority = Priority.Low };

            // Act
            await _repository.AddAsync(todo);
            var result = _repository.GetAll().FirstOrDefault();

            // Assert
            result.Should().NotBeNull();
            result.Todo.Should().Be("New Task");
        }
    }
}
