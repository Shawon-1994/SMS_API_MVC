using InterviewMVC.Data;
using InterviewMVC.Models.EntityModels;
using InterviewMVC.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace InterviewMVC.Repository.Implemantation
{
    public class ClassRepository:IClassRepository
    {
        private readonly AppDbContext _context;
        public ClassRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Class>> GetAllAsync()
        {
            return await _context.Classes.ToListAsync();
        }
    }
}
