using StudentAPI.Models;
using StudentAPI.Interfaces;
namespace StudentAPI.Services
{
    public class StudentRepository : IStudentRepository
    {
        private List<Students> _studentList;

        public StudentRepository()
        {
            InitializedData();
        }

        public bool DoesStudentExist(string studentID)
        {
            return _studentList.Any(s=>s.ID == studentID);
        }
        public IEnumerable<Students> All
        {
            get { return  _studentList; }
        }

        public Students Find(string studentID)
        {
            return _studentList.FirstOrDefault(s => s.ID == studentID);
        }

        public void Insert(Students student)
        {
            _studentList.Add(student);
        }

        public void Update(Students stu)
        {
            var student = this.Find(stu.ID);
            var index = _studentList.IndexOf(student);
            _studentList.RemoveAt(index);
            _studentList.Insert(index,stu);
        }

        public void Delete(string studentID)
        {
            _studentList.Remove(this.Find(studentID));
        }



        private void InitializedData() {
            _studentList = new List<Students>();
            var student1 = new Students
            {
                ID = "2022601689",
                Name = "Nguyen Duc Duong",
                Age = 22,
                ClassName = "KTPM",
                Graduate = true
            };

            var student2 = new Students
            {
                ID = "202202586",
                Name = "Le Thai Son",
                Age = 22,
                ClassName = "CNTT",
                Graduate = false
            };

            var student3 = new Students
            {
                ID = "2023091999",
                Name = "Vu Duc Dung",
                Age = 22,
                ClassName = "KHMT",
                Graduate = false
            };

            _studentList.Add(student1);
            _studentList.Add(student2);
            _studentList.Add(student3);
        }
    }
}
