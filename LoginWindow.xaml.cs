using System;
using System.Data;
using System.Windows;
using DormitorySystemWPF.Helpers;

namespace DormitorySystemWPF
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Enter login and password!");
                return;
            }

            string query = $"SELECT Role FROM Users WHERE Login='{login}' AND Password='{password}'";
            DataTable result = DatabaseHelper.ExecuteQuery(query);

            if (result.Rows.Count > 0)
            {
                string role = result.Rows[0]["Role"].ToString();
                MainWindow mainWindow = new MainWindow(login, role);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                ShowError("Invalid login or password!");
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visibility = Visibility.Visible;
        }
    }
}