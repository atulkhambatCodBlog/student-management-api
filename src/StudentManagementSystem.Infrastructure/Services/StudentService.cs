using Microsoft.Extensions.Logging;
using StudentManagementSystem.Core.DTOs;
using StudentManagementSystem.Core.Entities;
using StudentManagementSystem.Core.Exceptions;
using StudentManagementSystem.Core.Interfaces;

namespace StudentManagementSystem.Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository repository, ILogger<StudentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            _logger.LogInformation("Fetching all students");
            var students = await _repository.GetAllAsync();
            return students.Select(MapToDto);
        }

        public async Task<StudentDto?> GetStudentByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            return student == null ? null : MapToDto(student);
        }

        public async Task<StudentDto> AddStudentAsync(CreateStudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                Course = dto.Course,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddAsync(student);
            _logger.LogInformation("Created student with Id {Id}", created.Id);
            return MapToDto(created);
        }

        public async Task<bool> UpdateStudentAsync(int id, UpdateStudentDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException($"Student with Id {id} was not found.");

            existing.Name = dto.Name;
            existing.Email = dto.Email;
            existing.Age = dto.Age;
            existing.Course = dto.Course;

            var result = await _repository.UpdateAsync(existing);
            _logger.LogInformation("Updated student with Id {Id}", id);
            return result;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var exists = await _repository.ExistsAsync(id);
            if (!exists)
                throw new NotFoundException($"Student with Id {id} was not found.");

            var result = await _repository.DeleteAsync(id);
            _logger.LogInformation("Deleted student with Id {Id}", id);
            return result;
        }

        private static StudentDto MapToDto(Student s) => new()
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email,
            Age = s.Age,
            Course = s.Course,
            CreatedDate = s.CreatedDate
        };
    }
}
