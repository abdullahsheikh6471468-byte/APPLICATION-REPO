using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace YadgaarEvents
{
    public class UserRepository
    {
        public List<User> GetAllUsers()
        {
            var list = new List<User>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = "SELECT Name,CNIC,Gender,Phone,Email,Password FROM Users";
                using (var cmd = new MySqlCommand(q, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new User
                        {
                            Name     = r.GetString(0),
                            CNIC     = r.GetString(1),
                            Gender   = r.GetString(2),
                            Phone    = r.GetString(3),
                            Email    = r.GetString(4),
                            Password = r.GetString(5)
                        });
            }
            return list;
        }

        public void AddUser(User u)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = "INSERT INTO Users(Name,CNIC,Gender,Phone,Email,Password)" +
                           " VALUES(@n,@c,@g,@p,@e,@pw)";
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@n",  u.Name);
                    cmd.Parameters.AddWithValue("@c",  u.CNIC);
                    cmd.Parameters.AddWithValue("@g",  u.Gender);
                    cmd.Parameters.AddWithValue("@p",  u.Phone);
                    cmd.Parameters.AddWithValue("@e",  u.Email);
                    cmd.Parameters.AddWithValue("@pw", u.Password);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public User FindByEmailPassword(string email, string password)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = "SELECT Name,CNIC,Gender,Phone,Email,Password FROM Users WHERE Email=@e AND Password=@p LIMIT 1";
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@e", email);
                    cmd.Parameters.AddWithValue("@p", password);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read())
                            return new User
                            {
                                Name = r.GetString(0), CNIC = r.GetString(1),
                                Gender = r.GetString(2), Phone = r.GetString(3),
                                Email = r.GetString(4), Password = r.GetString(5)
                            };
                }
            }
            return null;
        }

        public bool EmailExists(string email)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = "SELECT COUNT(*) FROM Users WHERE Email=@e";
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@e", email);
                    return System.Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
    }
}
