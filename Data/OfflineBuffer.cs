using System;
using System.Collections.Generic;
using System.Linq;
using CinemaBookingApp.Models;

namespace CinemaBookingApp.Data
{
    public class OfflineBuffer
    {
        private List<OfflineBooking> _pendingBookings = new List<OfflineBooking>();

        public void AddPendingBooking(OfflineBooking booking)
        {
            _pendingBookings.Add(booking);
        }

        public List<OfflineBooking> GetPendingBookings()
        {
            return _pendingBookings.ToList();
        }

        public int GetPendingBookingsCount()
        {
            return _pendingBookings.Count;
        }

        public void RemovePendingBooking(Guid tempId)
        {
            _pendingBookings.RemoveAll(b => b.TempId == tempId);
        }

        public void ClearPendingBookings()
        {
            _pendingBookings.Clear();
        }
    }
}