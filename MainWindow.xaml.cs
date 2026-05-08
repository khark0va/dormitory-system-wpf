using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DormitorySystemWPF.Helpers;
using DormitorySystemWPF.Models;

namespace DormitorySystemWPF
{
    public partial class MainWindow : Window
    {
        // Какая таблица сейчас открыта (Студенты, Комнаты и т.д.)
        private string currentTable = "Students";
        // Данные таблицы
        private DataTable currentData;

        // Конструктор - запускается при открытии окна
        public MainWindow()
        {
            InitializeComponent();      // Показываем окно
            Loaded += MainWindow_Loaded; // После загрузки вызываем этот метод
        }

        // ЧТО ДЕЛАЕМ ПРИ ЗАГРУЗКЕ 
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Показываем роль и логин пользователя вверху экрана
            lblRole.Text = UserSession.Role;
            lblUser.Text = $" {UserSession.Login}";

            // В зависимости от роли - показываем разные кнопки и таблицы
            if (UserSession.IsKomendant)
            {
                ShowAllButtons();        // Комендант видит всё
                LoadTable("Students");   // Показываем студентов
            }
            else if (UserSession.IsBuhgalter)
            {
                ShowBuhgalterButtons();  // Бухгалтер видит меньше
                LoadTable("Payments");   // Показываем платежи
            }
            else if (UserSession.IsStudent)
            {
                ShowStudentButtons();    // Студент видит только свои данные
                LoadStudentData();       // Показываем инфу о студенте
            }
        }

        //  НАСТРАИВАЕМ КНОПКИ 
        // Для Коменданта - всё видно
        private void ShowAllButtons()
        {
            btnAdd.Visibility = Visibility.Visible;        // Кнопка Добавить
            btnEdit.Visibility = Visibility.Visible;       // Кнопка Редактировать
            btnDelete.Visibility = Visibility.Visible;     // Кнопка Удалить
            btnRefresh.Visibility = Visibility.Visible;    // Обновить
            btnStudents.Visibility = Visibility.Visible;   // Студенты
            btnRooms.Visibility = Visibility.Visible;      // Комнаты
            btnCheckIns.Visibility = Visibility.Visible;   // Заселения
            btnPayments.Visibility = Visibility.Visible;   // Платежи
            btnViolations.Visibility = Visibility.Visible; // Нарушения
            btnDebtors.Visibility = Visibility.Visible;    // Список должников
            btnProblemRoom.Visibility = Visibility.Visible;// Проблемные комнаты
            // Кнопки для студента - скрываем, коменданту не нужны
            btnMyPayments.Visibility = Visibility.Collapsed;
            btnMyViolations.Visibility = Visibility.Collapsed;
            txtStudentInfo.Visibility = Visibility.Collapsed;
        }

        // Для Бухгалтера - без нарушений и без удаления
        private void ShowBuhgalterButtons()
        {
            btnAdd.Visibility = Visibility.Visible;
            btnEdit.Visibility = Visibility.Visible;
            btnDelete.Visibility = Visibility.Collapsed;   // Не может удалять
            btnRefresh.Visibility = Visibility.Visible;
            btnStudents.Visibility = Visibility.Visible;
            btnRooms.Visibility = Visibility.Visible;
            btnCheckIns.Visibility = Visibility.Visible;
            btnPayments.Visibility = Visibility.Visible;
            btnViolations.Visibility = Visibility.Collapsed; // Нарушения скрыты
            btnDebtors.Visibility = Visibility.Visible;
            btnProblemRoom.Visibility = Visibility.Visible;
            btnMyPayments.Visibility = Visibility.Collapsed;
            btnMyViolations.Visibility = Visibility.Collapsed;
            txtStudentInfo.Visibility = Visibility.Collapsed;
        }

        // Для Студента - только просмотр своих данных
        private void ShowStudentButtons()
        {
            btnAdd.Visibility = Visibility.Collapsed;      // Не может добавлять
            btnEdit.Visibility = Visibility.Collapsed;     // Не может редактировать
            btnDelete.Visibility = Visibility.Collapsed;   // Не может удалять
            btnRefresh.Visibility = Visibility.Visible;    // Только обновить
            // Скрываем всё лишнее
            btnStudents.Visibility = Visibility.Collapsed;
            btnRooms.Visibility = Visibility.Collapsed;
            btnCheckIns.Visibility = Visibility.Collapsed;
            btnPayments.Visibility = Visibility.Collapsed;
            btnViolations.Visibility = Visibility.Collapsed;
            btnDebtors.Visibility = Visibility.Collapsed;
            btnProblemRoom.Visibility = Visibility.Collapsed;
            // Показываем кнопки для студента
            btnMyPayments.Visibility = Visibility.Visible;   // Мои платежи
            btnMyViolations.Visibility = Visibility.Visible; // Мои нарушения
            txtStudentInfo.Visibility = Visibility.Visible;  // Заголовок "Мои данные"
        }

