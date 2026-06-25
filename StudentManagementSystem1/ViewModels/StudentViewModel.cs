using System;
using System.Collections.Generic;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.ViewModels
{
    public class StudentViewModel
    {
        public Student Student { get; set; }
        public List<Student> Students { get; set; }
        public string SearchTerm { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public string[] AvailableCourses { get; set; } = { "Computer Science", "Mathematics", "Physics", "Chemistry", "Biology", "Engineering" };
        public string[] Genders { get; set; } = { "Male", "Female", "Other" };
        public string[] HobbyOptions { get; set; } = { "Reading", "Sports", "Music", "Travel", "Gaming" };
    }
}