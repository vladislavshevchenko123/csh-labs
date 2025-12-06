using _2307g1_DataTemplate.Models.Repositories;
using _2307g1_DataTemplate.Tables;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2307g1_DataTemplate.Behaviours
{
    public class UsersControls
    {
        private readonly UserRepository _userRepository = new();
        public void AddRandomUser(object? parameter)
        {
            Debug.WriteLine("ДОБАВЛЕНИЕ");
            User newUser = new();
            Random rand = new Random();

            string RandomWord()
            {
                string smbls = "abcdefghijklmnopqrstuvwxyz";
                string result = "";

                int r = rand.Next() % 10 + 5;
                for (int i = 0; i < r; i++)
                {
                    result += smbls[rand.Next() % 26];
                }

                return result;
            }

            newUser.Username = RandomWord();
            newUser.FullName = RandomWord() + " " + RandomWord();
            newUser.PasswordHash = RandomWord();
            newUser.RoleId = rand.Next() % 3;
            _userRepository.Add(newUser);
        }
        public void DeleteLastUser(object? parameter)
        {
            Debug.WriteLine("УДАЛЕНИЕ");
            _userRepository.Delete(_userRepository.GetLast().Id);
        }
        public void UpdateRandomUser(object? parameter)
        {
            Debug.WriteLine("ОБНОВЛЕНИЕ");
            List<User> users = _userRepository.GetAll().ToList();
            Random rand = new Random();
            int r = rand.Next() % users.Count;
            User randomUser = users[r];
            User updatingUser = _userRepository.Get(randomUser.Id);

            string RandomWord()
            {
                string smbls = "abcdefghijklmnopqrstuvwxyz";
                string result = "";

                int r = rand.Next() % 10 + 5;
                for (int i = 0; i < r; i++)
                {
                    result += smbls[rand.Next() % 26];
                }

                return result;
            }

            updatingUser.Username = RandomWord();
            updatingUser.FullName = RandomWord() + " " + RandomWord();
            _userRepository.Update(updatingUser.Id, updatingUser);
        }
    
        public bool Login(string username, string password)
        {
            List<User> users = _userRepository.GetAll().ToList();
            foreach (User user in users)
            {
                if (user.Username == username && user.PasswordHash == password) return true;
            }
            return false;
        }
        public User GetUserByUsername(string username)
        {
            List<User> users = _userRepository.GetAll().ToList();
            foreach (User user in users)
            {
                if (user.Username == username) return user;
            }
            return null;
        }
    }
}
