using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ExamApp;

public class MainViewModel : INotifyPropertyChanged
{
    private int _count = 10;
    private string _currentSequence = "";

    public int Count
    {
        get => _count;
        set
        {
            _count = value;
            OnPropertyChanged();
        }
    }

    public string CurrentSequence
    {
        get => _currentSequence;
        set
        {
            _currentSequence = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<RequestHistoryItem> History { get; } = new();

    public ICommand GenerateCommand { get; }

    public MainViewModel()
    {
        GenerateCommand = new RelayCommand(GeneratePrimes);

        Database.CreateTable();
        LoadHistory();
        LoadLastSequence();
    }

    private void GeneratePrimes()
    {
        if (Count <= 0)
        {
            CurrentSequence = "Введите число больше 0";
            return;
        }

        var numbers = new List<int>();

        foreach (int number in new PrimeSequence(Count))
        {
            numbers.Add(number);
        }

        CurrentSequence = string.Join(", ", numbers);

        Database.SaveRequest(Count, CurrentSequence);
        LoadHistory();
    }

    private void LoadHistory()
    {
        History.Clear();

        foreach (var item in Database.LoadHistory())
        {
            History.Add(item);
        }
    }

    private void LoadLastSequence()
    {
        string lastSequence = Database.LoadLastSequence();

        if (!string.IsNullOrEmpty(lastSequence))
        {
            CurrentSequence = lastSequence;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
