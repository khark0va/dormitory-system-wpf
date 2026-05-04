using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using DormitorySystemWPF.Helpers;

namespace DormitorySystemWPF
{
    public partial class MainWindow : Window
    {
        private string currentUser;
        private string currentRole;

        public MainWindow(string login, string role)
        {
            InitializeComponent();
            currentUser = login;
            currentRole = role;

            lblUserInfo.Text = $"👤 {currentUser} | {currentRole}";

            SetupPermissions();

            // Заполнение ComboBox
            cmbTables.Items.Add("Students");
            cmbTables.Items.Add("Rooms");
            cmbTables.Items.Add("CheckIns");
            cmbTables.Items.Add("Payments");
            cmbTables.Items.Add("Violations");
            cmbTables.SelectedIndex = 0;
        }

        private void SetupPermissions()
        {
            if (currentRole == "Student")
            {
                btnAdd.IsEnabled = false;
                btnEdit.IsEnabled = false;
                btnDelete.IsEnabled = false;
            }
        }

        private void cmbTables_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadTableData();
        }

        private void LoadTableData()
        {
            if (cmbTables.SelectedItem == null) return;

            string tableName = cmbTables.SelectedItem.ToString();
            string query = $"SELECT * FROM {tableName}";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            dgData.ItemsSource = dt.DefaultView;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTableData();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgData.SelectedItem == null)
            {
                MessageBox.Show("Select a record to delete!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Delete selected record?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                string tableName = cmbTables.SelectedItem.ToString();
                DataRowView selectedRow = (DataRowView)dgData.SelectedItem;
                int id = Convert.ToInt32(selectedRow["Id"]);

                string query = $"DELETE FROM {tableName} WHERE Id = {id}";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTableData();

                MessageBox.Show("Record deleted!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDebtors_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT s.FullName, s.StudentCard, p.Amount, p.PaymentDate, p.Status
                FROM Students s
                JOIN Payments p ON s.Id = p.StudentId
                WHERE p.Status = 'overdue'";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            dgData.ItemsSource = dt.DefaultView;
        }

        private void btnProblemRooms_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT TOP 1 
                    r.RoomNumber,
                    COUNT(v.Id) as ViolationsCount
                FROM Rooms r
                LEFT JOIN CheckIns c ON r.Id = c.RoomId
                LEFT JOIN Students s ON c.StudentId = s.Id
                LEFT JOIN Violations v ON s.Id = v.StudentId
                GROUP BY r.RoomNumber, r.Id
                ORDER BY ViolationsCount DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            if (dt.Rows.Count > 0 && dt.Rows[0]["ViolationsCount"] != DBNull.Value)
            {
                MessageBox.Show($"🏆 Most problematic room: {dt.Rows[0]["RoomNumber"]}\n" +
                    $"📊 Violations count: {dt.Rows[0]["ViolationsCount"]}",
                    "Analysis", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("No violations found", "Analysis", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            LoadTableData(); // возврат к текущей таблице
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Add form will open here.\nFor now, you can add via SQL directly.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgData.SelectedItem == null)
            {
                MessageBox.Show("Select a record to edit!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MessageBox.Show("Edit: click on cell to change value, then click Refresh", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}