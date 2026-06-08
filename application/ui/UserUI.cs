using System;
using System.Collections.Generic;

namespace YadgaarEvents
{
    // Original console-based User UI — kept for compatibility.
    // WinForms GUI uses CustomerLoginForm / CustomerDashboardForm instead.
    public class UserUI
    {
        private UserService       _userService    = new UserService();
        private BookingService    _bookingService = new BookingService();
        private ValidationService _validator      = new ValidationService();

        int ex = ConsoleHelper.StartX;
        int ey = ConsoleHelper.StartY;

        public void Login()
        {
            ConsoleHelper.ResetScreen();
            ConsoleHelper.PrintHeader("User Login", ex, ey);
            ConsoleHelper.GoTo(ex, ey + 6); Console.Write("Email: ");
            string email = Console.ReadLine();
            ConsoleHelper.GoTo(ex, ey + 8); Console.Write("Password: ");
            string password = Console.ReadLine();
            if (_userService.Login(email, password))
            {
                ConsoleHelper.ShowSuccess("Login successful!", ex, ey + 10);
                ConsoleHelper.Wait(1000);
            }
            else
            {
                ConsoleHelper.ShowError("Invalid credentials.", ex, ey + 10);
                ConsoleHelper.Wait(1000);
            }
        }

        public void SignUp()
        {
            ConsoleHelper.ResetScreen();
            ConsoleHelper.PrintHeader("User Sign Up", ex, ey);
            ConsoleHelper.GoTo(ex, ey + 6);  Console.Write("Name: ");     string name = Console.ReadLine();
            ConsoleHelper.GoTo(ex, ey + 8);  Console.Write("CNIC: ");     string cnic = Console.ReadLine();
            ConsoleHelper.GoTo(ex, ey + 10); Console.Write("Gender: ");   string gender = Console.ReadLine();
            ConsoleHelper.GoTo(ex, ey + 12); Console.Write("Phone: ");    string phone = Console.ReadLine();
            ConsoleHelper.GoTo(ex, ey + 14); Console.Write("Email: ");    string email = Console.ReadLine();
            ConsoleHelper.GoTo(ex, ey + 16); Console.Write("Password: "); string pwd = Console.ReadLine();
            _userService.SignUp(new User { Name=name, CNIC=cnic, Gender=gender, Phone=phone, Email=email, Password=pwd });
            ConsoleHelper.ShowSuccess("Registered!", ex, ey + 18);
            ConsoleHelper.Wait(1500);
        }
    }
}
