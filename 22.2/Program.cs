using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22._2
{
  

    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(string username)
            : base($"Пользователь {username} не найден!") { }
    }

    public class UserDatabase
    {
        private Dictionary<string, string> users;

        public UserDatabase()
        {
            users = new Dictionary<string, string>
        {
            {"dasha", "Даша Е"},
            {"alex", "Алексей С"},
            {"karina", "Карина Ю"}
        };
        }

        public string FindUser(string login)
        {
            if (!users.ContainsKey(login)) throw new UserNotFoundException(login);
            return users[login];
        }
    }

    class Program
    {
        static void Main()
        {
            UserDatabase db = new UserDatabase();
            Console.WriteLine("Ищем пользователя vasya...");

            try
            {
                string user = db.FindUser("vasya");
                Console.WriteLine($"Найден: {user}");
            }
            catch (UserNotFoundException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }

            Console.WriteLine("\nИщем пользователя ivan...");

            try
            {
                string user = db.FindUser("ivan");
                Console.WriteLine($"Найден: {user}");
            }
            catch (UserNotFoundException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
    }
}