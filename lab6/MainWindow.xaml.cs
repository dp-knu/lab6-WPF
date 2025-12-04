using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace lab6
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly LuggageCatalog catalog = new LuggageCatalog();
        public ObservableCollection<Passenger> Passengers => catalog.Passengers;
        public ObservableCollection<Passenger> Filtered { get; set; } = new ObservableCollection<Passenger>();

        public string NewName { get; set; } = "Іванов Іван Іванович";
        public string NewCount { get; set; } = "5";
        public string NewWeight { get; set; } = "25.5";
        public string FilterWeight { get; set; } = "20";

        private Passenger selected;
        public Passenger Selected
        {
            get { return selected; }
            set { selected = value; OnPropertyChanged("Selected"); }
        }

        public ICommand AddCommand { get; }
        public ICommand RemoveCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand FilterCommand { get; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            AddCommand = new RelayCommand(Add);
            RemoveCommand = new RelayCommand(Remove, () => Selected != null);
            SaveCommand = new RelayCommand(() => catalog.Save());
            LoadCommand = new RelayCommand(() => { catalog.Load(); OnPropertyChanged("Passengers"); });
            FilterCommand = new RelayCommand(Filter);
        }

        private void Add()
        {
            try
            {
                var p = new Passenger(NewName, int.Parse(NewCount), double.Parse(NewWeight.Replace(".", ",")));
                catalog.Add(p);
                NewName = ""; NewCount = "1"; NewWeight = "10";
                OnPropertyChanged("NewName");
                OnPropertyChanged("NewCount");
                OnPropertyChanged("NewWeight");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Remove()
        {
            if (Selected != null)
                catalog.Remove(Selected);
        }

        private void Filter()
        {
            Filtered.Clear();
            if (double.TryParse(FilterWeight.Replace(".", ","), out double w))
            {
                foreach (var p in catalog.GetOverweightPassengers(w))
                    Filtered.Add(p);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action execute;
        private readonly Func<bool> canExecute;
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }
        public event EventHandler CanExecuteChanged;
        public bool CanExecute(object parameter) => canExecute == null || canExecute();
        public void Execute(object parameter) => execute();
    }
}