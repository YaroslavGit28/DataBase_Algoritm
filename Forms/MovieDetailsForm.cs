using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CinemaBookingApp.Data;
using CinemaBookingApp.Helpers;

namespace CinemaBookingApp.Forms
{
    /// <summary>
    /// Всплывающее окно с деталями фильма и возможностью бронирования конкретного места
    /// </summary>
    public partial class MovieDetailsForm : Form
    {
        private DataBaseManager dbManager;
        private string connectionString = "Server=192.168.9.203\\SQLEXPRESS;Database=Проект Ярослав;User Id=student1;Password=123456;TrustServerCertificate=true;";
        
        private int movieId;
        private int screeningId;
        private string? currentUserName;
        private bool isCurrentUserAdmin;
        private decimal basePrice = 300m;
        
        // Элементы интерфейса
        private Label lblTitle = null!;
        private Label lblGenre = null!;
        private Label lblDuration = null!;
        private Label lblDescription = null!;
        private Label lblScreeningTime = null!;
        private Label lblHall = null!;
        private Label lblPrice = null!;
        private Label lblDiscount = null!;
        
        private Panel pnlSeats = null!;
        private Label lblSelectedSeat = null!;
        private Button btnBookSeat = null!;
        private Button btnClose = null!;
        
        private string? selectedSeat;
        private decimal ticketPrice;
        
        public MovieDetailsForm(int movieId, int screeningId, string? currentUserName = null, bool isCurrentUserAdmin = false)
        {
            this.movieId = movieId;
            this.screeningId = screeningId;
            this.currentUserName = currentUserName;
            this.isCurrentUserAdmin = isCurrentUserAdmin;
            
            dbManager = new DataBaseManager(connectionString);
            InitializeComponent();
            LoadMovieDetails();
            LoadScreeningDetails();
            LoadSeats();
        }
        
        private void InitializeComponent()
        {
            this.Text = "🎬 Детали фильма и бронирование";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(250, 250, 255);
            this.Font = new Font("Segoe UI", 9);
            
            // Заголовок фильма
            lblTitle = new Label();
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(33, 150, 243);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(850, 35);
            lblTitle.AutoSize = false;
            lblTitle.BackColor = Color.Transparent;
            
            // Жанр
            lblGenre = new Label();
            lblGenre.Font = new Font("Segoe UI", 10);
            lblGenre.ForeColor = Color.FromArgb(100, 100, 120);
            lblGenre.Location = new Point(20, 60);
            lblGenre.Size = new Size(750, 20);
            
            // Длительность
            lblDuration = new Label();
            lblDuration.Font = new Font("Segoe UI", 10);
            lblDuration.ForeColor = Color.FromArgb(100, 100, 120);
            lblDuration.Location = new Point(20, 85);
            lblDuration.Size = new Size(750, 20);
            
            // Описание
            lblDescription = new Label();
            lblDescription.Font = new Font("Segoe UI", 9);
            lblDescription.ForeColor = Color.FromArgb(60, 60, 80);
            lblDescription.Location = new Point(20, 110);
            lblDescription.Size = new Size(750, 60);
            lblDescription.AutoSize = false;
            
            // Информация о сеансе
            lblScreeningTime = new Label();
            lblScreeningTime.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblScreeningTime.ForeColor = Color.FromArgb(30, 30, 60);
            lblScreeningTime.Location = new Point(20, 180);
            lblScreeningTime.Size = new Size(750, 25);
            
            lblHall = new Label();
            lblHall.Font = new Font("Segoe UI", 10);
            lblHall.ForeColor = Color.FromArgb(100, 100, 120);
            lblHall.Location = new Point(20, 205);
            lblHall.Size = new Size(750, 20);
            
            // Цена и скидка
            lblPrice = new Label();
            lblPrice.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(30, 30, 60);
            lblPrice.Location = new Point(20, 235);
            lblPrice.Size = new Size(750, 25);
            
            lblDiscount = new Label();
            lblDiscount.Font = new Font("Segoe UI", 10);
            lblDiscount.ForeColor = Color.Green;
            lblDiscount.Location = new Point(20, 260);
            lblDiscount.Size = new Size(750, 20);
            lblDiscount.Visible = false;
            
            // Панель для мест
            var lblSeatsTitle = new Label();
            lblSeatsTitle.Text = "🎫 Выберите место:";
            lblSeatsTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSeatsTitle.ForeColor = Color.FromArgb(33, 150, 243);
            lblSeatsTitle.Location = new Point(20, 290);
            lblSeatsTitle.Size = new Size(300, 30);
            lblSeatsTitle.BackColor = Color.Transparent;
            
            pnlSeats = new Panel();
            pnlSeats.Location = new Point(20, 325);
            pnlSeats.Size = new Size(850, 200);
            pnlSeats.AutoScroll = true;
            pnlSeats.BackColor = Color.White;
            pnlSeats.BorderStyle = BorderStyle.FixedSingle;
            pnlSeats.Paint += (s, e) =>
            {
                var rect = new Rectangle(0, 0, pnlSeats.Width, pnlSeats.Height);
                using (var pen = new Pen(Color.FromArgb(224, 224, 224), 2))
                {
                    e.Graphics.DrawRoundedRectangle(pen, rect, 8);
                }
            };
            
            // Выбранное место
            lblSelectedSeat = new Label();
            lblSelectedSeat.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSelectedSeat.ForeColor = Color.FromArgb(30, 30, 60);
            lblSelectedSeat.Location = new Point(20, 510);
            lblSelectedSeat.Size = new Size(400, 25);
            lblSelectedSeat.Text = "Место не выбрано";
            
            // Кнопки
            btnBookSeat = new Button();
            btnBookSeat.Text = "Забронировать место";
            btnBookSeat.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBookSeat.BackColor = Color.FromArgb(76, 175, 80);
            btnBookSeat.ForeColor = Color.White;
            btnBookSeat.FlatStyle = FlatStyle.Flat;
            btnBookSeat.FlatAppearance.BorderSize = 0;
            btnBookSeat.Size = new Size(180, 40);
            btnBookSeat.Location = new Point(450, 505);
            btnBookSeat.Enabled = false;
            btnBookSeat.Click += BtnBookSeat_Click;
            btnBookSeat.Cursor = Cursors.Hand;
            
            btnClose = new Button();
            btnClose.Text = "Закрыть";
            btnClose.Font = new Font("Segoe UI", 10);
            btnClose.BackColor = Color.FromArgb(158, 158, 158);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Size = new Size(120, 40);
            btnClose.Location = new Point(640, 505);
            btnClose.Click += BtnClose_Click;
            btnClose.Cursor = Cursors.Hand;
            
            this.Controls.AddRange(new Control[] {
                lblTitle, lblGenre, lblDuration, lblDescription,
                lblScreeningTime, lblHall, lblPrice, lblDiscount,
                lblSeatsTitle, pnlSeats, lblSelectedSeat,
                btnBookSeat, btnClose
            });
        }
        
