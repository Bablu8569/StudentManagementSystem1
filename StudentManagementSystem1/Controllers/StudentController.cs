using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;
using StudentManagementSystem.ViewModels;
using System;
using System.Linq;
using System.Text;
using System.IO;
namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public IActionResult Index(string searchTerm = "", string sortBy = "id", string sortOrder = "asc", int page = 1)
        {
            try
            {
                var viewModel = new StudentViewModel();

                // Search
                var students = _studentService.SearchStudents(searchTerm);

                // Sort using switch statement
                switch (sortBy?.ToLower())
                {
                    case "name":
                        students = sortOrder == "desc" ? students.OrderByDescending(s => s.Name).ToList() : students.OrderBy(s => s.Name).ToList();
                        break;
                    case "age":
                        students = sortOrder == "desc" ? students.OrderByDescending(s => s.Age).ToList() : students.OrderBy(s => s.Age).ToList();
                        break;
                    default:
                        students = students.OrderBy(s => s.Id).ToList();
                        break;
                }

                // Pagination using array
                int pageSize = 3;
                int totalStudents = students.Count;
                int totalPages = (int)Math.Ceiling(totalStudents / (double)pageSize);

                var pagedStudents = students.Skip((page - 1) * pageSize).Take(pageSize).ToArray();

                viewModel.Students = pagedStudents.ToList();
                viewModel.SearchTerm = searchTerm;
                viewModel.SortBy = sortBy;
                viewModel.SortOrder = sortOrder;
                viewModel.CurrentPage = page;
                viewModel.PageSize = pageSize;
                viewModel.TotalPages = totalPages;

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading students: {ex.Message}";
                return View(new StudentViewModel());
            }
        }

        public IActionResult Add()
        {
            return View(new StudentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Student student)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _studentService.AddStudent(student);
                    TempData["Success"] = "Student added successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            var viewModel = new StudentViewModel { Student = student };
            return View(viewModel);
        }

        public IActionResult Edit(int id)
        {
            try
            {
                var student = _studentService.GetStudentById(id);
                if (student == null)
                {
                    TempData["Error"] = "Student not found";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = new StudentViewModel { Student = student };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _studentService.UpdateStudent(student);
                    TempData["Success"] = "Student updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            var viewModel = new StudentViewModel { Student = student };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _studentService.DeleteStudent(id);
                TempData["Success"] = "Student deleted successfully!";
                return Json(new { success = true, message = "Student deleted successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
public IActionResult ExportToCsv()
        {
            try
            {
                var students = _studentService.GetAllStudents();

                

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Students");

                    // Header
                    worksheet.Cells[1, 1].Value = "ID";
                    worksheet.Cells[1, 2].Value = "Name";
                    worksheet.Cells[1, 3].Value = "Age";
                    worksheet.Cells[1, 4].Value = "Course";
                    worksheet.Cells[1, 5].Value = "Email";
                    worksheet.Cells[1, 6].Value = "Phone";
                    worksheet.Cells[1, 7].Value = "Date Of Birth";
                    worksheet.Cells[1, 8].Value = "Gender";
                    worksheet.Cells[1, 9].Value = "Percentage";

                    int row = 2;

                    foreach (var student in students)
                    {
                        worksheet.Cells[row, 1].Value = student.Id;
                        worksheet.Cells[row, 2].Value = student.Name;
                        worksheet.Cells[row, 3].Value = student.Age;
                        worksheet.Cells[row, 4].Value = student.Course;
                        worksheet.Cells[row, 5].Value = student.Email;
                        worksheet.Cells[row, 6].Value = student.PhoneNumber;
                        worksheet.Cells[row, 7].Value = student.DateOfBirth.ToString("dd-MM-yyyy");
                        worksheet.Cells[row, 8].Value = student.Gender;
                        worksheet.Cells[row, 9].Value = student.Percentage;

                        row++;
                    }

                    // Auto Fit Columns
                    worksheet.Cells.AutoFitColumns();

                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    string fileName = $"Students_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                    return File(
                        stream,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName
                    );
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Search(string term)
        {
            try
            {
                var students = _studentService.SearchStudents(term);
                return Json(students.Select(s => new { s.Id, s.Name, s.Course, s.Email }));
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }
    }
}