
using InterviewMVC.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace InterviewMVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return View(students);
        }

        // ================= CREATE GET =================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await _studentService.GetCreateStudentDataAsync();
            return View(model);
        }

        // ================= CREATE POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var reloadData = await _studentService.GetCreateStudentDataAsync();

                model.Departments = reloadData.Departments;
                model.Classes = reloadData.Classes;
                model.Subjects = reloadData.Subjects;

                return View(model);
            }

            await _studentService.AddStudentAsync(model);

            return RedirectToAction(nameof(Index));
        }

        // ================= EDIT GET =================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _studentService.GetEditStudentDataAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // ================= EDIT POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CreateStudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var reloadData = await _studentService.GetCreateStudentDataAsync();

                model.Departments = reloadData.Departments;
                model.Classes = reloadData.Classes;
                model.Subjects = reloadData.Subjects;

                return View(model);
            }

            await _studentService.UpdateStudentAsync(model);

            return RedirectToAction(nameof(Index));
        }

        // ================= DETAILS =================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // ================= DELETE GET =================
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // ================= DELETE POST =================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _studentService.DeleteStudentAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

