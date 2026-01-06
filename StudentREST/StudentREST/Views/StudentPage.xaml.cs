using StudentREST.Models;
using StudentREST.Services;
using System.Diagnostics;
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

                Debug.WriteLine($"=== Student Set ===");
                Debug.WriteLine($"ID: {_student?.ID}");
                Debug.WriteLine($"Name: {_student?.Name}");
                Debug.WriteLine($"Age: {_student?.Age}");
                Debug.WriteLine($"ClassName: {_student?.ClassName}");
                Debug.WriteLine($"IsNew: {_isNewStudent}");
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
            if (string.IsNullOrWhiteSpace(student.Name) && string.IsNullOrWhiteSpace(student.ClassName))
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

