using System;
using System.Collections.Generic;
using System.Linq;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Repositories
{
    public interface IStudentRepository
    {
        void Add(Student student);
        void Update(Student student);
        void Delete(int id);
        Student GetById(int id);
        List<Student> GetAll();
    }

    public class StudentRepository : IStudentRepository
    {
        private static List<Student> students = new List<Student>();
        private static int nextId = 1;

        static StudentRepository()
        {
            // Adding sample data
            students.Add(new Student
            {
                Id = nextId++,
                Name = "Bablu Yadav",
                Age = 20,
                Course = "Computer Science",
                Email = "bablu@example.com",
                PhoneNumber = "9631569255",
                DateOfBirth = new DateTime(2003, 5, 15),
                Gender = "Male",
                Hobbies = "Reading,Sports",
                FavoriteColor = "#ff0000",
                Percentage = 85.5
            });
            students.Add(new Student
            {
                Id = nextId++,
                Name = "Manish Kumar",
                Age = 22,
                Course = "Mathematics",
                Email = "manish@example.com",
                PhoneNumber = "0987654321",
                DateOfBirth = new DateTime(2001, 8, 20),
                Gender = "Male",
                Hobbies = "Music,Reading",
                FavoriteColor = "#0000ff",
                Percentage = 92.0
            });
        }

        public void Add(Student student)
        {
            student.Id = nextId++;
            students.Add(student);
        }

        public void Update(Student student)
        {
            var existingStudent = GetById(student.Id);
            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Age = student.Age;
                existingStudent.Course = student.Course;
                existingStudent.Email = student.Email;
                existingStudent.PhoneNumber = student.PhoneNumber;
                existingStudent.DateOfBirth = student.DateOfBirth;
                existingStudent.Gender = student.Gender;
                existingStudent.Hobbies = student.Hobbies;
                existingStudent.FavoriteColor = student.FavoriteColor;
                existingStudent.Percentage = student.Percentage;
            }
        }

        public void Delete(int id)
        {
            var student = GetById(id);
            if (student != null)
            {
                students.Remove(student);
            }
        }

        public Student GetById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        public List<Student> GetAll()
        {
            return students.ToList();
        }
    }
}