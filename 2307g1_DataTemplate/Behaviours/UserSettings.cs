using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _2307g1_DataTemplate.Tables;

namespace _2307g1_DataTemplate.Behaviours
{
    public static class UserSettings
    {
        static int _currentUserId;
        public static int CurrentUserId
        {
            get
            {
                return _currentUserId;
            }
            set
            {
                _currentUserId = value;
                CurrentUser = new Models.Repositories.UserRepository().Get(_currentUserId);
            }
        }
        public static User CurrentUser;
        public static bool IsModerator
        {
            get
            {
                return CurrentUser.RoleId <= 1;
            }
        }
    }
}
