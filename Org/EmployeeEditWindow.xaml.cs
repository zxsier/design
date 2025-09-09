using System;
using System.Windows;

namespace Org
{
    public partial class EmployeeEditWindow : Window
    {
        public Employees Employees { get; private set; }

        public EmployeeEditWindow()
        {
            InitializeComponent();
            Employees = new Employees
            {
                HireDate = DateTime.Today,
                IsActive = true
            };
            DataContext = Employees;
            Title = "Добавление сотрудника";
        }

        public EmployeeEditWindow(Employees employeeToEdit)
        {
            InitializeComponent();
            Employees = employeeToEdit;
            DataContext = Employees;
            Title = "Редактирование сотрудника";
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Employees.LastName) || string.IsNullOrWhiteSpace(Employees.FirstName))
            {
                MessageBox.Show("Фамилия и имя обязательны для заполнения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Employees.BirthDate > DateTime.Today.AddYears(-14))
            {
                MessageBox.Show("Сотрудник должен быть старше 14 лет", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Employees.HireDate > DateTime.Today)
            {
                MessageBox.Show("Дата приема не может быть в будущем", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
