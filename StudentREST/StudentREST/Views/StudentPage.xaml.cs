using StudentREST.Models;
using StudentREST.Services;
namespace StudentREST.Views
{
    [QueryProperty(nameof(Student), "Students")]
    public partial class StudentPage : ContentPage
    {
        IStudentService _studentService;
        Students _student;
        bool _isNewStudent;

        public Students Student
        {
            get => _student;
            set
            {
                _isNewStudent = isNewStudent(value);
                _student = value;
                OnPropertyChanged();
            }
        }

        public StudentPage(IStudentService service)
        {
            InitializeComponent();
            _studentService = service;
            BindingContext = this;
        }

        bool isNewStudent(Students student)
        {
            if (student == null)
            {
                return true;
            }
            if (string.IsNullOrWhiteSpace(student.Name) && string.IsNullOrWhiteSpace(student.className))
                return true;
            return false;
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            await _studentService.SaveStudentAsync(Student, _isNewStudent);
            await Shell.Current.GoToAsync("..");
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            await _studentService.DeleteStudentAsync(Student);
            await Shell.Current.GoToAsync("..");
        }

        async void OnCancelButtonClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}

