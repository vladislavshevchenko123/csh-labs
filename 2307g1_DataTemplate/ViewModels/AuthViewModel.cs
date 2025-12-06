using _2307g1_DataTemplate.Behaviours;
using _2307g1_DataTemplate.Commands;
using _2307g1_DataTemplate.Models.Entities;
using _2307g1_DataTemplate.Models.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using _2307g1_DataTemplate.Windows;

namespace _2307g1_DataTemplate.ViewModels
{
    internal class AuthViewModel : Entity
    {
        public Window authWindow;

        public ObservableCollection<Tables.User> Users;

        private UserRepository _userRepository;
        private readonly UsersControls _uc = new();

        public string usernameText = "";
        public string passwordText = "";

        public ICommand LoginCommand { get; }
        public AuthViewModel()
        {
            LoginCommand = new MyCommand(Login);
            _userRepository = new UserRepository();
            Users = new ObservableCollection<Tables.User>(_userRepository.GetAll());
        }
        void Login(object? parameter)
        {
            if (_uc.Login(usernameText, passwordText))
            {
                Debug.WriteLine("ВХОД УСПЕШЕН");
                UserSettings.CurrentUser = _uc.GetUserByUsername(usernameText);
                Window mainWindow = new MainWindow();
                mainWindow.Show();
                authWindow.Close();
            }
            else
            {
                MessageBox.Show("Неправильный логин или пароль", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
