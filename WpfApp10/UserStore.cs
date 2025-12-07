using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp10;


    namespace WpfApp10.Services
    {
        public static class UserStore
        {
            private static List<User> _users = new List<User>();

            // Додати користувача
            public static bool AddUser(string username, string password)
            {
                if (_users.Any(u => u.Username == username))
                    return false; // вже існує

                _users.Add(new User(username, password));
                return true;
            }

            // Перевірка користувача
            public static User ValidateUser(string username, string password)
            {
                return _users.FirstOrDefault(u =>
                    u.Username == username && u.Password == password);
            }
        }
    }


