using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practica_3.Data;
using Practica_3.Models;
using Practica_3.ViewModels;
using System.Linq;

namespace Practica_3.Views
{
    public partial class ItemWindowControl : UserControl
    {
        public ItemWindowControl()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();

            DataItems.ItemsSource = App.DbContext.Items.ToList();
        }

        private async void DataGrid_DoubleTapped1(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            var selectedItem = DataItems.SelectedItem as Item;

            if (selectedItem == null) return;

            ItemsContextData.selectedItem = selectedItem;

            var createItems = new CreateChangeItem();
            var parent = App.mainWindow;
            await createItems.ShowDialog(parent);

            DataItems.ItemsSource = App.DbContext.Items.ToList();
        }

        private async void Button_Click_5(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ItemsContextData.selectedItem = null;

            var createItems = new CreateChangeItem();
            var parent = App.mainWindow;
            await createItems.ShowDialog(parent);

            DataItems.ItemsSource = App.DbContext.Items.ToList();
        }
    }
}

