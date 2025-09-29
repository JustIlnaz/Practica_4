using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practica_3.Data;
using Practica_3.Models;
using Practica_3.ViewModels;
using System.Linq;

namespace Practica_3.Views
{
    public partial class BasketWindowControl : UserControl
    {
        public BasketWindowControl()
        {
            InitializeComponent();
            App.DbContext.Users.ToList();
            App.DbContext.Items.ToList();
            
            DataBasket.ItemsSource = App.DbContext.Baskets.ToList();
        }

        private async void DataGrid_DoubleTapped2(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            var selectedBasket = DataBasket.SelectedItem as Basket;

            if (selectedBasket == null) return;

            BasketContextData.selectedBasket = selectedBasket;

            var createBasket = new CreateChangeBasket();
            var parent = App.mainWindow;
            await createBasket.ShowDialog(parent);

            DataBasket.ItemsSource = App.DbContext.Baskets.ToList();
        }

        private async void Button_Click_7(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            BasketContextData.selectedBasket = null; // ������ ContextData.selectedLogin1InMainWindow

            var createBasket = new CreateChangeBasket();
            var parent = App.mainWindow;
            await createBasket.ShowDialog(parent);

            DataBasket.ItemsSource = App.DbContext.Baskets.ToList();
        }
    }
}

