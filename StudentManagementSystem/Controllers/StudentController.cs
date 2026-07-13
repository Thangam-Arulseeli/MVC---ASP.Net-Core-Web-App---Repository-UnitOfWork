using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories.Interfaces;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var students = _unitOfWork.Students.GetStudentsWithDepartment();
            return View(students);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_unitOfWork.Departments.GetAll(), "DepartmentId", "DepartmentName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Students.Insert(student);
                _unitOfWork.Save();
                return RedirectToAction("Index");
            }

            return View(student);
        }

        public IActionResult Edit(int id)
        {
            var student = _unitOfWork.Students.GetById(id);

            ViewBag.Departments = new SelectList(_unitOfWork.Departments.GetAll(), "DepartmentId", "DepartmentName");

            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _unitOfWork.Students.Update(student);
                _unitOfWork.Save();
                return RedirectToAction("Index");
            }

            return View(student);
        }

        public IActionResult Delete(int id)
        {
            _unitOfWork.Students.Delete(id);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }
    }
}

