using _2307g1_DataTemplate.Commands;
using _2307g1_DataTemplate.Models.Repositories;
using _2307g1_DataTemplate.Tables;
using _2307g1_DataTemplate.Windows;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace _2307g1_DataTemplate.ViewModels
{
    internal class ModeratorsViewModel : INotifyPropertyChanged
    {
        public Window moderatorsWindow;

        private UserRepository _userRepository;

        private int _currentUserId = -1;
        public int CurrentUserId
        {
            get => _currentUserId;
            set { _currentUserId = value; OnPropertyChanged(); }
        }

        private string _usernameText = "username";
        public string UsernameText
        {
            get => _usernameText;
            set { _usernameText = value; OnPropertyChanged(); }
        }

        private string _fullnameText = "fullname";
        public string FullnameText
        {
            get => _fullnameText;
            set { _fullnameText = value; OnPropertyChanged(); }
        }

        private bool _isActiveBool = true;
        public bool IsActiveBool
        {
            get => _isActiveBool;
            set { _isActiveBool = value; OnPropertyChanged(); }
        }

        private string _passwordText = "";
        public string PasswordText
        {
            get => _passwordText;
            set { _passwordText = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }

        public ModeratorsViewModel()
        {
            _userRepository = new UserRepository();
            SaveCommand = new MyCommand(Save);
        }

        public ModeratorsViewModel(User user) : this()
        {
            if (user == null) return;
            CurrentUserId = user.Id;
            UsernameText = user.Username;
            FullnameText = user.FullName;
            IsActiveBool = user.IsActive ?? false; // подстраховка, если nullable
            PasswordText = user.PasswordHash;
        }

        private void Save(object? parameter)
        {
            var updatingUser = _userRepository.Get(CurrentUserId);
            if (updatingUser == null) return;

            updatingUser.Username = UsernameText;
            updatingUser.FullName = FullnameText;
            updatingUser.IsActive = IsActiveBool;
            updatingUser.PasswordHash = PasswordText;

            _userRepository.Update(CurrentUserId, updatingUser);

            Window mainWindow = new MainWindow();
            mainWindow.Show();
            moderatorsWindow.Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
