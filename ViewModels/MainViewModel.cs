using _21.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Data;


namespace _21.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _filePath = "disciplines.txt";
        public ObservableCollection<Drink> AllDisciplines { get; set; } = new ObservableCollection<Drink>();
        public ICollectionView DisciplinesView { get; set; }

        private Drink _selectedDiscipline;
        public Drink SelectedDiscipline
        {
            get => _selectedDiscipline;
            set { _selectedDiscipline = value; OnPropertyChanged(nameof(SelectedDiscipline)); }
        }

        public string NewName { get; set; }
        public bool NewStatus { get; set; }

        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand ChangeStatusCommand { get; }
        public RelayCommand SaveCommand { get; }

        public MainViewModel()
        {
            DisciplinesView = CollectionViewSource.GetDefaultView(AllDisciplines);

            LoadData();

            if (AllDisciplines.Count == 0)
            {
                AllDisciplines.Add(new Drink { Name = "Flash - Bubble gum", IsPassed = true });
                AllDisciplines.Add(new Drink { Name = "Monster", IsPassed = false });
                AllDisciplines.Add(new Drink { Name = "Gorrila - Watermelon Melon", IsPassed = true });

                SaveData();
            }
            DisciplinesView = CollectionViewSource.GetDefaultView(AllDisciplines);
            LoadData();
            AddCommand = new RelayCommand(_ => {
                if (!string.IsNullOrEmpty(NewName))
                {
                    AllDisciplines.Add(new Drink { Name = NewName, IsPassed = NewStatus });
                    SaveData();
                }
            });
            DeleteCommand = new RelayCommand(_ => {
                if (SelectedDiscipline != null)
                {
                    AllDisciplines.Remove(SelectedDiscipline);
                    SaveData();
                }
            });
            ChangeStatusCommand = new RelayCommand(_ => {
                if (SelectedDiscipline != null)
                {
                    SelectedDiscipline.IsPassed = !SelectedDiscipline.IsPassed;
                    SaveData();
                }
            });
            SaveCommand = new RelayCommand(_ => SaveData());
        }
        private void SaveData()
        {
            var lines = AllDisciplines.Select(d => $"{d.Name};{d.IsPassed}");
            File.WriteAllLines(_filePath, lines);
        }
        private void LoadData()
        {
            if (File.Exists(_filePath))
            {
                var lines = File.ReadAllLines(_filePath);
                AllDisciplines.Clear();
                foreach (var line in lines)
                {
                    var parts = line.Split(';');
                    if (parts.Length == 2)
                    {
                        AllDisciplines.Add(new Drink
                        {
                            Name = parts[0],
                            IsPassed = bool.Parse(parts[1])
                        });
                    }
                }
            }
        }
        public void ApplyFilter(string type)
        {
            DisciplinesView.Filter = (obj) => {
                var d = obj as Drink;
                if (type == "All") return true;
                if (type == "Passed") return d.IsPassed;
                return !d.IsPassed;
            };
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}