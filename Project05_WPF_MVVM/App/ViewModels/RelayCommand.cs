using System.Windows.Input;

namespace Project05.ViewModels;

/// <summary>
/// 把 Button Click 等事件封裝成命令物件，讓 ViewModel 不需要參照 UI。
///
/// Python 對比：
///   相當於把 def on_button_click(self): 包成一個可傳遞的物件。
///   XAML 中用 Command="{Binding SaveCommand}" 綁定，不寫 Click 事件。
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;

    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute    = execute;
        _canExecute = canExecute;
    }

    // 簡化建構子：不需要參數的 Action
    public RelayCommand(Action execute, Func<bool>? canExecute = null)
        : this(_ => execute(), canExecute is null ? null : _ => canExecute()) { }

    // 按鈕是否可點擊（灰色 = false）
    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    // 執行命令
    public void Execute(object? parameter) => _execute(parameter);

    // 通知 WPF 重新檢查 CanExecute
    public event EventHandler? CanExecuteChanged
    {
        add    => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}
