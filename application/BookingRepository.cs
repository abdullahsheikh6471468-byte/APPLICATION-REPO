using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace YadgaarEvents
{
    public class BookingRepository
    {
        public List<Booking> GetAllBookings()
        {
            var list = new List<Booking>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = "SELECT CustomerName,Area,Contact,EventDate,Timing,EventName FROM Bookings";
                using (var cmd = new MySqlCommand(q, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new Booking
                        {
                            Name      = r.GetString(0),
                            Area      = r.GetString(1),
                            Contact   = r.GetString(2),
                            Date      = r.GetString(3),
                            Timing    = r.GetString(4),
                            EventName = r.GetString(5)
                        });
            }
            return list;
        }

        public void AddBooking(Booking b)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = "INSERT INTO Bookings(CustomerName,Area,Contact,EventDate,Timing,EventName)" +
                           " VALUES(@n,@a,@c,@d,@t,@e)";
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@n", b.Name);
                    cmd.Parameters.AddWithValue("@a", b.Area);
                    cmd.Parameters.AddWithValue("@c", b.Contact);
                    cmd.Parameters.AddWithValue("@d", b.Date);
                    cmd.Parameters.AddWithValue("@t", b.Timing);
                    cmd.Parameters.AddWithValue("@e", b.EventName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SaveAllBookings(List<Booking> bookings)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("TRUNCATE TABLE Bookings", conn))
                    cmd.ExecuteNonQuery();
                foreach (var b in bookings) AddBookingConn(b, conn);
            }
        }

        private void AddBookingConn(Booking b, MySqlConnection conn)
        {
            string q = "INSERT INTO Bookings(CustomerName,Area,Contact,EventDate,Timing,EventName)" +
                       " VALUES(@n,@a,@c,@d,@t,@e)";
            using (var cmd = new MySqlCommand(q, conn))
            {
                cmd.Parameters.AddWithValue("@n", b.Name);
                cmd.Parameters.AddWithValue("@a", b.Area);
                cmd.Parameters.AddWithValue("@c", b.Contact);
                cmd.Parameters.AddWithValue("@d", b.Date);
                cmd.Parameters.AddWithValue("@t", b.Timing);
                cmd.Parameters.AddWithValue("@e", b.EventName);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Booking> GetBookingsByContact(string contact)
        {
            var list = new List<Booking>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = "SELECT CustomerName,Area,Contact,EventDate,Timing,EventName FROM Bookings WHERE Contact=@c";
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@c", contact);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Booking
                            {
                                Name      = r.GetString(0),
                                Area      = r.GetString(1),
                                Contact   = r.GetString(2),
                                Date      = r.GetString(3),
                                Timing    = r.GetString(4),
                                EventName = r.GetString(5)
                            });
                }
            }
            return list;
        }
    }
}
