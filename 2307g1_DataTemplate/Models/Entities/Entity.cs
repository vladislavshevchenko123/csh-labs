using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace _2307g1_DataTemplate.Models.Entities
{
    public abstract class Entity : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName]string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}