        private void LoadMovieDetails()
        {
            try
            {
                var movies = dbManager.GetMovies();
                var movie = movies.AsEnumerable()
                    .FirstOrDefault(r => Convert.ToInt32(r["movie_id"]) == movieId);
                
                if (movie != null)
                {
                    lblTitle.Text = movie["title"].ToString();
                    lblGenre.Text = $"Жанр: {movie["genre"]}";
                    lblDuration.Text = $"Длительность: {movie["duration_minutes"]} минут";
                    lblDescription.Text = movie["description"]?.ToString() ?? "Описание отсутствует";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных фильма: {ex.Message}");
            }
        }
        
        private void LoadScreeningDetails()
        {
            try
            {
                var screening = dbManager.GetScreeningById(screeningId);
                if (screening != null)
                {
                    var startTime = Convert.ToDateTime(screening["start_time"]);
                    var endTime = Convert.ToDateTime(screening["end_time"]);
                    var hallName = screening["hall_name"].ToString();
                    var hallTypeId = Convert.ToInt32(screening["type_id"]);
                    
                    var hallType = screening["type_name"]?.ToString() ?? "";
                    lblScreeningTime.Text = $"🕐 Сеанс: {startTime:dd.MM.yyyy HH:mm} - {endTime:HH:mm}";
                    lblHall.Text = $"🎭 Зал: {hallName} ({hallType})";
                    
                    // Рассчитываем цену с учетом скидки
                    var daysUntil = (startTime.Date - DateTime.Now.Date).Days;
                    ticketPrice = dbManager.CalculateTicketPriceWithDiscount(basePrice, hallTypeId, startTime, 10m);
                    
                    lblPrice.Text = $"Стоимость билета: {ticketPrice:F2} руб";
                    
                    if (daysUntil <= 1 && daysUntil >= 0)
                    {
                        lblDiscount.Text = $"✓ Скидка 10% за день до сеанса применена!";
                        lblDiscount.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных сеанса: {ex.Message}");
            }
        }
        
        private void LoadSeats()
        {
            try
            {
                var screening = dbManager.GetScreeningById(screeningId);
                if (screening == null) return;
                
                var hallCapacity = Convert.ToInt32(screening["capacity"]);
                var occupiedSeats = dbManager.GetOccupiedSeats(screeningId);
                
                pnlSeats.Controls.Clear();
                
                int x = 10;
                int y = 10;
                int buttonSize = 40;
                int spacing = 5;
                
                // Генерируем места
                for (char row = 'A'; row <= 'Z'; row++)
                {
                    for (int seatNum = 1; seatNum <= 20; seatNum++)
                    {
                        var seat = $"{row}{seatNum}";
                        bool isOccupied = occupiedSeats.Contains(seat);
                        
                        var btnSeat = new Button();
                        btnSeat.Text = seat;
                        btnSeat.Size = new Size(buttonSize, buttonSize);
                        btnSeat.Location = new Point(x, y);
                        btnSeat.Font = new Font("Segoe UI", 8);
                        btnSeat.FlatStyle = FlatStyle.Flat;
                        btnSeat.FlatAppearance.BorderSize = 1;
                        btnSeat.Cursor = Cursors.Hand;
                        
                        if (isOccupied)
                        {
                            btnSeat.BackColor = Color.FromArgb(200, 200, 200);
                            btnSeat.ForeColor = Color.White;
                            btnSeat.Enabled = false;
                            btnSeat.Text = "✗";
                            btnSeat.FlatAppearance.BorderColor = Color.FromArgb(150, 150, 150);
                        }
                        else
                        {
                            btnSeat.BackColor = Color.FromArgb(76, 175, 80);
                            btnSeat.ForeColor = Color.White;
                            btnSeat.FlatAppearance.BorderColor = Color.FromArgb(56, 142, 60);
                            btnSeat.FlatAppearance.BorderSize = 2;
                            btnSeat.Cursor = Cursors.Hand;
                            btnSeat.MouseEnter += (s, e) => 
                            {
                                if (btnSeat.BackColor == Color.FromArgb(76, 175, 80))
                                    btnSeat.BackColor = Color.FromArgb(69, 160, 73);
                            };
                            btnSeat.MouseLeave += (s, e) => 
                            {
                                if (btnSeat.BackColor == Color.FromArgb(69, 160, 73))
                                    btnSeat.BackColor = Color.FromArgb(76, 175, 80);
                            };
                            btnSeat.Click += (s, e) => SeatButton_Click(seat, btnSeat);
                        }
                        
                        pnlSeats.Controls.Add(btnSeat);
                        
                        x += buttonSize + spacing;
                        if (x + buttonSize > pnlSeats.Width - 20)
                        {
                            x = 10;
                            y += buttonSize + spacing;
                        }
                        
                        if (pnlSeats.Controls.Count >= hallCapacity)
                            break;
                    }
                    if (pnlSeats.Controls.Count >= hallCapacity)
                        break;
                }
                
                // Легенда
                var lblLegend = new Label();
                lblLegend.Text = "Зеленые - свободно | Серые - занято";
                lblLegend.Font = new Font("Segoe UI", 8);
                lblLegend.ForeColor = Color.FromArgb(100, 100, 120);
                lblLegend.Location = new Point(10, y + buttonSize + 10);
                lblLegend.AutoSize = true;
                pnlSeats.Controls.Add(lblLegend);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки мест: {ex.Message}");
            }
        }
        
        private void SeatButton_Click(string seat, Button btnSeat)
        {
            // Сбрасываем выделение всех кнопок
            foreach (Control ctrl in pnlSeats.Controls)
            {
                if (ctrl is Button btn && btn.Enabled && btn.Text != "✗")
                {
                    btn.BackColor = Color.FromArgb(76, 175, 80);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(56, 142, 60);
                }
            }
            
            // Выделяем выбранное место
            btnSeat.BackColor = Color.FromArgb(33, 150, 243);
            btnSeat.FlatAppearance.BorderColor = Color.FromArgb(25, 118, 210);
            btnSeat.FlatAppearance.BorderSize = 3;
            
            selectedSeat = seat;
            lblSelectedSeat.Text = $"Выбрано место: {seat}";
            lblSelectedSeat.ForeColor = Color.FromArgb(33, 150, 243);
            btnBookSeat.Enabled = true;
        }
        
        private void BtnBookSeat_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedSeat))
            {
                MessageBox.Show("Выберите место для бронирования");
                return;
            }
            
            if (string.IsNullOrEmpty(currentUserName))
            {
                MessageBox.Show("Не удалось определить пользователя");
                return;
            }
            
            try
            {
                var userId = dbManager.GetUserIdByName(currentUserName);
                if (!userId.HasValue)
                {
                    MessageBox.Show("Пользователь не найден в базе данных");
                    return;
                }
                
                // Создаем бронирование
                var bookingId = dbManager.CreateBooking(userId.Value, ticketPrice, "confirmed");
                
                // Создаем билет
                var screening = dbManager.GetScreeningById(screeningId);
                if (screening != null)
                {
                    var hallTypeId = Convert.ToInt32(screening["type_id"]);
                    dbManager.AddTicket(selectedSeat, basePrice, ticketPrice, bookingId, screeningId);
                    
                    MessageBox.Show(
                        $"Место {selectedSeat} успешно забронировано!\n\n" +
                        $"ID бронирования: {bookingId}\n" +
                        $"Стоимость: {ticketPrice:F2} руб",
                        "Бронирование создано",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания бронирования: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

