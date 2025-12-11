using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp10
{

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Password { get; set; }

        public User()
        {
            RegistrationDate = DateTime.Now;
        }

        public User(int id, string username, string passwordHash)
        {
            Id = id;
            Username = username;
            PasswordHash = passwordHash;
            RegistrationDate = DateTime.Now;
        }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
            RegistrationDate = DateTime.Now;
        }
    }
}

