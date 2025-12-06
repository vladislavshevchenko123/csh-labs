using _2307g1_DataTemplate.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace _2307g1_DataTemplate.Windows
{
    /// <summary>
    /// Логика взаимодействия для Auth.xaml
    /// </summary>
    public partial class Auth : Window
    {
        private readonly AuthViewModel _viewModel;
        public Auth()
        {
            InitializeComponent();
            DataContext = _viewModel = new();
            _viewModel.authWindow = this;
        }

        private void UsernameTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_viewModel == null) return;
            _viewModel.usernameText = username.Text;
        }

        private void PasswordPB_TextChanged(object sender, RoutedEventArgs e)
        {
            if (_viewModel == null) return;
            _viewModel.passwordText = password.Password;
        }
    }
}
