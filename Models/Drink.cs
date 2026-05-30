using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace _21.Models
{
    public class Drink : INotifyPropertyChanged
    {
        private string _name;
        private bool _isPassed;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public bool IsPassed
        {
            get => _isPassed;
            set { _isPassed = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}