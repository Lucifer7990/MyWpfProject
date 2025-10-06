using System.Windows;


namespace MyWpfApptest;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MainContent.Content = new Views.DashboardPage();

    }
    private void Dashboard_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new Views.DashboardPage();
    }

    private void Reports_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new Views.Reports();
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new Views.Settings();
    }
}