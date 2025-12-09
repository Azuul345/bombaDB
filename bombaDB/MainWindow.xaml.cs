using bombaDB.data;
using bombaDB.models;
using System.Windows;

namespace bombaDB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private StudentDBContext db;
        public MainWindow()
        {
            InitializeComponent();
            db = new StudentDBContext();
            LoadStudent();


        }
        private void LoadStudent()
        {
            var student = db._students.ToList();
            StudentListorBox.ItemsSource = student;
        }
        private void Addstudents_Click(object sender, RoutedEventArgs e)
        {
            var studentName = StudentButtonTextBox.Text;

            var newStudent = new Students();
            newStudent.Name = studentName;

            db._students.Add(newStudent);
            db.SaveChanges();

            StudentButtonTextBox.Text = string.Empty;
            LoadStudent();
        }

        private void DeleteStudents_Click(object sender, RoutedEventArgs e)
        {
            var selectedStudent = StudentListorBox.SelectedItem as Students;
            if (selectedStudent != null)
            {
                db._students.Remove(selectedStudent);
                db.SaveChanges();
                LoadStudent();
            }
        }

        private void UpdateBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedStudent = StudentListorBox.SelectedItem as Students;

            if (selectedStudent != null)
            {
                return;
            }
            selectedStudent.Name = "Potatis";
            db.SaveChanges();
            LoadStudent();
        }
    }
}