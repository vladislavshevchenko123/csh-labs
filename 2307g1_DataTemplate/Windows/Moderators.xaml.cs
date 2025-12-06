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
    /// Логика взаимодействия для Moderators.xaml
    /// </summary>
    public partial class Moderators : Window
    {

        private readonly ModeratorsViewModel _viewModel;
        public Moderators()
        {
            InitializeComponent();
        }
        public Moderators(Tables.User user)
        {
            InitializeComponent();
            DataContext = _viewModel = new(user);
            _viewModel.moderatorsWindow = this;
        }
    }
}
