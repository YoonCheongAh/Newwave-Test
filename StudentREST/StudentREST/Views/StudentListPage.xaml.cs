using StudentREST.Models;
using StudentREST.Services;
namespace StudentREST.Views
{
    public partial class StudentListPage : ContentPage
    {
        IStudentService _studentService;
        public StudentListPage(IStudentService service)
        {
            InitializeComponent();
            _studentService = service;
        }

        protected async override void OnAppearing()
        {
            base.OnAppearing();
            collectionView.ItemsSource = await _studentService.GetStudentsAsync();
        }

        async void OnAddStudentClicked(object sender, EventArgs e)
        {
            var navigationParameter = new Dictionary<string, object>()
            {
                {"Students", new Students{ID = Guid.NewGuid().ToString()} }
            };
            await Shell.Current.GoToAsync(nameof(StudentPage), navigationParameter);
        }

        async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var navigationParameter = new Dictionary<string, object>()
            {
                {nameof(Students), e.CurrentSelection.FirstOrDefault() as Students }
            };
            await Shell.Current.GoToAsync(nameof(StudentPage), navigationParameter);
            collectionView.SelectedItem = null;
        }
    }
}
