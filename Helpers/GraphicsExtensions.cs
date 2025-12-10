using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CinemaBookingApp.Helpers
{
    /// <summary>
    /// Расширения для Graphics для рисования скругленных прямоугольников
    /// </summary>
    public static class GraphicsExtensions
    {
        /// <summary>
        /// Рисует скругленный прямоугольник
        /// </summary>
        public static void DrawRoundedRectangle(this Graphics graphics, Pen pen, Rectangle rect, int radius)
        {
            using (var path = CreateRoundedRectanglePath(rect, radius))
            {
                graphics.DrawPath(pen, path);
            }
        }

        /// <summary>
        /// Заливает скругленный прямоугольник
        /// </summary>
        public static void FillRoundedRectangle(this Graphics graphics, Brush brush, Rectangle rect, int radius)
        {
            using (var path = CreateRoundedRectanglePath(rect, radius))
            {
                graphics.FillPath(brush, path);
            }
        }

        /// <summary>
        /// Создает путь для скругленного прямоугольника
        /// </summary>
        private static GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();   
            int diameter = radius * 2;

            // Верхний левый угол
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            // Верхний правый угол
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            // Нижний правый угол
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            // Нижний левый угол
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}

