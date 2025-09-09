using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Org
{
    public partial class AdminWindow : Window
    {
        private HR_DepartmentEntities dbContext;
        private List<Employees> allEmployees;
        private List<Terminations> allTerminations;

        public AdminWindow()
        {
            InitializeComponent();
            dbContext = new HR_DepartmentEntities();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загрузка сотрудников
                dbContext.Employees.Load();
                allEmployees = dbContext.Employees.Local.ToList();
                dgEmployees.ItemsSource = allEmployees;

                // Загрузка увольнений с связанными данными
                dbContext.Terminations
                    .Include(t => t.Employees)
                    .Include(t => t.TerminationReasons)
                    .Include(t => t.Users)
                    .Load();

                allTerminations = dbContext.Terminations.Local.ToList();
                dgTerminations.ItemsSource = allTerminations;

                statusText.Text = "Данные загружены";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                statusText.Text = "Ошибка загрузки данных";
            }
        }

        private void btnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EmployeeEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                try
                {
                    var newEmployee = editWindow.Employees;
                    dbContext.Employees.Add(newEmployee);
                    dbContext.SaveChanges();
                    LoadData();
                    statusText.Text = "Сотрудник добавлен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении сотрудника: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    statusText.Text = "Ошибка добавления";
                }
            }
        }

        private void btnEditEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedEmployee = (Employees)dgEmployees.SelectedItem;
            var editWindow = new EmployeeEditWindow(selectedEmployee);
            if (editWindow.ShowDialog() == true)
            {
                try
                {
                    dbContext.SaveChanges();
                    LoadData();
                    statusText.Text = "Изменения сохранены";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении изменений: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    statusText.Text = "Ошибка сохранения";
                }
            }
        }

        private void dgEmployees_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            btnEditEmployee_Click(sender, e);
        }

        private void btnTerminate_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника для увольнения", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedEmployees = (Employees)dgEmployees.SelectedItem;
            if ((bool)!selectedEmployees.IsActive)
            {
                MessageBox.Show("Этот сотрудник уже уволен", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var terminationWindow = new TerminationWindow(selectedEmployees, CurrentUser.UserId);
            if (terminationWindow.ShowDialog() == true)
            {
                try
                {
                    // Добавляем увольнение
                    dbContext.Terminations.Add(terminationWindow.Termination);

                    // Помечаем сотрудника как неактивного
                    selectedEmployees.IsActive = false;

                    dbContext.SaveChanges();
                    LoadData();
                    statusText.Text = "Сотрудник уволен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обработке увольнения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    statusText.Text = "Ошибка увольнения";
                }
            }
        }

        private void btnAddTermination_Click(object sender, RoutedEventArgs e)
        {
            var terminationWindow = new TerminationWindow(null, CurrentUser.UserId);
            if (terminationWindow.ShowDialog() == true)
            {
                try
                {
                    dbContext.Terminations.Add(terminationWindow.Termination);

                    // Помечаем сотрудника как неактивного
                    var employee = terminationWindow.Termination.Employees;
                    employee.IsActive = false;

                    dbContext.SaveChanges();
                    LoadData();
                    statusText.Text = "Увольнение добавлено";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении увольнения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    statusText.Text = "Ошибка добавления";
                }
            }
        }

        private void btnRefreshEmployees_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                dbContext = new HR_DepartmentEntities();
                LoadData();
                statusText.Text = "Данные обновлены";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                statusText.Text = "Ошибка обновления";
            }
        }

        private void btnRefreshTerminations_Click(object sender, RoutedEventArgs e)
        {
            btnRefreshEmployees_Click(sender, e);
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = txtSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgEmployees.ItemsSource = allEmployees;
            }
            else
            {
                var filtered = allEmployees.Where(emp =>
                    emp.LastName.ToLower().Contains(searchText) ||
                    emp.FirstName.ToLower().Contains(searchText) ||
                    emp.MiddleName.ToLower().Contains(searchText) ||
                    emp.Position.ToLower().Contains(searchText) ||
                    emp.Department.ToLower().Contains(searchText)).ToList();

                dgEmployees.ItemsSource = filtered;
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var loginWindow = new MainWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            dbContext.Dispose();
        }
    }
}