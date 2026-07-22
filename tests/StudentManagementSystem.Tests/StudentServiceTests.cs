using Microsoft.Extensions.Logging;
using Moq;
using StudentManagementSystem.Core.DTOs;
using StudentManagementSystem.Core.Entities;
using StudentManagementSystem.Core.Exceptions;
using StudentManagementSystem.Core.Interfaces;
using StudentManagementSystem.Infrastructure.Services;
using Xunit;

namespace StudentManagementSystem.Tests
{
    public class StudentServiceTests
    {
        private readonly Mock<IStudentRepository> _repoMock = new();
        private readonly Mock<ILogger<StudentService>> _loggerMock = new();
        private readonly StudentService _sut;

        public StudentServiceTests()
        {
            _sut = new StudentService(_repoMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAllStudentsAsync_ReturnsMappedDtos()
        {
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Student>
            {
                new() { Id = 1, Name = "Atul", Email = "atul@test.com", Age = 22, Course = "CS" }
            });

            var result = await _sut.GetAllStudentsAsync();

            Assert.Single(result);
            Assert.Equal("Atul", result.First().Name);
        }

        [Fact]
        public async Task UpdateStudentAsync_ThrowsNotFound_WhenStudentMissing()
        {
            _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Student?)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _sut.UpdateStudentAsync(99, new UpdateStudentDto
                {
                    Name = "X",
                    Email = "x@test.com",
                    Age = 20,
                    Course = "IT"
                }));
        }

        [Fact]
        public async Task DeleteStudentAsync_ThrowsNotFound_WhenStudentMissing()
        {
            _repoMock.Setup(r => r.ExistsAsync(It.IsAny<int>())).ReturnsAsync(false);

            await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteStudentAsync(99));
        }
    }
}
