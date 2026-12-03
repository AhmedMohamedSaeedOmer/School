using Microsoft.EntityFrameworkCore;
using School.Data;
using School.Interface;
using System.Linq;

namespace School.Reposatory
{
    
    public class Teacher : ITeacher
    {
        private readonly SDbContext _context;

        public object Name { get; private set; }
        public object salary { get; private set; }

        public Teacher(SDbContext context)
        {
            _context = context;
        }

        public async Task<Teacher> CreateAsync(Teacher teachersModel)
        {
            await _context.teachers.AddAsync(teachersModel);
            return teachersModel;
        }

        
        public async Task<Teacher?> UpdateAsync(int id, Teacher teachersModel)
        {
            var existingTeacher = await GetByIdAsync(id);

            if (existingTeacher == null)
            {
                return null;
            }

            existingTeacher.Name = teachersModel.Name;
            existingTeacher.salary = teachersModel.salary;

            

            return existingTeacher;
        }

        private async Task<Teacher?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Teacher?> DeleteAsync(int id)
        {
            var TeacherModel = await _context.teachers.FirstOrDefaultAsync(t => t.Id == id);

            if (TeacherModel == null)
            {
                return null;
            }

            _context.teachers.Remove(TeacherModel);
            await _context.SaveChangesAsync();
            return TeacherModel;
        }
    }
}