        //  ЗАГРУЖАЕМ ДАННЫЕ 
        // Загружаем данные студента, который вошёл в систему
        private void LoadStudentData()
        {
            WelcomePanel.Visibility = Visibility.Collapsed; // Убираем приветствие
            // SQL запрос - берём данные только текущего студента
            string query = $@"
                SELECT 
                    FullName as 'ФИО', 
                    StudentCard as 'Студенческий билет', 
                    Phone as 'Телефон'
                FROM Students WHERE Id = {UserSession.StudentId}";

            currentData = DatabaseHelper.ExecuteQuery(query); // Выполняем запрос
            dgData.ItemsSource = currentData.DefaultView;     // Показываем в таблице
            lblStatus.Text = "Ваши данные";
        }

        // Загружаем любую таблицу (передаём имя)
        private void LoadTable(string tableName)
        {
            // Бухгалтер может видеть только платежи
            if (UserSession.IsBuhgalter && tableName != "Payments" && tableName != "Students" && tableName != "Rooms")
            {
                tableName = "Payments";
            }

            currentTable = tableName;                        // Запоминаем какая таблица
            WelcomePanel.Visibility = Visibility.Collapsed;  // Убираем приветствие

            string query = GetSelectQuery(tableName);        // Получаем SQL запрос
            currentData = DatabaseHelper.ExecuteQuery(query); // Выполняем
            dgData.ItemsSource = currentData.DefaultView;    // Показываем
            lblStatus.Text = $"Таблица: {tableName} | Записей: {currentData.Rows.Count}";
        }

        // СОЗДАЁМ КРАСИВЫЕ ПОЛЯ ДЛЯ ОКОН
        // Создаём красивое текстовое поле (тёмный фон, белый текст)
        private TextBox CreateStyledTextBox()
        {
            return new TextBox
            {
                Height = 30,
                Margin = new Thickness(0, 0, 0, 15),
                Background = new SolidColorBrush(Color.FromRgb(45, 45, 45)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(60, 60, 60)),
                BorderThickness = new Thickness(1),
                CaretBrush = Brushes.White
            };
        }

        // Создаём красивую надпись (белый текст)
        private TextBlock CreateStyledLabel(string text)
        {
            return new TextBlock
            {
                Text = text,
                Margin = new Thickness(0, 0, 0, 5),
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold
            };
        }

        // Создаём красивый выпадающий список
        private ComboBox CreateStyledComboBox()
        {
            return new ComboBox
            {
                Height = 30,
                Margin = new Thickness(0, 0, 0, 15),
                Background = new SolidColorBrush(Color.FromRgb(35, 35, 35)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(60, 60, 60)),
                BorderThickness = new Thickness(1)
            };
        }

