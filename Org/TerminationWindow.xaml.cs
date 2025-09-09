using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Org
{
    public partial class TerminationWindow : Window
    {
        public Terminations Termination { get; private set; }
        private HR_DepartmentEntities dbContext;

        public TerminationWindow(Employees employee, int userId)
        {
            InitializeComponent();
            dbContext = new HR_DepartmentEntities();

            Termination = new Terminations
            {
                TerminationDate = DateTime.Today,
                ProcessedByUserID = userId,
                Employees = employee,
                EmployeeID = employee?.EmployeeID ?? 0
            };

            // Загрузка списка причин увольнения
            dbContext.TerminationReasons.Load();
            ((ComboBox)FindName("cmbReason")).ItemsSource = dbContext.TerminationReasons.Local.ToList();
            ((ComboBox)FindName("cmbReason")).DisplayMemberPath = "ReasonName";
            ((ComboBox)FindName("cmbReason")).SelectedValuePath = "ReasonID";

            // Настройка ComboBox для сотрудников
            if (employee == null)
            {
                dbContext.Employees.Where(e => e.IsActive == true).Load();
                ((ComboBox)FindName("cmbEmployee")).ItemsSource = dbContext.Employees.Local.ToList();
                ((ComboBox)FindName("cmbEmployee")).DisplayMemberPath = "FullName";
                ((ComboBox)FindName("cmbEmployee")).SelectedValuePath = "EmployeeID";
            }
            else
            {
                ((ComboBox)FindName("cmbEmployee")).Visibility = Visibility.Collapsed;
                ((Label)FindName("lblEmployee")).Visibility = Visibility.Collapsed;
            }

            DataContext = Termination;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Проверка выбора сотрудника (если ComboBox видим)
            if (((ComboBox)FindName("cmbEmployee")).Visibility == Visibility.Visible &&
                ((ComboBox)FindName("cmbEmployee")).SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка выбора причины
            if (((ComboBox)FindName("cmbReason")).SelectedItem == null)
            {
                MessageBox.Show("Выберите причину увольнения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Обновляем свойства из ComboBox
            if (((ComboBox)FindName("cmbEmployee")).Visibility == Visibility.Visible)
            {
                Termination.Employees = (Employees)((ComboBox)FindName("cmbEmployee")).SelectedItem;
                Termination.EmployeeID = Termination.Employees.EmployeeID;
            }

            Termination.Reason = (TerminationReasons)((ComboBox)FindName("cmbReason")).SelectedItem;
            Termination.ReasonID = Termination.Reason.ReasonID;

            // Проверка дат
            if (Termination.TerminationDate < Termination.Employees.HireDate)
            {
                MessageBox.Show("Дата увольнения не может быть раньше даты приема", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Termination.NoticeDate.HasValue && Termination.NoticeDate > Termination.TerminationDate)
            {
                MessageBox.Show("Дата уведомления не может быть позже даты увольнения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            dbContext?.Dispose();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}