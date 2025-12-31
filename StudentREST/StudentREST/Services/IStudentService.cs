using StudentREST.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentREST.Services
{
    public interface IStudentService
    {
        Task<List<Students>> GetStudentsAsync();
        Task SaveStudentAsync(Students student, bool isNewStudent);
        Task DeleteStudentAsync(Students student);
    }
}
