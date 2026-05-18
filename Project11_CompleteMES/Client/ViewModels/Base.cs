using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Project11.Client.ViewModels;

// ── BaseViewModel ─────────────────────────────────────
public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? n = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    protected bool SetProperty<T>(ref T f, T v, [CallerMemberName] string? n = null)
    { if (EqualityComparer<T>.Default.Equals(f, v)) return false; f = v; OnPropertyChanged(n); return true; }
}

// ── RelayCommand ──────────────────────────────────────
public class RelayCommand : ICommand
{
    private readonly Action<object?> _exec;
    private readonly Func<object?, bool>? _can;
    public RelayCommand(Action exec, Func<bool>? can = null) : this(_ => exec(), can is null ? null : _ => can()) { }
    public RelayCommand(Action<object?> exec, Func<object?, bool>? can = null) { _exec = exec; _can = can; }
    public bool CanExecute(object? p) => _can?.Invoke(p) ?? true;
    public void Execute(object? p) => _exec(p);
    public event EventHandler? CanExecuteChanged { add => CommandManager.RequerySuggested += value; remove => CommandManager.RequerySuggested -= value; }
}

// ── AsyncRelayCommand ─────────────────────────────────
public class AsyncRelayCommand : ICommand
{
    private readonly Func<object?, Task> _exec;
    private readonly Func<object?, bool>? _can;
    private bool _busy;
    public AsyncRelayCommand(Func<Task> exec, Func<bool>? can = null) : this(_ => exec(), can is null ? null : _ => can()) { }
    public AsyncRelayCommand(Func<object?, Task> exec, Func<object?, bool>? can = null) { _exec = exec; _can = can; }
    public bool CanExecute(object? p) => !_busy && (_can?.Invoke(p) ?? true);
    public async void Execute(object? p) { _busy = true; CommandManager.InvalidateRequerySuggested(); try { await _exec(p); } finally { _busy = false; CommandManager.InvalidateRequerySuggested(); } }
    public event EventHandler? CanExecuteChanged { add => CommandManager.RequerySuggested += value; remove => CommandManager.RequerySuggested -= value; }
}
