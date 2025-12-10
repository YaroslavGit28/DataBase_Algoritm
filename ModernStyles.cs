using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace CinemaBookingApp.Styles
{
    public static class ModernStyles
    {
        // Цветовая палитра кинотеатра
        public static Color PrimaryColor = Color.FromArgb(41, 128, 185);    // Синий
        public static Color SecondaryColor = Color.FromArgb(52, 152, 219);  // Светло-синий
        public static Color AccentColor = Color.FromArgb(231, 76, 60);      // Красный
        public static Color SuccessColor = Color.FromArgb(46, 204, 113);    // Зеленый
        public static Color WarningColor = Color.FromArgb(241, 196, 15);    // Желтый
        public static Color DarkColor = Color.FromArgb(44, 62, 80);         // Темно-синий
        public static Color LightColor = Color.FromArgb(236, 240, 241);     // Светло-серый
        public static Color GoldColor = Color.FromArgb(241, 196, 15);       // Золотой для премиум
        public static Color PurpleColor = Color.FromArgb(155, 89, 182);     // Фиолетовый для акций

        // Градиенты
        public static Color[] CinemaGradient = new Color[] 
        {
            Color.FromArgb(44, 62, 80),
            Color.FromArgb(52, 73, 94),
            Color.FromArgb(41, 128, 185)
        };

        public static Color[] PremiumGradient = new Color[]
        {
            Color.FromArgb(241, 196, 15),
            Color.FromArgb(243, 156, 18),
            Color.FromArgb(230, 126, 34)
        };

        // Шрифты
        public static Font TitleFont = new Font("Segoe UI", 16, FontStyle.Bold);
        public static Font HeaderFont = new Font("Segoe UI", 12, FontStyle.Bold);
        public static Font NormalFont = new Font("Segoe UI", 10);
        public static Font SmallFont = new Font("Segoe UI", 9);
        public static Font MonospaceFont = new Font("Consolas", 10);

        /// <summary>
        /// Применяет современный стиль к кнопке
        /// </summary>
        public static void ApplyModernButton(Button button, bool isPrimary = true, bool isAccent = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            
            if (isAccent)
            {
                button.BackColor = AccentColor;
                button.ForeColor = Color.White;
            }
            else
            {
                button.BackColor = isPrimary ? PrimaryColor : LightColor;
                button.ForeColor = isPrimary ? Color.White : DarkColor;
            }
            
            button.Font = HeaderFont;
            button.Padding = new Padding(15, 8, 15, 8);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.MouseOverBackColor = isAccent ? Color.FromArgb(192, 57, 43) : 
                (isPrimary ? SecondaryColor : Color.White);
            button.FlatAppearance.MouseDownBackColor = isAccent ? Color.FromArgb(169, 50, 38) : 
                (isPrimary ? Color.FromArgb(32, 102, 148) : Color.LightGray);
            
            // Устанавливаем минимальный размер для красивого отображения
            button.MinimumSize = new Size(120, 40);
            
            // Скругленные углы
            button.Paint += (sender, e) =>
            {
                var btn = (Button)sender;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                
                using (var path = GetRoundedRectPath(btn.ClientRectangle, 10))
                {
                    // Фон кнопки
                    using (var brush = new SolidBrush(btn.BackColor))
                        e.Graphics.FillPath(brush, path);
                    
                    // Тень
                    using (var shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
                    {
                        var shadowRect = btn.ClientRectangle;
                        shadowRect.Offset(2, 2);
                        using (var shadowPath = GetRoundedRectPath(shadowRect, 10))
                            e.Graphics.FillPath(shadowBrush, shadowPath);
                    }
                    
                    // Текст
                    TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, btn.ForeColor, 
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };
        }

        /// <summary>
        /// Применяет современный стиль к DataGridView
        /// </summary>
        public static void ApplyModernDataGrid(DataGridView dataGrid)
        {
            dataGrid.BorderStyle = BorderStyle.None;
            dataGrid.BackgroundColor = LightColor;
            dataGrid.GridColor = Color.FromArgb(220, 220, 220);
            
            // Заголовки колонок
            dataGrid.ColumnHeadersDefaultCellStyle.BackColor = DarkColor;
            dataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGrid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            dataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGrid.ColumnHeadersHeight = 45;
            
            // Строки
            dataGrid.RowHeadersVisible = false;
            dataGrid.DefaultCellStyle.Font = NormalFont;
            dataGrid.DefaultCellStyle.BackColor = Color.White;
            dataGrid.DefaultCellStyle.ForeColor = DarkColor;
            dataGrid.DefaultCellStyle.SelectionBackColor = SecondaryColor;
            dataGrid.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGrid.DefaultCellStyle.Padding = new Padding(5);
            
            // Чередование строк
            dataGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            dataGrid.AlternatingRowsDefaultCellStyle.ForeColor = DarkColor;
            
            dataGrid.RowTemplate.Height = 40;
            
            // Выделение
            dataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            
            // Авто-размер колонок
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            
            // Сетка
            dataGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGrid.EnableHeadersVisualStyles = false;
            
            // Скругленные углы для всей таблицы
            dataGrid.Paint += (sender, e) =>
            {
                var dgv = (DataGridView)sender;
                using (var path = GetRoundedRectPath(dgv.ClientRectangle, 8))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var brush = new SolidBrush(LightColor))
                        e.Graphics.FillPath(brush, path);
                }
            };
        }

        /// <summary>
        /// Применяет современный стиль к форме
        /// </summary>
        public static void ApplyModernForm(Form form)
        {
            form.BackColor = LightColor;
            form.Font = NormalFont;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            
            // Градиентный фон
            form.Paint += (sender, e) =>
            {
                var rect = form.ClientRectangle;
                using (var brush = new LinearGradientBrush(
                    rect, Color.White, LightColor, 45f))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
                
                // Тень вокруг формы
                using (var pen = new Pen(Color.FromArgb(100, 0, 0, 0), 1))
                {
                    e.Graphics.DrawRectangle(pen, 
                        new Rectangle(0, 0, rect.Width - 1, rect.Height - 1));
                }
            };
        }

        /// <summary>
        /// Применяет стиль карточки к панели
        /// </summary>
        public static void ApplyCardStyle(Panel panel)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.None;
            
            panel.Paint += (sender, e) =>
            {
                var panelCtrl = (Panel)sender;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                
                // Тень
                using (var shadowBrush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                {
                    var shadowRect = panelCtrl.ClientRectangle;
                    shadowRect.Offset(3, 3);
                    using (var shadowPath = GetRoundedRectPath(shadowRect, 8))
                        e.Graphics.FillPath(shadowBrush, shadowPath);
                }
                
                // Основная карточка
                using (var path = GetRoundedRectPath(panelCtrl.ClientRectangle, 8))
                {
                    using (var brush = new SolidBrush(Color.White))
                        e.Graphics.FillPath(brush, path);
                    
                    // Граница
                    using (var pen = new Pen(Color.FromArgb(220, 220, 220), 1))
                        e.Graphics.DrawPath(pen, path);
                }
            };
        }

        /// <summary>
        /// Применяет стиль карточки с градиентом
        /// </summary>
        public static void ApplyGradientCardStyle(Panel panel, Color[] gradientColors)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.None;
            
            panel.Paint += (sender, e) =>
            {
                var panelCtrl = (Panel)sender;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                
                // Тень
                using (var shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
                {
                    var shadowRect = panelCtrl.ClientRectangle;
                    shadowRect.Offset(2, 2);
                    using (var shadowPath = GetRoundedRectPath(shadowRect, 10))
                        e.Graphics.FillPath(shadowBrush, shadowPath);
                }
                
                // Градиентная карточка
                using (var path = GetRoundedRectPath(panelCtrl.ClientRectangle, 10))
                {
                    using (var brush = new LinearGradientBrush(
                        panelCtrl.ClientRectangle, 
                        gradientColors[0], 
                        gradientColors[gradientColors.Length - 1], 
                        45f))
                    {
                        if (gradientColors.Length > 2)
                        {
                            var blend = new ColorBlend
                            {
                                Colors = gradientColors,
                                Positions = new float[] { 0f, 0.5f, 1f }
                            };
                            brush.InterpolationColors = blend;
                        }
                        
                        e.Graphics.FillPath(brush, path);
                    }
                    
                    // Белая рамка
                    using (var pen = new Pen(Color.White, 2))
                        e.Graphics.DrawPath(pen, path);
                }
            };
        }

        /// <summary>
        /// Создает путь с скругленными углами
        /// </summary>
        private static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(rect.Location, size);

            // Верхний левый
            path.AddArc(arc, 180, 90);
            
            // Верхний правый
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            
            // Нижний правый
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            
            // Нижний левый
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Создает красивый заголовок с иконкой
        /// </summary>
        public static Panel CreateHeaderPanel(string title, string emoji, Color? color = null)
        {
            var panel = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = color ?? PrimaryColor
            };

            // Градиентный фон
            panel.Paint += (sender, e) =>
            {
                var headerPanel = (Panel)sender;
                using (var brush = new LinearGradientBrush(
                    headerPanel.ClientRectangle, 
                    DarkColor, 
                    PrimaryColor, 
                    45f))
                {
                    e.Graphics.FillRectangle(brush, headerPanel.ClientRectangle);
                }
            };

            var label = new Label
            {
                Text = $"{emoji} {title}",
                Font = TitleFont,
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(0, 10, 0, 0)
            };

            panel.Controls.Add(label);
            return panel;
        }

        /// <summary>
        /// Создает карточку с информацией
        /// </summary>
        public static Panel CreateInfoCard(string title, string value, Color valueColor, string emoji = "📊", bool useGradient = false)
        {
            var panel = new Panel
            {
                Size = new Size(200, 100),
                BackColor = Color.White
            };

            if (useGradient)
            {
                ApplyGradientCardStyle(panel, new Color[] { Color.White, LightColor, Color.White });
            }
            else
            {
                ApplyCardStyle(panel);
            }

            var lblTitle = new Label
            {
                Text = $"{emoji} {title}",
                Location = new Point(15, 15),
                Size = new Size(170, 20),
                Font = SmallFont,
                ForeColor = DarkColor,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblValue = new Label
            {
                Text = value,
                Location = new Point(15, 45),
                Size = new Size(170, 35),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = valueColor,
                TextAlign = ContentAlignment.MiddleLeft
            };

            panel.Controls.AddRange(new Control[] { lblTitle, lblValue });
            return panel;
        }

        /// <summary>
        /// Создает карточку статистики
        /// </summary>
        public static Panel CreateStatCard(string title, string value, string change, Color color, string emoji)
        {
            var panel = new Panel
            {
                Size = new Size(180, 120),
                BackColor = Color.White
            };
            ApplyCardStyle(panel);

            var lblEmoji = new Label
            {
                Text = emoji,
                Location = new Point(15, 15),
                Size = new Size(30, 30),
                Font = new Font("Segoe UI", 14),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(50, 15),
                Size = new Size(115, 20),
                Font = SmallFont,
                ForeColor = DarkColor
            };

            var lblValue = new Label
            {
                Text = value,
                Location = new Point(15, 50),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = color,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblChange = new Label
            {
                Text = change,
                Location = new Point(15, 85),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            panel.Controls.AddRange(new Control[] { lblEmoji, lblTitle, lblValue, lblChange });
            return panel;
        }

        /// <summary>
        /// Применяет стиль к ComboBox
        /// </summary>
        public static void ApplyModernComboBox(ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.Font = NormalFont;
            comboBox.BackColor = Color.White;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            
            comboBox.Paint += (sender, e) =>
            {
                var combo = (ComboBox)sender;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                
                using (var path = GetRoundedRectPath(combo.ClientRectangle, 5))
                {
                    // Фон
                    using (var brush = new SolidBrush(combo.Enabled ? Color.White : Color.FromArgb(240, 240, 240)))
                    {
                        e.Graphics.FillPath(brush, path);
                    }

                    // Граница
                    using (var pen = new Pen(combo.Enabled ? Color.FromArgb(200, 200, 200) : Color.FromArgb(180, 180, 180), 1))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
                
                // Текст
                if (!string.IsNullOrEmpty(combo.Text))
                {
                    var textRect = new Rectangle(
                        combo.ClientRectangle.X + 5,
                        combo.ClientRectangle.Y,
                        combo.ClientRectangle.Width - 25,
                        combo.ClientRectangle.Height);
                    
                    TextRenderer.DrawText(e.Graphics, combo.Text, combo.Font, textRect, 
                        combo.Enabled ? DarkColor : Color.Gray, 
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }
                
                // Стрелка
                var arrowRect = new Rectangle(
                    combo.ClientRectangle.Right - 20,
                    combo.ClientRectangle.Y + (combo.ClientRectangle.Height - 8) / 2,
                    10, 8);
                
                using (var pen = new Pen(combo.Enabled ? DarkColor : Color.Gray, 2))
                {
                    e.Graphics.DrawLine(pen, 
                        arrowRect.Left, arrowRect.Top,
                        arrowRect.Left + 5, arrowRect.Bottom);
                    e.Graphics.DrawLine(pen,
                        arrowRect.Left + 5, arrowRect.Bottom,
                        arrowRect.Left + 10, arrowRect.Top);
                }
            };
        }

        /// <summary>
        /// Применяет стиль к TextBox
        /// </summary>
        public static void ApplyModernTextBox(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.None;
            textBox.Font = NormalFont;
            textBox.BackColor = Color.White;
            
            textBox.Paint += (sender, e) =>
            {
                var txt = (TextBox)sender;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                
                // Подчеркивание
                using (var pen = new Pen(txt.Focused ? PrimaryColor : Color.FromArgb(200, 200, 200), 2))
                {
                    e.Graphics.DrawLine(pen,
                        new Point(0, txt.ClientRectangle.Bottom - 1),
                        new Point(txt.ClientRectangle.Width, txt.ClientRectangle.Bottom - 1));
                }
            };
            
            textBox.Enter += (sender, e) => textBox.Invalidate();
            textBox.Leave += (sender, e) => textBox.Invalidate();
        }

        /// <summary>
        /// Создает панель статуса
        /// </summary>
        public static Panel CreateStatusPanel(string status, bool isOnline)
        {
            var panel = new Panel
            {
                Height = 30,
                Dock = DockStyle.Bottom,
                BackColor = isOnline ? SuccessColor : WarningColor
            };

            var label = new Label
            {
                Text = isOnline ? "✅ Онлайн - подключено к серверу" : "⚠️ Оффлайн - работа с локальными данными",
                Font = SmallFont,
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            panel.Controls.Add(label);
            return panel;
        }
    }
}