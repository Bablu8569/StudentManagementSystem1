using System;
using System.Collections.Generic;
using System.Linq;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Services
{
    public interface IStudentService
    {
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void DeleteStudent(int id);
        Student GetStudentById(int id);
        List<Student> GetAllStudents();
        List<Student> SearchStudents(string searchTerm);
        List<Student> SortStudents(string sortBy, string sortOrder);
        DashboardStats GetDashboardStats();
    }

    public class DashboardStats
    {
        public int TotalStudents { get; set; }
        public double AverageAge { get; set; }
        public double AveragePercentage { get; set; }
        public Dictionary<string, int> CourseDistribution { get; set; }
    }

    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public void AddStudent(Student student)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(student.Name))
                    throw new ArgumentException("❌ Name cannot be empty!");

                if (student.Age <= 0 || student.Age > 120)
                    throw new ArgumentException("❌ Age must be between 1 and 120!");

                if (string.IsNullOrWhiteSpace(student.Course))
                    throw new ArgumentException("❌ Course cannot be empty!");

                if (string.IsNullOrWhiteSpace(student.Email))
                    throw new ArgumentException("❌ Email cannot be empty!");

                if (string.IsNullOrWhiteSpace(student.PhoneNumber) || student.PhoneNumber.Length != 10)
                    throw new ArgumentException("❌ Phone number must be 10 digits!");

                _studentRepository.Add(student);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding student: {ex.Message}");
            }
        }

        public void UpdateStudent(Student student)
        {
            try
            {
                var existingStudent = _studentRepository.GetById(student.Id);
                if (existingStudent == null)
                    throw new ArgumentException("❌ Student not found!");

                _studentRepository.Update(student);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating student: {ex.Message}");
            }
        }

        public void DeleteStudent(int id)
        {
            try
            {
                var student = _studentRepository.GetById(id);
                if (student == null)
                    throw new ArgumentException("❌ Student not found!");

                _studentRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting student: {ex.Message}");
            }
        }

        public Student GetStudentById(int id)
        {
            return _studentRepository.GetById(id);
        }

        public List<Student> GetAllStudents()
        {
            return _studentRepository.GetAll();
        }

        public List<Student> SearchStudents(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllStudents();

            return GetAllStudents()
                .Where(s => s.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           s.Course.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           s.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           s.PhoneNumber.Contains(searchTerm))
                .ToList();
        }

        public List<Student> SortStudents(string sortBy, string sortOrder)
        {
            var students = GetAllStudents();

            switch (sortBy?.ToLower())
            {
                case "name":
                    students = sortOrder == "desc" ? students.OrderByDescending(s => s.Name).ToList() : students.OrderBy(s => s.Name).ToList();
                    break;
                case "age":
                    students = sortOrder == "desc" ? students.OrderByDescending(s => s.Age).ToList() : students.OrderBy(s => s.Age).ToList();
                    break;
                case "percentage":
                    students = sortOrder == "desc" ? students.OrderByDescending(s => s.Percentage).ToList() : students.OrderBy(s => s.Percentage).ToList();
                    break;
                default:
                    students = students.OrderBy(s => s.Id).ToList();
                    break;
            }

            return students;
        }

        public DashboardStats GetDashboardStats()
        {
            var students = GetAllStudents();
            var stats = new DashboardStats
            {
                TotalStudents = students.Count,
                AverageAge = students.Count > 0 ? students.Average(s => s.Age) : 0,
                AveragePercentage = students.Count > 0 ? students.Average(s => s.Percentage) : 0,
                CourseDistribution = students.GroupBy(s => s.Course)
                    .ToDictionary(g => g.Key, g => g.Count())
            };
            return stats;
        }
    }
}