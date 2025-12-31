using StudentAPI.Models;

namespace StudentAPI.Interfaces
{
    public interface IStudentRepository
    {
        bool DoesStudentExist(string ID);
        IEnumerable<Students> All { get; }
        Students Find(string ID);
        void Insert(Students student);
        void Update(Students student);
        void Delete(String studentID);
    }
}