        // Создаём красивую кнопку
        private Button CreateStyledButton(string content, SolidColorBrush background)
        {
            return new Button
            {
                Content = content,
                Height = 35,
                Background = background,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 10, 0, 0),
                Cursor = System.Windows.Input.Cursors.Hand,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold
            };
        }

        // Тёмный список для окна заселения
        private ComboBox CreateDarkComboBox()
        {
            return new ComboBox
            {
                Height = 35,
                Margin = new Thickness(0, 0, 0, 15),
                Background = new SolidColorBrush(Color.FromRgb(35, 35, 35)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(60, 60, 60)),
                BorderThickness = new Thickness(1),
                FontSize = 13
            };
        }

        // Тёмный выбор даты для окна заселения
        private DatePicker CreateDarkDatePicker()
        {
            return new DatePicker
            {
                Height = 35,
                Margin = new Thickness(0, 0, 0, 15),
                Background = new SolidColorBrush(Color.FromRgb(35, 35, 35)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(60, 60, 60)),
                BorderThickness = new Thickness(1),
                FontSize = 13
            };
        }

        //  SQL ЗАПРОСЫ ДЛЯ ТАБЛИЦ 
        // Возвращает SQL запрос в зависимости от таблицы
        private string GetSelectQuery(string table)
        {
            switch (table)
            {
                case "Students": // Студенты
                    return "SELECT Id, FullName AS 'ФИО', StudentCard AS 'Студенческий билет', Phone AS 'Телефон' FROM Students";
                case "Rooms": // Комнаты
                    return "SELECT Id, RoomNumber AS 'Номер комнаты', MaxStudents AS 'Макс. студентов' FROM Rooms";
                case "CheckIns": // Заселения
                    return @"
                        SELECT ci.Id, 
                               s.FullName AS 'Студент', 
                               r.RoomNumber AS 'Комната', 
                               ci.CheckInDate AS 'Дата заселения', 
                               ci.CheckOutDate AS 'Дата выселения'
                        FROM CheckIns ci
                        LEFT JOIN Students s ON ci.StudentId = s.Id
                        LEFT JOIN Rooms r ON ci.RoomId = r.Id";
                case "Payments": // Платежи
                    return @"
                        SELECT p.Id, 
                               s.FullName AS 'Студент', 
                               p.Amount AS 'Сумма', 
                               p.PaymentDate AS 'Дата платежа', 
                               p.Status AS 'Статус'
                        FROM Payments p
                        JOIN Students s ON p.StudentId = s.Id";
                case "Violations": // Нарушения
                    return @"
                        SELECT v.Id, 
                               s.FullName AS 'Студент', 
                               v.ViolationDate AS 'Дата нарушения', 
                               v.Description AS 'Описание', 
                               v.FineAmount AS 'Штраф'
                        FROM Violations v
                        JOIN Students s ON v.StudentId = s.Id";
                default:
                    return "";
            }
        }

        // КНОПКИ ПЕРЕКЛЮЧЕНИЯ ТАБЛИЦ 
        private void BtnStudents_Click(object sender, RoutedEventArgs e) => LoadTable("Students");
        private void BtnRooms_Click(object sender, RoutedEventArgs e) => LoadTable("Rooms");
        private void BtnCheckIns_Click(object sender, RoutedEventArgs e) => LoadTable("CheckIns");
        private void BtnPayments_Click(object sender, RoutedEventArgs e) => LoadTable("Payments");
        private void BtnViolations_Click(object sender, RoutedEventArgs e) => LoadTable("Violations");
        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadTable(currentTable);

        //  КНОПКА ДОБАВИТЬ 
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Проверка: студент не может добавлять
            if (UserSession.IsStudent)
            {
                MessageBox.Show("У вас нет прав на добавление!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Бухгалтер может добавлять только платежи
            if (UserSession.IsBuhgalter && currentTable != "Payments")
            {
                MessageBox.Show("Бухгалтер может добавлять только платежи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Открываем нужное окно для добавления
            switch (currentTable)
            {
                case "Students": AddStudent(); break;
                case "Rooms": AddRoom(); break;
                case "CheckIns": AddCheckIn(); break;
                case "Payments": AddPayment(); break;
                case "Violations": AddViolation(); break;
                default: MessageBox.Show("Добавление для этой таблицы недоступно"); break;
            }
        }

        // Окно добавления студента
        private void AddStudent()
        {
            var dialog = CreateDialog("Добавить студента"); // Новое окно
            var panel = CreateFormPanel();                 // Панель внутри окна

            // Поле: ФИО
            panel.Children.Add(CreateStyledLabel("ФИО:"));
            var txtName = CreateStyledTextBox();
            panel.Children.Add(txtName);

            // Поле: Студенческий билет
            panel.Children.Add(CreateStyledLabel("Студенческий билет:"));
            var txtCard = CreateStyledTextBox();
            panel.Children.Add(txtCard);

            // Поле: Телефон
            panel.Children.Add(CreateStyledLabel("Телефон:"));
            var txtPhone = CreateStyledTextBox();
            txtPhone.Margin = new Thickness(0, 0, 0, 20);
            panel.Children.Add(txtPhone);

            // Кнопка сохранить
            var btnSave = CreateStyledButton("Сохранить", new SolidColorBrush(Color.FromRgb(0, 100, 0)));
            btnSave.Click += (s, args) =>
            {
                // Проверяем, что поля не пустые
                if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtCard.Text))
                {
                    MessageBox.Show("Заполните ФИО и студенческий билет!");
                    return;
                }

                // Добавляем студента в базу (N' - для русских букв)
                string query = $@"INSERT INTO Students (FullName, StudentCard, Phone) 
                    VALUES (N'{txtName.Text}', '{txtCard.Text}', '{txtPhone.Text}')";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTable("Students");           // Обновляем таблицу
                dialog.Close();                  // Закрываем окно
                MessageBox.Show("Студент успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            };
            panel.Children.Add(btnSave);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        // Окно добавления комнаты
        private void AddRoom()
        {
            var dialog = CreateDialog("Добавить комнату");
            var panel = CreateFormPanel();

            panel.Children.Add(CreateStyledLabel("Номер комнаты:"));
            var txtNumber = CreateStyledTextBox();
            panel.Children.Add(txtNumber);

            panel.Children.Add(CreateStyledLabel("Макс. студентов:"));
            var cmbMax = CreateStyledComboBox();
            cmbMax.Items.Add("2");
            cmbMax.Items.Add("3");
            cmbMax.Items.Add("4");
            cmbMax.SelectedIndex = 2;  // По умолчанию 4
            panel.Children.Add(cmbMax);

            var btnSave = CreateStyledButton("Сохранить", new SolidColorBrush(Color.FromRgb(0, 100, 0)));
            btnSave.Click += (s, args) =>
            {
                if (string.IsNullOrEmpty(txtNumber.Text))
                {
                    MessageBox.Show("Введите номер комнаты!");
                    return;
                }

                string query = $@"INSERT INTO Rooms (RoomNumber, MaxStudents) 
                          VALUES ('{txtNumber.Text}', {cmbMax.Text})";

                int result = DatabaseHelper.ExecuteNonQuery(query);
                if (result > 0)
                {
                    LoadTable("Rooms");
                    dialog.Close();
                    MessageBox.Show($"Комната {txtNumber.Text} успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            };
            panel.Children.Add(btnSave);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        // Окно добавления платежа
        private void AddPayment()
        {
            var dialog = CreateDialog("Добавить платёж");
            var panel = CreateFormPanel();

            // Выбор студента
            panel.Children.Add(CreateStyledLabel("Студент:"));
            var cmbStudent = CreateStyledComboBox();
            var students = DatabaseHelper.ExecuteQuery("SELECT Id, FullName FROM Students");
            foreach (DataRow row in students.Rows)
                cmbStudent.Items.Add($"{row["Id"]} - {row["FullName"]}");
            if (cmbStudent.Items.Count > 0) cmbStudent.SelectedIndex = 0;
            panel.Children.Add(cmbStudent);

            panel.Children.Add(CreateStyledLabel("Сумма:"));
            var txtAmount = CreateStyledTextBox();
            panel.Children.Add(txtAmount);

            panel.Children.Add(CreateStyledLabel("Статус:"));
            var cmbStatus = CreateStyledComboBox();
            cmbStatus.Items.Add("оплачено");
            cmbStatus.Items.Add("ожидание");
            cmbStatus.Items.Add("просрочка");
            cmbStatus.SelectedIndex = 0;
            panel.Children.Add(cmbStatus);

            var btnSave = CreateStyledButton("Сохранить", new SolidColorBrush(Color.FromRgb(0, 100, 0)));
            btnSave.Click += (s, args) =>
            {
                if (cmbStudent.SelectedItem == null || string.IsNullOrEmpty(txtAmount.Text))
                {
                    MessageBox.Show("Выберите студента и укажите сумму!");
                    return;
                }
                int studentId = int.Parse(cmbStudent.SelectedItem.ToString().Split('-')[0].Trim());
                string query = $@"INSERT INTO Payments (StudentId, Amount, PaymentDate, Status) 
                    VALUES ({studentId}, {txtAmount.Text.Replace(',', '.')}, '{DateTime.Now:yyyy-MM-dd}', N'{cmbStatus.Text}')";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTable("Payments");
                dialog.Close();
                MessageBox.Show("Платёж успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            };
            panel.Children.Add(btnSave);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        // Окно добавления нарушения
        private void AddViolation()
        {
            var dialog = CreateDialog("Добавить нарушение");
            var panel = CreateFormPanel();

            panel.Children.Add(CreateStyledLabel("Студент:"));
            var cmbStudent = CreateStyledComboBox();
            var students = DatabaseHelper.ExecuteQuery("SELECT Id, FullName FROM Students");
            foreach (DataRow row in students.Rows)
                cmbStudent.Items.Add($"{row["Id"]} - {row["FullName"]}");
            if (cmbStudent.Items.Count > 0) cmbStudent.SelectedIndex = 0;
            panel.Children.Add(cmbStudent);

            panel.Children.Add(CreateStyledLabel("Описание нарушения:"));
            var txtDesc = new TextBox
            {
                Margin = new Thickness(0, 0, 0, 15),
                Height = 60,
                TextWrapping = TextWrapping.Wrap,
                Background = new SolidColorBrush(Color.FromRgb(45, 45, 45)),
                Foreground = Brushes.White
            };
            panel.Children.Add(txtDesc);

            panel.Children.Add(CreateStyledLabel("Штраф (₽):"));
            var txtFine = CreateStyledTextBox();
            txtFine.Margin = new Thickness(0, 0, 0, 20);
            panel.Children.Add(txtFine);

            var btnSave = CreateStyledButton("Сохранить", new SolidColorBrush(Color.FromRgb(0, 100, 0)));
            btnSave.Click += (s, args) =>
            {
                if (cmbStudent.SelectedItem == null || string.IsNullOrEmpty(txtDesc.Text))
                {
                    MessageBox.Show("Выберите студента и опишите нарушение!");
                    return;
                }
                int studentId = int.Parse(cmbStudent.SelectedItem.ToString().Split('-')[0].Trim());
                string fine = string.IsNullOrEmpty(txtFine.Text) ? "0" : txtFine.Text.Replace(',', '.');
                string query = $@"INSERT INTO Violations (StudentId, ViolationDate, Description, FineAmount) 
                    VALUES ({studentId}, '{DateTime.Now:yyyy-MM-dd}', N'{txtDesc.Text}', {fine})";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTable("Violations");
                dialog.Close();
                MessageBox.Show("Нарушение успешно добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            };
            panel.Children.Add(btnSave);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        // Окно заселения студента
        private void AddCheckIn()
        {
            var dialog = new Window
            {
                Title = "Заселить студента",
                Width = 480,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(Color.FromRgb(25, 25, 25)),
                Foreground = Brushes.White
            };

            var panel = new StackPanel { Margin = new Thickness(20) };

            // Выбираем студента
            panel.Children.Add(new TextBlock
            {
                Text = "Выберите студента:",
                Margin = new Thickness(0, 0, 0, 8),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            });
            var cmbStudent = CreateDarkComboBox();
            var students = DatabaseHelper.ExecuteQuery("SELECT Id, FullName FROM Students ORDER BY FullName");
            foreach (DataRow row in students.Rows)
                cmbStudent.Items.Add($"{row["Id"]} - {row["FullName"]}");
            if (cmbStudent.Items.Count > 0) cmbStudent.SelectedIndex = 0;
            panel.Children.Add(cmbStudent);

            // Выбираем комнату
            panel.Children.Add(new TextBlock
            {
                Text = "Выберите комнату:",
                Margin = new Thickness(0, 0, 0, 8),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            });
            var cmbRoom = CreateDarkComboBox();
            var rooms = DatabaseHelper.ExecuteQuery("SELECT Id, RoomNumber, MaxStudents FROM Rooms ORDER BY RoomNumber");
            foreach (DataRow row in rooms.Rows)
                cmbRoom.Items.Add($"{row["Id"]} - Комната {row["RoomNumber"]} (макс: {row["MaxStudents"]} чел.)");
            if (cmbRoom.Items.Count > 0) cmbRoom.SelectedIndex = 0;
            panel.Children.Add(cmbRoom);

            // Выбираем дату заселения
            panel.Children.Add(new TextBlock
            {
                Text = "Дата заселения:",
                Margin = new Thickness(0, 0, 0, 8),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold
            });
            var dpCheckIn = CreateDarkDatePicker();
            dpCheckIn.SelectedDate = DateTime.Now;
            panel.Children.Add(dpCheckIn);

            // Кнопка "Заселить"
            var btnSave = new Button
            {
                Content = "ЗАСЕЛИТЬ СТУДЕНТА",
                Height = 45,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Background = new SolidColorBrush(Color.FromRgb(0, 100, 0)),
                Foreground = Brushes.White,
                Margin = new Thickness(0, 15, 0, 0),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            btnSave.Click += (s, args) =>
            {
                if (cmbStudent.SelectedItem == null || cmbRoom.SelectedItem == null)
                {
                    MessageBox.Show("Выберите студента и комнату!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int studentId = int.Parse(cmbStudent.SelectedItem.ToString().Split('-')[0].Trim());
                int roomId = int.Parse(cmbRoom.SelectedItem.ToString().Split('-')[0].Trim());

                // Проверка: студент уже где-то живёт?
                string checkStudentQuery = $@"
                    SELECT COUNT(*) FROM CheckIns 
                    WHERE StudentId = {studentId} AND CheckOutDate IS NULL";
                int activeCheckIns = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkStudentQuery));
                if (activeCheckIns > 0)
                {
                    MessageBox.Show("Студент уже заселён в другую комнату!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка: в комнате есть место?
                string checkRoomQuery = $@"
                    SELECT COUNT(*) as CurrentCount, r.MaxStudents 
                    FROM CheckIns ci
                    JOIN Rooms r ON ci.RoomId = r.Id
                    WHERE ci.RoomId = {roomId} AND ci.CheckOutDate IS NULL
                    GROUP BY r.MaxStudents";
                DataTable roomCheck = DatabaseHelper.ExecuteQuery(checkRoomQuery);
                if (roomCheck.Rows.Count > 0)
                {
                    int currentCount = Convert.ToInt32(roomCheck.Rows[0]["CurrentCount"]);
                    int maxStudents = Convert.ToInt32(roomCheck.Rows[0]["MaxStudents"]);
                    if (currentCount >= maxStudents)
                    {
                        MessageBox.Show($"Комната заполнена! Максимум {maxStudents} студентов.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Заселяем студента
                string query = $@"INSERT INTO CheckIns (StudentId, RoomId, CheckInDate) 
                    VALUES ({studentId}, {roomId}, '{dpCheckIn.SelectedDate.Value.ToString("yyyy-MM-dd")}')";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTable("CheckIns");
                dialog.Close();
                MessageBox.Show("Студент успешно заселён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            };
            panel.Children.Add(btnSave);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        //  КНОПКА РЕДАКТИРОВАТЬ 
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            // Студент не может редактировать
            if (UserSession.IsStudent)
            {
                MessageBox.Show("У вас нет прав на редактирование!");
                return;
            }

            // Ничего не выбрано?
            if (dgData.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для редактирования!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgData.SelectedItem; // Берём выбранную строку
            int id = Convert.ToInt32(row["Id"]);                // Берём ID

            // Бухгалтер может редактировать только платежи
            if (UserSession.IsBuhgalter && currentTable != "Payments")
            {
                MessageBox.Show("Бухгалтер может редактировать только платежи!");
                return;
            }

            // Открываем окно редактирования
            switch (currentTable)
            {
                case "Students": EditStudent(id, row); break;
                case "Rooms": EditRoom(id, row); break;
                case "Payments": EditPayment(id, row); break;
                case "CheckIns": EditCheckIn(id, row); break;
                default: MessageBox.Show($"Редактирование {currentTable} будет доступно позже"); break;
            }
        }

        // Окно редактирования студента
        private void EditStudent(int id, DataRowView row)
        {
            var dialog = CreateDialog("Редактировать студента");
            var panel = CreateFormPanel();

            panel.Children.Add(CreateStyledLabel("ФИО:"));
            var txtName = CreateStyledTextBox();
            txtName.Text = row["ФИО"].ToString();        // Старое значение
            panel.Children.Add(txtName);

            panel.Children.Add(CreateStyledLabel("Студенческий билет:"));
            var txtCard = CreateStyledTextBox();
            txtCard.Text = row["Студенческий билет"].ToString();
            panel.Children.Add(txtCard);

            panel.Children.Add(CreateStyledLabel("Телефон:"));
            var txtPhone = CreateStyledTextBox();
            txtPhone.Text = row["Телефон"]?.ToString() ?? "";
            panel.Children.Add(txtPhone);

            var btnSave = CreateStyledButton("Сохранить изменения", new SolidColorBrush(Color.FromRgb(0, 100, 0)));
            btnSave.Click += (s, args) =>
            {
                // Обновляем данные в базе
                string query = $@"
                    UPDATE Students SET 
                        FullName = N'{txtName.Text}', 
                        StudentCard = '{txtCard.Text}', 
                        Phone = '{txtPhone.Text}' 
                    WHERE Id = {id}";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTable("Students");
                dialog.Close();
                MessageBox.Show("Данные студента обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            };
            panel.Children.Add(btnSave);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        // Окно редактирования комнаты
        private void EditRoom(int id, DataRowView row)
        {
            var dialog = CreateDialog("Редактировать комнату");
            var panel = CreateFormPanel();

            panel.Children.Add(CreateStyledLabel("Номер комнаты:"));
            var txtNumber = CreateStyledTextBox();
            txtNumber.Text = row["Номер комнаты"].ToString();
            panel.Children.Add(txtNumber);

            panel.Children.Add(CreateStyledLabel("Макс. студентов:"));
            var cmbMax = CreateStyledComboBox();
            cmbMax.Items.Add("2");
            cmbMax.Items.Add("3");
            cmbMax.Items.Add("4");
            cmbMax.Text = row["Макс. студентов"].ToString();
            panel.Children.Add(cmbMax);

            var btnSave = CreateStyledButton("Сохранить изменения", new SolidColorBrush(Color.FromRgb(0, 100, 0)));
            btnSave.Click += (s, args) =>
            {
                string query = $@"
                    UPDATE Rooms SET 
                        RoomNumber = '{txtNumber.Text}', 
                        MaxStudents = {cmbMax.Text} 
                    WHERE Id = {id}";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTable("Rooms");
                dialog.Close();
                MessageBox.Show("Данные комнаты обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            };
            panel.Children.Add(btnSave);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        // Окно редактирования платежа
        private void EditPayment(int id, DataRowView row)
        {
            var dialog = CreateDialog("Редактировать платёж");
            var panel = CreateFormPanel();

            panel.Children.Add(CreateStyledLabel("Сумма:"));
            var txtAmount = CreateStyledTextBox();
            txtAmount.Text = row["Сумма"].ToString();
            panel.Children.Add(txtAmount);

            panel.Children.Add(CreateStyledLabel("Статус:"));
            var cmbStatus = CreateStyledComboBox();
            cmbStatus.Items.Add("оплачено");
            cmbStatus.Items.Add("ожидание");
            cmbStatus.Items.Add("просрочка");
            cmbStatus.Text = row["Статус"].ToString();
            panel.Children.Add(cmbStatus);

            var btnSave = CreateStyledButton("Сохранить изменения", new SolidColorBrush(Color.FromRgb(0, 100, 0)));
            btnSave.Click += (s, args) =>
            {
                string query = $@"
                    UPDATE Payments SET 
                        Amount = {txtAmount.Text.Replace(',', '.')}, 
                        Status = N'{cmbStatus.Text}' 
                    WHERE Id = {id}";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTable("Payments");
                dialog.Close();
                MessageBox.Show("Данные платежа обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            };
            panel.Children.Add(btnSave);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        // Окно редактирования заселения
        private void EditCheckIn(int id, DataRowView row)
        {
            var dialog = new Window
            {
                Title = "Редактировать заселение",
                Width = 480,
                Height = 550,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(Color.FromRgb(25, 25, 25)),
                Foreground = Brushes.White
            };

            var panel = new StackPanel { Margin = new Thickness(20) };

            // Выбор студента
            panel.Children.Add(new TextBlock { Text = "Студент:", Foreground = Brushes.White });
            var cmbStudent = CreateDarkComboBox();
            var students = DatabaseHelper.ExecuteQuery("SELECT Id, FullName FROM Students ORDER BY FullName");
            foreach (DataRow student in students.Rows)
                cmbStudent.Items.Add($"{student["Id"]} - {student["FullName"]}");
            string currentStudent = row["Студент"].ToString();
            for (int i = 0; i < cmbStudent.Items.Count; i++)
                if (cmbStudent.Items[i].ToString().Contains(currentStudent))
                    cmbStudent.SelectedIndex = i;
            panel.Children.Add(cmbStudent);

            // Выбор комнаты
            panel.Children.Add(new TextBlock { Text = "Комната:", Foreground = Brushes.White });
            var cmbRoom = CreateDarkComboBox();
            var rooms = DatabaseHelper.ExecuteQuery("SELECT Id, RoomNumber FROM Rooms ORDER BY RoomNumber");
            foreach (DataRow room in rooms.Rows)
                cmbRoom.Items.Add($"{room["Id"]} - {room["RoomNumber"]}");
            string currentRoom = row["Комната"].ToString();
            for (int i = 0; i < cmbRoom.Items.Count; i++)
                if (cmbRoom.Items[i].ToString().Contains(currentRoom))
                    cmbRoom.SelectedIndex = i;
            panel.Children.Add(cmbRoom);

            // Дата заселения
            panel.Children.Add(new TextBlock { Text = "Дата заселения:", Foreground = Brushes.White });
            var dpCheckIn = CreateDarkDatePicker();
            if (row["Дата заселения"] != DBNull.Value)
                dpCheckIn.SelectedDate = Convert.ToDateTime(row["Дата заселения"]);
            panel.Children.Add(dpCheckIn);

            // Дата выселения
            panel.Children.Add(new TextBlock { Text = "Дата выселения (оставьте пустым если живёт):", Foreground = Brushes.White });
            var dpCheckOut = CreateDarkDatePicker();
            if (row["Дата выселения"] != DBNull.Value && row["Дата выселения"].ToString() != "")
                dpCheckOut.SelectedDate = Convert.ToDateTime(row["Дата выселения"]);
            panel.Children.Add(dpCheckOut);

            var btnSave = new Button
            {
                Content = "СОХРАНИТЬ ИЗМЕНЕНИЯ",
                Height = 45,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Background = new SolidColorBrush(Color.FromRgb(0, 100, 0)),
                Foreground = Brushes.White,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            btnSave.Click += (s, args) =>
            {
                int studentId = int.Parse(cmbStudent.SelectedItem.ToString().Split('-')[0].Trim());
                int roomId = int.Parse(cmbRoom.SelectedItem.ToString().Split('-')[0].Trim());
                string checkInDate = dpCheckIn.SelectedDate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
                string checkOutDate = dpCheckOut.SelectedDate?.ToString("yyyy-MM-dd") ?? "NULL";

                // Обновляем данные в базе
                string query = $@"
                    UPDATE CheckIns SET 
                        StudentId = {studentId}, 
                        RoomId = {roomId}, 
                        CheckInDate = '{checkInDate}',
                        CheckOutDate = {(checkOutDate == "NULL" ? "NULL" : $"'{checkOutDate}'")}
                    WHERE Id = {id}";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTable("CheckIns");
                dialog.Close();
                MessageBox.Show("Заселение успешно обновлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            };
            panel.Children.Add(btnSave);
            dialog.Content = panel;
            dialog.ShowDialog();
        }

        //  КНОПКА УДАЛИТЬ 
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            // Студент не может удалять
            if (UserSession.IsStudent)
            {
                MessageBox.Show("У вас нет прав на удаление!");
                return;
            }
            // Бухгалтер не может удалять
            if (UserSession.IsBuhgalter)
            {
                MessageBox.Show("Бухгалтер не может удалять записи!");
                return;
            }

            // Ничего не выбрано?
            if (dgData.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)dgData.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);

            // Спрашиваем подтверждение
            if (MessageBox.Show($"Удалить запись ID {id} из таблицы {currentTable}?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                string query = $"DELETE FROM {currentTable} WHERE Id = {id}";
                DatabaseHelper.ExecuteNonQuery(query);
                LoadTable(currentTable);
                MessageBox.Show("Запись успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // ОТЧЁТЫ 
        // Список должников
        private void BtnDebtors_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT DISTINCT 
                    s.FullName AS 'ФИО', 
                    s.StudentCard AS 'Студенческий билет',
                    p.Amount AS 'Сумма долга',
                    DATEDIFF(DAY, p.PaymentDate, GETDATE()) AS 'Дней просрочки'
                FROM Students s
                JOIN Payments p ON s.Id = p.StudentId
                WHERE p.Status = N'просрочка'";   // Берём только просрочки

            var data = DatabaseHelper.ExecuteQuery(query);
            ShowReportWindow("Список должников", data);
        }

        // Самая проблемная комната
        private void BtnProblemRoom_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT TOP 1 
                    r.RoomNumber AS 'Комната',
                    COUNT(v.Id) AS 'Кол-во нарушений',
                    ISNULL(SUM(v.FineAmount), 0) AS 'Сумма штрафов'
                FROM Rooms r
                LEFT JOIN CheckIns ci ON r.Id = ci.RoomId
                LEFT JOIN Students s ON ci.StudentId = s.Id
                LEFT JOIN Violations v ON s.Id = v.StudentId
                GROUP BY r.RoomNumber
                ORDER BY COUNT(v.Id) DESC";   // Сортируем по количеству нарушений

            var result = DatabaseHelper.ExecuteQuery(query);

            if (result.Rows.Count > 0 && Convert.ToInt32(result.Rows[0]["Кол-во нарушений"]) > 0)
            {
                var row = result.Rows[0];
                MessageBox.Show($"АНАЛИЗ НАРУШЕНИЙ\n\n" +
                    $"Самая проблемная комната: {row["Комната"]}\n" +
                    $"Количество нарушений: {row["Кол-во нарушений"]}\n" +
                    $"Сумма штрафов: {row["Сумма штрафов"]} ₽",
                    "Анализ", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Нет данных о нарушениях в системе", "Анализ", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        //  ДЛЯ СТУДЕНТА 
        // Мои платежи
        private void BtnMyPayments_Click(object sender, RoutedEventArgs e)
        {
            string query = $@"
                SELECT Amount AS 'Сумма', PaymentDate AS 'Дата платежа', Status AS 'Статус'
                FROM Payments WHERE StudentId = {UserSession.StudentId}";
            var data = DatabaseHelper.ExecuteQuery(query);
            ShowReportWindow("Мои платежи", data);
        }

        // Мои нарушения
        private void BtnMyViolations_Click(object sender, RoutedEventArgs e)
        {
            string query = $@"
                SELECT ViolationDate AS 'Дата', Description AS 'Нарушение', FineAmount AS 'Штраф'
                FROM Violations WHERE StudentId = {UserSession.StudentId}";
            var data = DatabaseHelper.ExecuteQuery(query);
            ShowReportWindow("Мои нарушения", data);
        }

        //  ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ 
        // Показываем отчёт в отдельном окне
        private void ShowReportWindow(string title, DataTable data)
        {
            var window = new Window
            {
                Title = title,
                Width = 750,
                Height = 500,
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.FromRgb(30, 30, 30)),
                Foreground = Brushes.White
            };
            var grid = new DataGrid
            {
                ItemsSource = data.DefaultView,
                AutoGenerateColumns = true,
                Margin = new Thickness(10),
                IsReadOnly = true,
                Background = new SolidColorBrush(Color.FromRgb(45, 45, 45)),
                Foreground = Brushes.White,
                RowBackground = new SolidColorBrush(Color.FromRgb(35, 35, 35)),
                AlternatingRowBackground = new SolidColorBrush(Color.FromRgb(45, 45, 45))
            };
            window.Content = grid;
            window.ShowDialog();
        }

        // Создаём диалоговое окно
        private Window CreateDialog(string title)
        {
            return new Window
            {
                Title = title,
                Width = 450,
                Height = 440,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(Color.FromRgb(30, 30, 30)),
                Foreground = Brushes.White
            };
        }

        // Создаём панель с отступами
        private StackPanel CreateFormPanel()
        {
            return new StackPanel { Margin = new Thickness(20) };
        }

        // Выход из системы
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            UserSession.Clear();           // Очищаем данные о пользователе
            new LoginWindow().Show();      // Открываем окно входа
            this.Close();                  // Закрываем главное окно
        }
    }
}