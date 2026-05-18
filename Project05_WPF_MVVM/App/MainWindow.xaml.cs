using Project05.ViewModels;
using System.Windows;

namespace Project05;

/// <summary>
/// MVVM 模式下 Code-Behind 幾乎是空的！
/// 所有邏輯都在 WorkOrderListViewModel.cs。
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // DataContext 已在 XAML 中宣告，不需要在這裡設定
    }
}
