using System;                    // Базовые типы и классы .NET Framework
using System.Drawing;            // Классы для работы с графикой и цветами
using System.Linq;               // LINQ для работы с коллекциями
using System.Windows.Forms;      // Классы для создания Windows Forms приложений
using CinemaBookingApp.Data;    // Наши классы для работы с базой данных
using CinemaBookingApp.Helpers; // Вспомогательные классы

namespace CinemaBookingApp.Forms
{
    /// <summary>
    /// Форма авторизации пользователя в системе бронирования кинотеатра
    /// Обрабатывает вход администраторов и обычных пользователей
    /// </summary>
    public partial class LoginForm : Form
    {
        // =============================================
        // ЭЛЕМЕНТЫ ПОЛЬЗОВАТЕЛЬСКОГО ИНТЕРФЕЙСА
        // =============================================
        
        /// <summary>
        /// Поле ввода логина (email или имя пользователя)
        /// </summary>
        private TextBox txtLogin = null!;
        
        /// <summary>
        /// Поле ввода пароля (только для администраторов)
        /// </summary>
        private TextBox txtPassword = null!;
        
        /// <summary>
        /// Кнопка "Войти" для выполнения авторизации
        /// </summary>
        private Button btnLogin = null!;
        
        /// <summary>
        /// Кнопка "Отмена" для закрытия формы без входа
        /// </summary>
        private Button btnCancel = null!;
        
        /// <summary>
        /// Метка для отображения статуса авторизации и подсказок
        /// </summary>
        private Label lblStatus = null!;
        
        // =============================================
        // ПОЛЯ ДЛЯ РАБОТЫ С БАЗОЙ ДАННЫХ
        // =============================================
        
        /// <summary>
        /// Репозиторий для работы с данными через Dapper ORM
        /// Используется для проверки пользователей в базе данных
        /// </summary>
        private DapperRepository? dapperRepo;
        
        /// <summary>
        /// Строка подключения к базе данных SQL Server
        /// Содержит адрес сервера, имя базы данных, учетные данные и параметры безопасности
        /// </summary>
        private string connectionString = "Server=192.168.9.203\\SQLEXPRESS;Database=Проект Ярослав;User Id=student1;Password=123456;TrustServerCertificate=true;";
        
        // =============================================
        // СВОЙСТВА ДЛЯ ПЕРЕДАЧИ РЕЗУЛЬТАТОВ АВТОРИЗАЦИИ
        // =============================================
        
        /// <summary>
        /// Флаг успешной авторизации пользователя
        /// true - пользователь успешно вошел в систему, false - авторизация не выполнена
        /// </summary>
        [System.ComponentModel.Browsable(false)]  // Скрываем от дизайнера форм
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]  // Не сериализуем
        public bool IsAuthenticated { get; private set; } = false;
        
