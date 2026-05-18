using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Project05.ViewModels;

/// <summary>
/// 所有 ViewModel 的基底類別
///
/// Python / Odoo 對比：
///   相當於 Odoo models.AbstractModel，提供共用的基礎功能。
///   INotifyPropertyChanged 是 WPF 的「雙向綁定」合約介面：
///     當 C# 屬性值改變時，自動通知 XAML 更新畫面。
///   Odoo 對比：相當於 @api.depends 自動觸發 UI 更新。
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    // 這個 event 是介面要求實作的
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// 通知 XAML 某屬性已改變，觸發 UI 重繪。
    /// [CallerMemberName] 自動帶入目前的屬性名稱，不需要手動傳入字串。
    /// </summary>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>
    /// 設定屬性值並自動通知 UI（標準 MVVM 寫法）
    /// 用法：SetProperty(ref _name, value);
    /// </summary>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
