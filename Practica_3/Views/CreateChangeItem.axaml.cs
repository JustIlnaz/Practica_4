using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practica_3.Data;
using Practica_3.Models;
using Practica_3.ViewModels;
using System.Linq;

namespace Practica_3;

public partial class CreateChangeItem : Window
{
    public CreateChangeItem()
    {
        InitializeComponent();

        var dataContextItem = new Item();
        DataContext = dataContextItem;

        if (ItemsContextData.selectedItem != null)
        {
            DataContext = ItemsContextData.selectedItem;
        }

        //DataContext = new MainWindowViewModel();

        //if (ItemsContextData.selectedItem == null) return;
        //DescriptionText.Text = ItemsContextData.selectedItem.Description;
        //NameText.Text = ItemsContextData.selectedItem.Name;
        //PriceText.Text = ItemsContextData.selectedItem.Price;
    }

    public bool CheckPrice(string price)
    {
        if (string.IsNullOrEmpty(price)) return true;
        return !decimal.TryParse(price, out _);

        //string number = "0123456789";

        //bool flag = false;
        //if (price != null)
        //{
        //    for (int i = 0; i < price.Length; i++)
        //    {
        //        if (price[i] == '0' || price[i] == '1' || price[i] == '2' || price[i] == '3' || price[i] == '4' || price[i] == '5' || price[i] == '6' || price[i] == '7' || price[i] == '8' || price[i] == '9')
        //        {
        //            flag = false;
        //        }
        //        else
        //        {
        //            flag = true;
        //            break;
        //        }

        //    }
        //    return flag;
        //}
        //return flag;
    }

        private void Button_Click30(object? sender, Avalonia.Interactivity.RoutedEventArgs e) 
    {
        if (string.IsNullOrEmpty(NameText.Text) ||
               string.IsNullOrEmpty(PriceText.Text) ||
               string.IsNullOrEmpty(DescriptionText.Text) || CheckPrice(PriceText.Text)) return;


        if (CheckPrice(PriceText.Text))
        {
            return;
        }

        if (ItemsContextData.selectedItem != null)
        {
            var idItems = ItemsContextData.selectedItem.IdItem;
            var thisItems = App.DbContext.Items.FirstOrDefault(x => x.IdItem == idItems);

            if (thisItems == null) return;

            thisItems.Name = NameText.Text;
            thisItems.Price = PriceText.Text;
            thisItems.Description = DescriptionText.Text;

            //if (string.IsNullOrEmpty(NameText.Text) ||
            //     string.IsNullOrEmpty(PriceText.Text) ||
            //     string.IsNullOrEmpty(DescriptionText.Text) || CheckPrice(PriceText.Text)) return;

        }
        else
        {
            //if (string.IsNullOrEmpty(NameText.Text) ||
            //       string.IsNullOrEmpty(PriceText.Text) ||
            //       string.IsNullOrEmpty(DescriptionText.Text) || CheckPrice(PriceText.Text)) return;

            var newItem = new Item()
            {
                Name = NameText.Text,
                Price = PriceText.Text,
                Description = DescriptionText.Text,
            };
            App.DbContext.Items.Add(newItem);
        }
        App.DbContext.SaveChanges();
        this.Close();
    }
}