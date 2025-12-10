using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace CinemaBookingApp.Forms
{
    /// <summary>
    /// Всплывающее окно с постером-тизером фильма.
    /// Показывает постер (если есть) или генерирует плейсхолдер, а также краткую информацию.
    /// </summary>
    public class MovieTeaserForm : Form
    {
        private readonly string _title;
        private readonly string _genre;
        private readonly int _duration;
        private readonly string _description;

        private PictureBox picturePoster = null!;
        private Label lblTitle = null!;
        private Label lblInfo = null!;
        private Label lblDescription = null!;
        private Label lblPosterStatus = null!;
        private Button btnContinue = null!;
        private Button btnClose = null!;

        private string? lastPosterPath;
        private string? expectedFileNames;

        public MovieTeaserForm(string title, string genre, int duration, string description)
        {
            _title = title;
            _genre = genre;
            _duration = duration;
            _description = description;

            InitializeComponent();
            LoadPoster();
        }

        private void InitializeComponent()
        {
            this.Text = "Постер фильма";
            this.Size = new Size(520, 720);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            picturePoster = new PictureBox
            {
                Size = new Size(360, 540),
                Location = new Point(80, 20),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            lblTitle = new Label
            {
                Text = _title,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                AutoSize = false,
                Location = new Point(20, 575),
                Size = new Size(480, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblInfo = new Label
            {
                Text = $"{_genre} • {_duration} мин",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(80, 80, 100),
                AutoSize = false,
                Location = new Point(20, 610),
                Size = new Size(480, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblDescription = new Label
            {
                Text = string.IsNullOrWhiteSpace(_description) ? "Описание недоступно" : _description,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(50, 50, 70),
                AutoSize = false,
                Location = new Point(20, 635),
                Size = new Size(480, 40),
                TextAlign = ContentAlignment.TopCenter
            };

            lblPosterStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(90, 90, 110),
                AutoSize = false,
                Location = new Point(20, 660),
                Size = new Size(480, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnContinue = new Button
            {
                Text = "Перейти к бронированию",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(220, 35),
                Location = new Point(70, 680),
                DialogResult = DialogResult.OK
            };

            btnClose = new Button
            {
                Text = "Закрыть",
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(120, 35),
                Location = new Point(300, 680),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[]
            {
                picturePoster, lblTitle, lblInfo, lblDescription, btnContinue, btnClose
            });
            this.Controls.Add(lblPosterStatus);

            this.AcceptButton = btnContinue;
            this.CancelButton = btnClose;
        }

        private Image CreatePlaceholderPoster(string title, string genre)
        {
            var bmp = new Bitmap(360, 540);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Фон с градиентом
                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, bmp.Width, bmp.Height),
                    Color.FromArgb(33, 150, 243),
                    Color.FromArgb(156, 39, 176),
                    45f))
                {
                    g.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height);
                }

                // Полупрозрачный слой для текста
                using (var overlay = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                {
                    g.FillRectangle(overlay, 0, 0, bmp.Width, bmp.Height);
                }

                // Рамка
                using (var pen = new Pen(Color.White, 3))
                {
                    g.DrawRectangle(pen, 4, 4, bmp.Width - 8, bmp.Height - 8);
                }

                // Заголовок
                using (var titleFont = new Font("Segoe UI", 22, FontStyle.Bold))
                using (var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Near
                })
                {
                    var rect = new RectangleF(20, 50, bmp.Width - 40, 120);
                    g.DrawString(title, titleFont, Brushes.White, rect, format);
                }

                // Жанр
                using (var genreFont = new Font("Segoe UI", 12, FontStyle.Bold))
                using (var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    var rect = new RectangleF(20, 200, bmp.Width - 40, 40);
                    g.DrawString(string.IsNullOrWhiteSpace(genre) ? "Жанр не указан" : genre,
                        genreFont, Brushes.White, rect, format);
                }

                // Текст "Скоро в кино"
                using (var teaserFont = new Font("Segoe UI", 14, FontStyle.Italic))
                using (var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    var rect = new RectangleF(20, bmp.Height - 140, bmp.Width - 40, 40);
                    g.DrawString("Скоро в кино", teaserFont, Brushes.White, rect, format);
                }
            }

            return bmp;
        }

        private Image? TryLoadPosterFromDisk(string title)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var searchDirs = new[]
            {
                Path.Combine(baseDir, "Posters"),                                      // рядом с exe
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "Posters"))   // корень проекта (от bin/Debug)
            };

            string Safe(string text)
            {
                foreach (var c in Path.GetInvalidFileNameChars())
                {
                    text = text.Replace(c, '_');
                }
                return text;
            }

            var safeTitle = Safe(title.Trim());
            var candidates = new[]
            {
                $"{safeTitle}.jpg",
                $"{safeTitle}.jpeg",
                $"{safeTitle}.png",
                $"{safeTitle}.webp"
            };

            expectedFileNames = string.Join(" | ", candidates);

            foreach (var dir in searchDirs)
            {
                if (!Directory.Exists(dir)) continue;

                foreach (var file in candidates)
                {
                    var fullPath = Path.Combine(dir, file);
                    if (File.Exists(fullPath))
                    {
                        lastPosterPath = fullPath;
                        return Image.FromFile(fullPath);
                    }
                }
            }

            lastPosterPath = null;
            return null;
        }

        private void LoadPoster()
        {
            Image? poster = null;
            try
            {
                poster = TryLoadPosterFromDisk(_title);
            }
            catch
            {
                // игнорируем, ниже сгенерируем плейсхолдер
            }

            if (poster == null)
            {
                poster = CreatePlaceholderPoster(_title, _genre);
                lblPosterStatus.Text = $"Постер не найден. Ожидается: {expectedFileNames}";
            }
            else
            {
                lblPosterStatus.Text = $"Постер: {lastPosterPath}";
            }

            picturePoster.Image = poster;
        }
    }
}

