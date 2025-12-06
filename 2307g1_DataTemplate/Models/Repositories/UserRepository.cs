using _2307g1_DataTemplate.Interfaces;
using _2307g1_DataTemplate.Tables;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2307g1_DataTemplate.Models.Repositories
{
    public class UserRepository : IRepository<User>
    {
        static public event EventHandler<EventArgs> OnUsersChanged;
        public void Add(User user)
        {
            try
            {
                Debug.WriteLine($"добавляемый юзер: Id - [{user.Id}]; username - [{user.Username}]; fullname - [{user.FullName}]; password - [{user.PasswordHash}]");
                using var context = new TablegamesContext();
                context.Update(user);
                context.SaveChanges();
                OnUsersChanged?.Invoke(this, EventArgs.Empty);
            }
            catch
            {
                Debug.WriteLine("ДОБАВЛЕНИЕ ПОШЛО ПО БОРОДЕ");
            }
        }

        public void Delete(int id)
        {
            try
            {
                using var context = new TablegamesContext();
                var user = context.Users.FirstOrDefault(x => x.Id == id);
                if (user != null)
                {
                    context.Remove(user);
                    context.SaveChanges();
                }
                OnUsersChanged?.Invoke(this, EventArgs.Empty);
            }
            catch
            {
                Debug.WriteLine("УДАЛЕНИЕ ПОШЛО ПО БОРОДЕ");
            }
        }
        public void Update(int id, User user)
        {
            try
            {
                using var context = new TablegamesContext();
                var _userInDb = context.Users.FirstOrDefault(x => x.Id == id); //ОШИБКА ГДЕ-ТО ТУТ ВЫЛЕТАЕТ
                if (_userInDb != null && _userInDb.Id == id)
                {
                    _userInDb.Username = user.Username;
                    _userInDb.FullName = user.FullName;
                    _userInDb.IsActive = user.IsActive;
                    _userInDb.RoleId = user.RoleId;
                    _userInDb.Role = user.Role;
                    _userInDb.PasswordHash = user.PasswordHash;
                    ///Либо так, помечаем самостоятельно
                    //context.Entry(_userInDb).State = EntityState.Modified;
                    //Либо оставляем это контексту
                    context.Update(_userInDb);
                    context.SaveChanges();
                }
                OnUsersChanged?.Invoke(this, EventArgs.Empty);
            }
            catch
            {
                Debug.WriteLine("ОБНОВЛЕНИЕ ПОШЛО ПО БОРОДЕ");
            }
        }

        public User? Find(Predicate<User> predicate)
        {
            using var context = new TablegamesContext();
            return context.Users.FirstOrDefault(u => predicate(u));
        }
        public User? Get(int id)
        {
            using var context = new TablegamesContext();
            return context.Users.FirstOrDefault(x => x.Id == id);
        }
        public User? GetLast()
        {
            using var context = new TablegamesContext();
            return context.Users.OrderBy(u => u.Id).LastOrDefault();
        }
        public IEnumerable<User> GetAll()
        {
            using var context = new TablegamesContext();
            return [.. context.Users];
        }
    }
}