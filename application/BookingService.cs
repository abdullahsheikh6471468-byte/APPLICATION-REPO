using System.Collections.Generic;

namespace YadgaarEvents
{
    public class BookingService
    {
        private BookingRepository _repo = new BookingRepository();

        public void AddBooking(Booking b)        => _repo.AddBooking(b);
        public List<Booking> GetAllBookings()     => _repo.GetAllBookings();
        public List<Booking> GetByContact(string c) => _repo.GetBookingsByContact(c);

        public bool UpdateBookingDate(string contact, string newDate)
        {
            var list = _repo.GetAllBookings();
            bool found = false;
            foreach (var b in list)
                if (b.Contact == contact) { b.Date = newDate; found = true; break; }
            if (found) _repo.SaveAllBookings(list);
            return found;
        }

        public bool DeleteBooking(string contact)
        {
            var list = _repo.GetAllBookings();
            bool found = false;
            for (int i = 0; i < list.Count; i++)
                if (list[i].Contact == contact) { list.RemoveAt(i); found = true; break; }
            if (found) _repo.SaveAllBookings(list);
            return found;
        }
    }
}
