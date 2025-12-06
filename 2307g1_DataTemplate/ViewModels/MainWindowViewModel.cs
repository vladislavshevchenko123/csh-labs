using _2307g1_DataTemplate.Behaviours;
using _2307g1_DataTemplate.Commands;
using _2307g1_DataTemplate.Models.Entities;
using _2307g1_DataTemplate.Models.Repositories;
using _2307g1_DataTemplate.Tables;
using _2307g1_DataTemplate.Windows;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace _2307g1_DataTemplate.ViewModels
{
    public class MainWindowViewModel : Entity, INotifyPropertyChanged
    {
        public Window mainWindow;

        private readonly UsersControls _uc = new();
        private UserRepository _userRepository;

        private ObservableCollection<Tables.User> _users;
        public ObservableCollection<Tables.User> Users
        {
            get => _users;
            set
            {
                _users = value;
                OnPropertyChanged(nameof(Users));
            }
        }

        public ICommand AddUserCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand UpdateUserCommand { get; }
        public ICommand UpdateCurrentUser { get; }

        public MainWindowViewModel()
        {
            AddUserCommand = new MyCommand(_uc.AddRandomUser);
            DeleteUserCommand = new MyCommand(_uc.DeleteLastUser);
            UpdateUserCommand = new MyCommand(_uc.UpdateRandomUser);
            UpdateCurrentUser = new MyCommand(UpdateUser);

            _userRepository = new UserRepository();
            Users = new ObservableCollection<Tables.User>(_userRepository.GetAll());

            UserRepository.OnUsersChanged += UpdateUsers;
        }

        void UpdateUser(object? parameter)
        {
            User user = parameter as User;
            Window moderatorsWindow = new Moderators(user);
            moderatorsWindow.Show();
            mainWindow.Close();
        }

        private void UpdateUsers(object? sender, EventArgs e) => UpdateUsers();

        void UpdateUsers()
        {
            var collection = _userRepository.GetAll();

            // Очищаем и добавляем элементы в существующую коллекцию
            Users.Clear();
            foreach (var user in collection)
            {
                Users.Add(user);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}