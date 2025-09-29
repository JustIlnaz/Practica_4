using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practica_3.Data;
using Practica_3.Models;
using Practica_3.ViewModels;
using System.Linq;

namespace Practica_3;

public partial class CreateChangeUser : Window
{
    public CreateChangeUser()
    {
        InitializeComponent();
        var dataContextLogin = new Login();
        dataContextLogin.User = new User();

        ComboRole.ItemsSource = App.DbContext.Roles.ToList();
        
        DataContext = dataContextLogin;

        MainWindowViewModel view_model = new MainWindowViewModel();

        if (ContextData.selectedLogin1InMainWindow == null) return;
        DataContext = ContextData.selectedLogin1InMainWindow;
    }
    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(FullNameText.Text)) return;
        if (string.IsNullOrEmpty(PhoneNumberText.Text)) return; 
        if (string.IsNullOrEmpty(DescriptionText.Text)) return;
        if (string.IsNullOrEmpty(LoginText.Text)) return;
        if (string.IsNullOrEmpty(PasswordText.Text)) return;


        if (ContextData.selectedLogin1InMainWindow != null)
        {
            var IdLogin = ContextData.selectedLogin1InMainWindow.IdLogin;

            var thisLogin = App.DbContext.Logins.FirstOrDefault(x => x.IdLogin == ContextData.selectedLogin1InMainWindow.IdLogin); 
            var thisUser = App.DbContext.Logins.FirstOrDefault(x => x.UserId == ContextData.selectedLogin1InMainWindow.IdLogin);
            if (thisLogin == null) return;

            var thisContextLogin = DataContext as Login;
            thisLogin = thisContextLogin;
        }
        else
        {
            var thisContextLogin = DataContext as Login;

            App.DbContext.Logins.Add(thisContextLogin);
            App.DbContext.SaveChanges();   
        }
        App.DbContext.SaveChanges();
        this.Close();
    }
}