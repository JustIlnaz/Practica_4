using Avalonia.Controls;
using Practica_3.Data;
using Practica_3.Models;
using Practica_3.ViewModels;

namespace Practica_3.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            App.mainWindow = this;

            DataContext = new MainWindowViewModel(); 
        }

        private  void User_Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            MainControl.Content = new UsersWindowControl();
            //UsersWindow usersWindow = new UsersWindow();
            //usersWindow.Show();
        }
        private async void Item_Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            MainControl.Content = new ItemWindowControl();

            //ItemWindow itemWindow = new ItemWindow();
            //itemWindow.Show();
        }
        private async void Basket_Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            MainControl.Content = new BasketWindowControl();

            //BasketWindow basketWindow = new BasketWindow();
            //basketWindow.Show();
        }
    }
}