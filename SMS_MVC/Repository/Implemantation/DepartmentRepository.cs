using InterviewMVC.Data;
using InterviewMVC.Models.EntityModels;
using InterviewMVC.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace InterviewMVC.Repository.Implemantation
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _context;
        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<List<Department>> GetAllAsync()
        {
            return await _context.Departments.ToListAsync();
        }
    }
}