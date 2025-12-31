using StudentREST.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentREST.Services
{
    public class StudentService : IStudentService
    {
        IRestService _restService;

        public StudentService(IRestService restService)
        {
            _restService= restService;
        }

        public Task<List<Students>> GetStudentsAsync()
        {
            return _restService.RefreshDataAsync();
        }

        public Task SaveStudentAsync(Students student, bool isNewStudent=false)
        {
            return _restService.SaveStudentAsync(student, isNewStudent);
        }

        public Task DeleteStudentAsync(Students student)
        {
            return _restService.DeleteStudentAsync(student.ID);
        }
    }
}
