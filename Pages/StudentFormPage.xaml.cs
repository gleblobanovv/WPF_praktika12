using System.Windows.Controls;
using System.Windows.Navigation;
using WPF_praktika7.Classes;
using WPF_praktika7.Service;

namespace WPF_praktika7.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentFormPage.xaml
    /// </summary>
    public partial class StudentFormPage : Page
    {
        private StudentsService _service = new();
        public Student _student = new();

        bool isEdit = false;

        public StudentFormPage(Student? _editStudent = null)
        {
            InitializeComponent();
            if (_editStudent != null)
            {
                _student = _editStudent;
                isEdit = true;
            }
            if (_student.Passport == null) //если сущности паспорта нет - создаем её
                _student.Passport = new();

            DataContext = _student;
        }

        private void save(object sender, EventArgs e)
        {
            if (isEdit)
            {
                _service.Commit();
            }
            else 
            {
                _service.Add(_student);
            }
            NavigationService.GoBack();
        }

        private void back(object sender, EventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
