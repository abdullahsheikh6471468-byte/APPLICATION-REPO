using System.Collections.Generic;

namespace YadgaarEvents
{
    public class UserService
    {
        private UserRepository _repo = new UserRepository();

        public bool Login(string email, string password)
        {
            var list = _repo.GetAllUsers();
            foreach (var u in list)
                if (u.Email == email && u.Password == password) return true;
            return false;
        }

        public User LoginGetUser(string email, string password) =>
            _repo.FindByEmailPassword(email, password);

        public void SignUp(User user) => _repo.AddUser(user);

        public List<User> GetAllUsers() => _repo.GetAllUsers();

        public bool EmailExists(string email) => _repo.EmailExists(email);
    }
}
