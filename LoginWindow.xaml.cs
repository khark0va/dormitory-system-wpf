using System;
using System.Data;
using System.Windows;
using DormitorySystemWPF.Helpers;
using DormitorySystemWPF.Models;

namespace DormitorySystemWPF
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent(); // Открываем окно логина
        }

        // Когда нажимаем кнопку "Войти"
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Берём то, что написал пользователь в поле "Логин"
            string login = txtLogin.Text.Trim();
            // Берём то, что написал пользователь в поле "Пароль"
            string password = txtPassword.Password.Trim();

            // Если логин или пароль пустые - показываем ошибку
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль!");
                return; // Выходим, дальше не идём
            }

            // Ищем в базе пользователя с таким логином и паролем
            string query = $@"
        SELECT Id, Login, Role, 
               (SELECT TOP 1 Id FROM Students WHERE UserId = Users.Id) AS StudentId
        FROM Users 
        WHERE Login = '{login}' AND Password = '{password}'";

            // Выполняем запрос к базе
            DataTable dt = DatabaseHelper.ExecuteQuery(query);

            // Если нашли одного пользователя (логин и пароль правильные)
            if (dt.Rows.Count == 1)
            {
                // Запоминаем данные пользователя
                UserSession.UserId = Convert.ToInt32(dt.Rows[0]["Id"]);
                UserSession.Login = dt.Rows[0]["Login"].ToString();
                UserSession.Role = dt.Rows[0]["Role"].ToString();

                // Если пользователь - студент, запоминаем его ID
                object studentId = dt.Rows[0]["StudentId"];
                UserSession.StudentId = studentId != DBNull.Value ? Convert.ToInt32(studentId) : (int?)null;

                // Открываем главное окно
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();

                // Закрываем окно логина
                this.Close();
            }
            else
            {
                // Если пользователь не найден - ошибка
                ShowError("Неверный логин или пароль!");
            }
        }

        // Показываем красную ошибку на экране
        private void ShowError(string message)
        {
            lblError.Text = message;                 // Текст ошибки
            lblError.Visibility = Visibility.Visible; // Показываем
        }
    }
}