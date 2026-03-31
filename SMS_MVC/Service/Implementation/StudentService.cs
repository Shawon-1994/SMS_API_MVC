// Services/Implementation/StudentService.cs
using InterviewMVC.Models.EntityModels;
using InterviewMVC.Models.ViewModels;
using InterviewMVC.Repository.Interface;
using Microsoft.EntityFrameworkCore;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StudentService(IStudentRepository studentRepository, IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<StudentDtos>> GetStudentsPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        int? departmentId,
        int? classId,
        int? subjectId)
    {
        var query = _studentRepository.GetAllQueryable();

        // 🔍 Search
        if (!string.IsNullOrEmpty(search))
            query = query.Where(s => s.Name.Contains(search) || s.Email.Contains(search));

        // 🎯 Filters
        if (departmentId.HasValue)
            query = query.Where(s => s.DepartmentId == departmentId.Value);

        if (classId.HasValue)
            query = query.Where(s => s.ClassId == classId.Value);

        if (subjectId.HasValue)
            query = query.Where(s => s.SubjectId == subjectId.Value);

        var totalCount = await query.CountAsync();

        var students = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StudentDtos
            {
                Id = s.Id,
                Name = s.Name,
                Age = s.Age,
                DepartmentName = s.Department != null ? s.Department.Name : ""
            })
            .ToListAsync();

        return new PagedResult<StudentDtos>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            Data = students
        };
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await _studentRepository.GetByIdAsync(id);
    }

    public async Task<Student> AddStudentAsync(CreateStudentViewModel model)
    {
        var student = new Student
        {
            Name = model.Name,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            Age = model.Age,
            DepartmentId = model.DepartmentId,
            ClassId = model.ClassId,
            SubjectId = model.SubjectId,
            CreatedDate = DateTime.Now
        };

        await _studentRepository.AddAsync(student);
        await _unitOfWork.CommitAsync();

        return student;
    }

    public async Task UpdateStudentAsync(CreateStudentViewModel model)
    {
        var student = await _studentRepository.GetByIdAsync(model.Id);
        if (student == null) return;

        student.Name = model.Name;
        student.Email = model.Email;
        student.PhoneNumber = model.PhoneNumber;
        student.Age = model.Age;
        student.DepartmentId = model.DepartmentId;
        student.ClassId = model.ClassId;
        student.SubjectId = model.SubjectId;

        await _studentRepository.UpdateAsync(student);
        await _unitOfWork.CommitAsync();
    }

    public async Task DeleteStudentAsync(int id)
    {
        await _studentRepository.DeleteAsync(id);
        await _unitOfWork.CommitAsync();
    }

    // 🔥 GET ALL (MVC জন্য)
    public async Task<List<StudentDtos>> GetAllStudentsAsync()
    {
        var students = await _studentRepository.GetAllAsync();
        return students.Select(s => new StudentDtos
        {
            Id = s.Id,
            Name = s.Name,
            Age = s.Age,
            DepartmentName = s.Department?.Name ?? ""
        }).ToList();
    }

    // 🔥 CREATE VIEW DATA
    public async Task<CreateStudentViewModel> GetCreateStudentDataAsync()
    {
        return new CreateStudentViewModel
        {
            Departments = await _unitOfWork.DepartmentRepository.GetAllAsync(),
            Classes = await _unitOfWork.ClassRepository.GetAllAsync(),
            Subjects = await _unitOfWork.SubjectRepository.GetAllAsync()
        };
    }

    // 🔥 EDIT VIEW DATA
    public async Task<CreateStudentViewModel?> GetEditStudentDataAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student == null) return null;

        return new CreateStudentViewModel
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            PhoneNumber = student.PhoneNumber,
            Age = student.Age,
            DepartmentId = student.DepartmentId,
            ClassId = student.ClassId,
            SubjectId = student.SubjectId,

            Departments = await _unitOfWork.DepartmentRepository.GetAllAsync(),
            Classes = await _unitOfWork.ClassRepository.GetAllAsync(),
            Subjects = await _unitOfWork.SubjectRepository.GetAllAsync()
        };
    }
}