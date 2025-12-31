using StudentREST.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentREST.Services
{
    public interface IRestService
    {
        Task<List<Students>> RefreshDataAsync();
        Task SaveStudentAsync(Students student, bool isNewStudent);
        Task DeleteStudentAsync(string id);
    }
}