        /// <summary>
        /// Роль авторизованного пользователя (Admin или User)
        /// Определяет доступные функции в главном приложении
        /// </summary>
        [System.ComponentModel.Browsable(false)]  // Скрываем от дизайнера форм
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]  // Не сериализуем
        public string? UserRole { get; private set; }
        
        /// <summary>
        /// Имя авторизованного пользователя
        /// Используется для отображения в главном приложении
        /// </summary>
        [System.ComponentModel.Browsable(false)]  // Скрываем от дизайнера форм
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]  // Не сериализуем
        public string? UserName { get; private set; }

        /// <summary>
        /// Конструктор формы авторизации
        /// Инициализирует интерфейс и подключается к базе данных
        /// </summary>
        public LoginForm()
        {
            InitializeComponent();                                    // Создаем элементы интерфейса
            dapperRepo = new DapperRepository(connectionString);     // Инициализируем репозиторий для работы с БД
        }

        private void InitializeComponent()
        {
            this.Text = "🎬 Вход в систему";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(30, 30, 46);
            this.Paint += LoginForm_Paint;

            // Панель контента
            var contentPanel = new Panel();
            contentPanel.Location = new Point(25, 25);
            contentPanel.Size = new Size(400, 350);
            contentPanel.BackColor = Color.White;

            // Заголовок с градиентом
            var lblTitle = new Label();
            lblTitle.Text = "🎬 Cinema Booking";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.Location = new Point(50, 30);
            lblTitle.Size = new Size(300, 50);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(33, 150, 243);
            lblTitle.BackColor = Color.Transparent;

            var lblSubtitle = new Label();
            lblSubtitle.Text = "Система бронирования билетов";
            lblSubtitle.Font = new Font("Segoe UI", 10);
            lblSubtitle.Location = new Point(50, 80);
            lblSubtitle.Size = new Size(300, 25);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.ForeColor = Color.FromArgb(100, 100, 120);
            lblSubtitle.BackColor = Color.Transparent;

            // Логин
            var lblLogin = new Label();
            lblLogin.Text = "👤 Логин:";
            lblLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblLogin.Location = new Point(50, 130);
            lblLogin.Size = new Size(100, 25);
            lblLogin.ForeColor = Color.FromArgb(60, 60, 80);
            lblLogin.BackColor = Color.Transparent;

            txtLogin = new TextBox();
            txtLogin.Location = new Point(50, 155);
            txtLogin.Size = new Size(300, 35);
            txtLogin.Font = new Font("Segoe UI", 11);
            txtLogin.BorderStyle = BorderStyle.FixedSingle;
            txtLogin.BackColor = Color.FromArgb(245, 247, 250);
            txtLogin.ForeColor = Color.FromArgb(33, 33, 33);
            txtLogin.Text = "admin";
            txtLogin.Padding = new Padding(10, 8, 10, 8);

            // Пароль
            var lblPassword = new Label();
            lblPassword.Text = "🔒 Пароль:";
            lblPassword.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPassword.Location = new Point(50, 200);
            lblPassword.Size = new Size(100, 25);
            lblPassword.ForeColor = Color.FromArgb(60, 60, 80);
            lblPassword.BackColor = Color.Transparent;

            txtPassword = new TextBox();
            txtPassword.Location = new Point(50, 225);
            txtPassword.Size = new Size(300, 35);
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.BackColor = Color.FromArgb(245, 247, 250);
            txtPassword.ForeColor = Color.FromArgb(33, 33, 33);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Text = "123";
            txtPassword.Padding = new Padding(10, 8, 10, 8);

            // Статус
            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.Location = new Point(50, 270);
            lblStatus.Size = new Size(300, 25);
            lblStatus.Font = new Font("Segoe UI", 9);
            lblStatus.ForeColor = Color.Red;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.BackColor = Color.Transparent;

            // Кнопки
            btnLogin = new Button();
            btnLogin.Text = "✨ Войти";
            btnLogin.Location = new Point(50, 300);
            btnLogin.Size = new Size(140, 40);
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(33, 150, 243);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (s, e) => { btnLogin.BackColor = Color.FromArgb(25, 118, 210); };
            btnLogin.MouseLeave += (s, e) => { btnLogin.BackColor = Color.FromArgb(33, 150, 243); };

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(210, 300);
            btnCancel.Size = new Size(140, 40);
            btnCancel.Font = new Font("Segoe UI", 11);
            btnCancel.BackColor = Color.FromArgb(158, 158, 158);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += BtnCancel_Click;
            btnCancel.MouseEnter += (s, e) => { btnCancel.BackColor = Color.FromArgb(140, 140, 140); };
            btnCancel.MouseLeave += (s, e) => { btnCancel.BackColor = Color.FromArgb(158, 158, 158); };

            // Подсказка
            var lblHint = new Label();
            lblHint.Text = "💡 Админ: admin / 123\n👤 Пользователь: email или имя (без пароля)";
            lblHint.Location = new Point(50, 350);
            lblHint.Size = new Size(300, 40);
            lblHint.Font = new Font("Segoe UI", 8);
            lblHint.ForeColor = Color.FromArgb(150, 150, 150);
            lblHint.TextAlign = ContentAlignment.MiddleCenter;
            lblHint.BackColor = Color.Transparent;

            contentPanel.Controls.AddRange(new Control[] {
                lblTitle, lblSubtitle, lblLogin, txtLogin,
                lblPassword, txtPassword, lblStatus,
                btnLogin, btnCancel, lblHint
            });

            this.Controls.Add(contentPanel);

            // Обработчики событий
            txtPassword.KeyPress += TxtPassword_KeyPress;
            txtLogin.KeyPress += TxtLogin_KeyPress;
        }

        private void LoginForm_Paint(object? sender, PaintEventArgs e)
        {
            // Рисуем градиентный фон
            var rect = this.ClientRectangle;
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                rect, 
                Color.FromArgb(33, 150, 243), 
                Color.FromArgb(156, 39, 176), 
                45f))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void TxtPassword_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }

        private void TxtLogin_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Войти"
        /// Выполняет авторизацию пользователя (администратора или обычного пользователя)
        /// </summary>
        /// <param name="sender">Объект, вызвавший событие (кнопка)</param>
        /// <param name="e">Аргументы события</param>
        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            // Логин обязателен, пароль нужен только для администратора
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                lblStatus.Text = "Введите логин (email или имя)";
                return;
            }

            // Блокируем кнопку и показываем статус проверки
            btnLogin.Enabled = false;                        // Отключаем кнопку для предотвращения повторных нажатий
            lblStatus.Text = "Проверка учетных данных...";   // Показываем статус проверки

            try  // Обрабатываем возможные ошибки при авторизации
            {
                // =============================================
                // ПРОВЕРКА АДМИНИСТРАТОРА
                // =============================================
                
                // Проверяем учетные данные администратора (пароль обязателен)
                if (txtLogin.Text.ToLower() == "admin")
                {
                    if (string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        lblStatus.Text = "Введите пароль администратора";
                        lblStatus.ForeColor = Color.Red;
                        btnLogin.Enabled = true;
                        return;
                    }

                    if (txtPassword.Text == "123")
                    {
                        IsAuthenticated = true;
                        UserRole = "Admin";
                        UserName = "Администратор";
                        lblStatus.Text = "Успешный вход как администратор";
                        lblStatus.ForeColor = Color.Green;

                        await Task.Delay(1000);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        return;
                    }
                }

                // =============================================
                // ПРОВЕРКА ОБЫЧНОГО ПОЛЬЗОВАТЕЛЯ
                // =============================================
                
                // Ищем пользователя по email в базе данных
                var user = await dapperRepo!.GetUserByEmailAsync(txtLogin.Text.Trim());
                if (user == null)  // Если не найден по email
                {
                    // Ищем пользователя по имени (частичное совпадение)
                    var users = await dapperRepo.GetUsersAsync();  // Получаем всех пользователей
                    user = users.FirstOrDefault(u => u.Name.ToLower().Contains(txtLogin.Text.Trim().ToLower()));  // Ищем по имени
                }
                
                if (user != null)  // Если пользователь найден
                {
                    // Для обычных пользователей пароль не проверяем (только имя)
                    IsAuthenticated = true;                           // Помечаем как авторизованного
                    UserRole = user.Role?.RoleName ?? "User";        // Устанавливаем роль пользователя
                    UserName = user.Name;                             // Устанавливаем имя пользователя
                    lblStatus.Text = $"Добро пожаловать, {user.Name}!";  // Показываем приветствие
                    lblStatus.ForeColor = Color.Green;                // Устанавливаем зеленый цвет текста
                    
                    await Task.Delay(1000);                           // Небольшая задержка для показа сообщения
                    this.DialogResult = DialogResult.OK;              // Устанавливаем результат диалога как успешный
                    this.Close();                                     // Закрываем форму авторизации
                    return;
                }
                
                // Если пользователь не найден, создаем временного пользователя
                if (!string.IsNullOrWhiteSpace(txtLogin.Text.Trim()))
                {
                    IsAuthenticated = true;
                    UserRole = "User";
                    UserName = txtLogin.Text.Trim();
                    lblStatus.Text = $"Добро пожаловать, {UserName}!";
                    lblStatus.ForeColor = Color.Green;
                    
                    await Task.Delay(1000);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                // Неверные учетные данные
                lblStatus.Text = "Неверный логин или пароль";
                lblStatus.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Ошибка авторизации: {ex.Message}";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
