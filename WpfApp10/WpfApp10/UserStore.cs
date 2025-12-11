
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WpfApp10.Models;

namespace WpfApp10.Services
{
    public static class UserStore
    {
        private static readonly string FilePath = "users.txt";

        private static List<User> _users = LoadUsers();

        // -------------------------
        //    ЗАВАНТАЖЕННЯ
        // -------------------------
        private static List<User> LoadUsers()
        {
            var list = new List<User>();

            if (!File.Exists(FilePath))
                return list;

            foreach (var line in File.ReadAllLines(FilePath))
            {
                if (!line.Contains("|")) continue;

                string[] parts = line.Split('|');
                if (parts.Length == 2)
                {
                    list.Add(new User(parts[0], parts[1]));
                }
            }

            return list;
        }

        // -------------------------
        //    ЗБЕРЕЖЕННЯ
        // -------------------------
        private static void SaveUsers()
        {
            var lines = _users.Select(u => $"{u.Username}|{u.Password}");
            File.WriteAllLines(FilePath, lines);
        }

        // -------------------------
        //     ДОДАТИ
        // -------------------------
        public static bool AddUser(string username, string password)
        {
            if (_users.Any(u => u.Username == username))
                return false;

            _users.Add(new User(username, password));
            SaveUsers();

            return true;
        }

        // -------------------------
        //     ПЕРЕВІРИТИ
        // -------------------------
        public static User ValidateUser(string username, string password)
        {
            return _users.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password);
        }
    }
}

