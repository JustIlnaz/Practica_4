using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practica_3.Data;
using Practica_3.Models;
using Practica_3.ViewModels;
using System.Linq;

namespace Practica_3.Views
{
    public partial class UsersWindowControl : UserControl
    {
        public UsersWindowControl()
        {
            InitializeComponent();
            App.DbContext.Users.ToList();
            MainDataGrid.ItemsSource = App.DbContext.Logins.ToList();
        }

        private async void DataGrid_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            var selectedLogin = MainDataGrid.SelectedItem as Login;

            if (selectedLogin == null) return;

            ContextData.selectedLogin1InMainWindow = selectedLogin;

            var createAndChangeUserWindow = new CreateChangeUser();
            var parent = App.mainWindow;
            await createAndChangeUserWindow.ShowDialog(parent);

            MainDataGrid.ItemsSource = App.DbContext.Logins.ToList();
        }

        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ContextData.selectedLogin1InMainWindow = null;

            var createAndChangeUserWindow = new CreateChangeUser();
            var parent = App.mainWindow;
            await createAndChangeUserWindow.ShowDialog(parent);
            MainDataGrid.ItemsSource = App.DbContext.Logins.ToList();
        }

        //private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        //{
        //    if (MainDataGrid.SelectedItem == null) return;

        //    var user = MainDataGrid.SelectedItem as User;

        //    var selected_user = App.DbContext.Users.FirstOrDefault(x => x.IdUser == user.IdUser);
        //    var selected_login = App.DbContext.Logins.FirstOrDefault(x => x.UserId == user.IdUser);

        //    if (selected_login == null || selected_user == null) return;

        //    App.DbContext.Logins.Remove(selected_login);
        //    App.DbContext.Users.Remove(selected_user);
        //    App.DbContext.SaveChanges();
        //}
    }
}

