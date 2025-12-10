using System;
using System.Collections.Generic;

namespace CinemaBookingApp.Models
{
    /// <summary>
    /// Локальное представление бронирования, сохраняемое при отсутствии соединения.
    /// </summary>
    public class OfflineBooking
    {
        /// <summary>
        /// Временный идентификатор для сопоставления после синхронизации.
        /// </summary>
        public Guid TempId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Идентификатор созданного бронирования в БД (заполняется после синка).
        /// </summary>
        public int? BookingId { get; set; }

        /// <summary>
        /// Пользователь, инициировавший бронирование.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Целевой сеанс.
        /// </summary>
        public int ScreeningId { get; set; }

        /// <summary>
        /// Список выбранных мест.
        /// </summary>
        public List<string> SeatNumbers { get; set; } = new();

        /// <summary>
        /// Итоговая стоимость заказа.
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Дата создания записи в офлайн-буфере.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Текущий статус офлайн-заказа.
        /// </summary>
        public string Status { get; set; } = "pending";
    }
}


