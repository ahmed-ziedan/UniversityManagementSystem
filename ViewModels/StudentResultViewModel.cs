namespace UniversityManagementSystem.ViewModels
{
    public class StudentResultViewModel
    {
        public string StudentName { get; set; } = string.Empty;
        public List<StudentResultRowViewModel> Results { get; set; } = new();
    }
}