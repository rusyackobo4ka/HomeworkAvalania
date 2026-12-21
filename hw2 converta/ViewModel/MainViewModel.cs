namespace hw2_converta.ViewModel;

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

public class MainViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private readonly Dictionary<string, decimal> _rates = new()
    {
        ["EUR"] = 1.00m,
        ["USD"] = 1.08m,
        ["GBP"] = 0.85m,
        ["RUB"] = 98.50m,
        ["CNY"] = 7.85m,
        ["JPY"] = 162.30m,
        ["CHF"] = 0.94m,
        ["TRY"] = 35.20m,
        ["KZT"] = 495.00m,
        ["BYN"] = 3.55m,
        ["UAH"] = 42.30m,
        ["PLN"] = 4.30m
    };

    public List<string> Currencies { get; }

    private string _from = "EUR";
    public string From
    {
        get => _from;
        set
        {
            _from = value;
            OnPropertyChanged();
            Convert();
        }
    }

    private string _to = "USD";
    public string To
    {
        get => _to;
        set
        {
            _to = value;
            OnPropertyChanged();
            Convert();
        }
    }

    private string _amount = "";
    public string Amount
    {
        get => _amount;
        set
        {
            _amount = value;
            OnPropertyChanged();
            Convert();
        }
    }

    private string _result = "";
    public string Result
    {
        get => _result;
        private set
        {
            _result = value;
            OnPropertyChanged();
        }
    }

    public MainViewModel()
    {
        Currencies = _rates.Keys.ToList();
    }

    private void Convert()
    {
        if (!decimal.TryParse(Amount, out var amount))
        {
            Result = "";
            return;
        }
        
        Result = (amount / _rates[From] * _rates[To]).ToString("F2");
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}