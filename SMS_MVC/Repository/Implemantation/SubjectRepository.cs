using InterviewMVC.Data;
using InterviewMVC.Models.EntityModels;
using InterviewMVC.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace InterviewMVC.Repository.Implemantation
{
    public class SubjectRepository: ISubjectRepository
    {
        private readonly AppDbContext _context;
        public SubjectRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Subject>> GetAllAsync()
        {
            return await _context.Subjects.ToListAsync();
        }
    }
}
