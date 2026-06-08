namespace YadgaarEvents
{
    public class ValidationService
    {
        public bool IsValidPhone(string phone)    => phone != null && phone.Length == 11;
        public bool IsValidCNIC(string cnic)      => cnic  != null && cnic.Length  == 13;
        public bool IsValidPassword(string pwd)   => pwd   != null && pwd.Length   >= 8;
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            email = email.Trim();
            return email.Contains("@") && email.Contains(".");
        }
        public bool IsValidGender(string gender)
        {
            if (gender == null) return false;
            string g = gender.ToLower().Trim();
            return g == "male" || g == "female" || g == "m" || g == "f";
        }
        public bool IsValidAdminUsername(string u) => u != null && u.ToLower() == "admin";
        public bool IsValidAdminPassword(string p) => p != null && p.ToLower() == "admin";
        public bool IsValidAdminCredentials(string u, string p) =>
            IsValidAdminUsername(u) && IsValidAdminPassword(p);
    }
}
