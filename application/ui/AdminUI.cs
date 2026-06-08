using System;
using System.Collections.Generic;

namespace YadgaarEvents
{
    // Original console-based Admin UI — kept for compatibility.
    // WinForms GUI uses AdminDashboardForm instead.
    public class AdminUI
    {
        private BookingService    _bookingService = new BookingService();
        private UserService       _userService    = new UserService();
        private ValidationService _validator      = new ValidationService();

        int ex = ConsoleHelper.StartX;
        int ey = ConsoleHelper.StartY;

        public void AdminLogin()
        {
            while (true)
            {
                ConsoleHelper.ResetScreen();
                ConsoleHelper.PrintHeader("Admin Sign In", ex, ey);
                ConsoleHelper.GoTo(ex, ey + 6); Console.Write("Username: ");
                string username = Console.ReadLine();
                ConsoleHelper.GoTo(ex, ey + 8); Console.Write("Password: ");
                string password = Console.ReadLine();
                if (_validator.IsValidAdminCredentials(username, password))
                {
                    ConsoleHelper.ShowSuccess("Admin access granted!", ex, ey + 10);
                    ConsoleHelper.Wait(1000);
                    ShowAdminMenu();
                    return;
                }
                else
                {
                    ConsoleHelper.ShowError("Wrong username or password!", ex, ey + 10);
                    ConsoleHelper.Wait(1000);
                }
            }
        }

        private void ShowAdminMenu()
        {
            while (true)
            {
                ConsoleHelper.ResetScreen();
                ConsoleHelper.PrintHeader("Admin Panel", ex, ey);
                ConsoleHelper.GoTo(ex, ey + 6);  Console.WriteLine("1. View All Bookings");
                ConsoleHelper.GoTo(ex, ey + 8);  Console.WriteLine("2. View All Registered Users");
                ConsoleHelper.GoTo(ex, ey + 10); Console.WriteLine("3. Update Booking Date");
                ConsoleHelper.GoTo(ex, ey + 12); Console.WriteLine("4. Delete a Booking");
                ConsoleHelper.GoTo(ex, ey + 14); Console.WriteLine("5. Logout");
                ConsoleHelper.GoTo(ex, ey + 16); Console.Write("Enter choice: ");
                string choice = Console.ReadLine();
                Console.Clear(); ConsoleHelper.PrintBanner();
                if      (choice == "1") ViewAllBookings();
                else if (choice == "2") ViewAllUsers();
                else if (choice == "3") UpdateBooking();
                else if (choice == "4") DeleteBooking();
                else if (choice == "5") return;
                else { ConsoleHelper.ShowError("Invalid option!", ex + 29, ey + 10); ConsoleHelper.Wait(1000); }
            }
        }

        private void ViewAllBookings()
        {
            ConsoleHelper.PrintBox();
            ConsoleHelper.PrintHeader("All Bookings", ex, ey);
            var bookings = _bookingService.GetAllBookings();
            int row = ey + 6;
            if (bookings.Count == 0) { ConsoleHelper.GoTo(ex, row); Console.WriteLine("No bookings found."); }
            else foreach (var b in bookings)
            {
                ConsoleHelper.GoTo(ex, row);
                Console.WriteLine($"Name: {b.Name}  |  Area: {b.Area}  |  Contact: {b.Contact}  |  Date: {b.Date}  |  Timing: {b.Timing}  |  Event: {b.EventName}");
                row += 2;
            }
            ConsoleHelper.Wait(3000);
        }

        private void ViewAllUsers()
        {
            ConsoleHelper.PrintBox();
            ConsoleHelper.PrintHeader("Registered Users", ex, ey);
            var users = _userService.GetAllUsers();
            int row = ey + 6;
            if (users.Count == 0) { ConsoleHelper.GoTo(ex, row); Console.WriteLine("No users found."); }
            else foreach (var u in users)
            {
                ConsoleHelper.GoTo(ex, row);
                Console.WriteLine($"Name: {u.Name}  |  CNIC: {u.CNIC}  |  Gender: {u.Gender}  |  Phone: {u.Phone}  |  Email: {u.Email}");
                row += 2;
            }
            ConsoleHelper.Wait(3000);
        }

        private void UpdateBooking()
        {
            ConsoleHelper.PrintBox();
            ConsoleHelper.PrintHeader("Update Booking Date", ex, ey);
            ConsoleHelper.GoTo(ex, ey + 6); Console.Write("Enter contact number: ");
            string contact = Console.ReadLine();
            ConsoleHelper.GoTo(ex, ey + 8); Console.Write("Enter new date (DD/MM/YYYY): ");
            string newDate = Console.ReadLine();
            bool ok = _bookingService.UpdateBookingDate(contact, newDate);
            if (ok) ConsoleHelper.ShowSuccess("Updated!", ex, ey + 10);
            else    ConsoleHelper.ShowError("Not found.", ex, ey + 10);
            ConsoleHelper.Wait(2000);
        }

        private void DeleteBooking()
        {
            ConsoleHelper.PrintBox();
            ConsoleHelper.PrintHeader("Delete Booking", ex, ey);
            ConsoleHelper.GoTo(ex, ey + 6); Console.Write("Enter contact number: ");
            string contact = Console.ReadLine();
            bool ok = _bookingService.DeleteBooking(contact);
            if (ok) ConsoleHelper.ShowSuccess("Deleted!", ex, ey + 8);
            else    ConsoleHelper.ShowError("Not found.", ex, ey + 8);
            ConsoleHelper.Wait(2000);
        }
    }
}
