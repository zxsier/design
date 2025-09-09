using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Org
{
    public partial class MainWindow : Window
    {
        private int failedAttempts = 0;
        private const int MaxFailedAttempts = 3;
        private const int CaptchaLockDuration = 10; // seconds

        public MainWindow()
        {
            InitializeComponent();
            UpdatePasswordHashes(); // Обновляем пароли при запуске приложения
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password; // Используем Password вместо Text
            string captcha = txtCaptcha.Text;

            if (failedAttempts >= MaxFailedAttempts && captchaPanel.Visibility == Visibility.Visible)
            {
                if (!ValidateCaptcha(captcha))
                {
                    ShowErrorMessage("Неверная капча. Попробуйте снова через 10 секунд.");
                    LockInterface(CaptchaLockDuration);
                    return;
                }
            }

            if (AuthenticateUser(username, password))
            {
                ResetFailedAttempts();
                ShowSuccessMessage("Вход выполнен успешно!");
                // Открыть главное окно приложения
                OpenAdminWindow();
            }
            else
            {
                HandleFailedLoginAttempt();
            }
        }

        private bool AuthenticateUser(string username, string password)
        {
            string connectionString = "data source=DESKTOP-T8C8DNH;initial catalog=HR_Department;integrated security=True;encrypt=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework";
            string query = "SELECT PasswordHash, Salt FROM Users WHERE Username = @Username";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string storedHash = reader["PasswordHash"].ToString();
                        string salt = reader["Salt"].ToString();
                        string inputHash = PasswordHasher.ComputeHash(password, salt);

                        // Отладочная информация
                        Console.WriteLine($"Stored Hash: {storedHash}");
                        Console.WriteLine($"Input Hash: {inputHash}");

                        if (storedHash == inputHash)
                        {
                            LogLoginAttempt(username, true);
                            return true;
                        }
                    }
                }
            }

            LogLoginAttempt(username, false);
            return false;
        }

        private void HandleFailedLoginAttempt()
        {
            failedAttempts++;
            if (failedAttempts >= MaxFailedAttempts)
            {
                ShowCaptcha();
            }
            ShowErrorMessage("Неверный логин или пароль.");
        }

        private void ShowCaptcha()
        {
            captchaPanel.Visibility = Visibility.Visible;
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            // Логика генерации капчи
            string captchaText = "1234"; // Пример капчи
            captchaTextBlock.Text = captchaText;
        }

        private bool ValidateCaptcha(string input)
        {
            return input == captchaTextBlock.Text;
        }

        private void LockInterface(int seconds)
        {
            btnLogin.IsEnabled = false;
            Task.Delay(seconds * 1000).ContinueWith(_ => btnLogin.IsEnabled = true);
        }

        private void ResetFailedAttempts()
        {
            failedAttempts = 0;
            captchaPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowErrorMessage(string message)
        {
            lblError.Text = message;
            errorMessage.Visibility = Visibility.Visible;
        }

        private void ShowSuccessMessage(string message)
        {
            lblError.Text = message;
            errorMessage.Visibility = Visibility.Visible;
            errorMessage.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
        }

        private void LogLoginAttempt(string username, bool isSuccess)
        {
            string connectionString = "data source=DESKTOP-T8C8DNH;initial catalog=HR_Department;integrated security=True;encrypt=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework";
            string query = "INSERT INTO LoginHistory (UserID, LoginTime, IPAddress, IsSuccess) VALUES ((SELECT UserID FROM Users WHERE Username = @Username), GETDATE(), @IPAddress, @IsSuccess)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@IPAddress", "127.0.0.1"); // Пример IP-адреса
                command.Parameters.AddWithValue("@IsSuccess", isSuccess);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private void OpenAdminWindow()
        {
            AdminWindow adminWindow = new AdminWindow();
            adminWindow.Show();
            this.Close();
        }

        private void UpdatePasswordHashes()
        {
            string connectionString = "data source=DESKTOP-T8C8DNH;initial catalog=HR_Department;integrated security=True;encrypt=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework";

            // Пример обновления пароля для пользователя admin
            UpdatePasswordHash(connectionString, "admin", "123", "SALT1");

            // Пример обновления пароля для пользователя hr1
            UpdatePasswordHash(connectionString, "hr1", "666", "SALT2");

            // Пример обновления пароля для пользователя manager1
            UpdatePasswordHash(connectionString, "manager1", "777", "SALT3");

            // Пример обновления пароля для пользователя user1
            UpdatePasswordHash(connectionString, "user1", "888", "SALT4");

            Console.WriteLine("Пароли успешно обновлены.");
        }

        private void UpdatePasswordHash(string connectionString, string username, string password, string salt)
        {
            string hashedPassword = PasswordHasher.ComputeHash(password, salt);
            string query = "UPDATE Users SET PasswordHash = @PasswordHash WHERE Username = @Username";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                command.Parameters.AddWithValue("@Username", username);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
