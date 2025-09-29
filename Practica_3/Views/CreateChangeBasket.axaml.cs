using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practica_3.Data;
using Practica_3.Models;
using Practica_3.ViewModels;
using System;
using System.Linq;

namespace Practica_3;

public partial class CreateChangeBasket : Window
{
    public CreateChangeBasket()
    {
        InitializeComponent();

        mycombo.ItemsSource = App.DbContext.Users.ToList();
        mycombo1.ItemsSource = App.DbContext.Items.ToList();

        if (BasketContextData.selectedBasket != null)
        {
            CountText.Text = BasketContextData.selectedBasket.Count.ToString();
            mycombo.SelectedItem = BasketContextData.selectedBasket.User;
            mycombo1.SelectedItem = BasketContextData.selectedBasket.Item;

        }
    }

    private void Button_Click40(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selectedUs = mycombo.SelectedItem as User;
        var selectedIt = mycombo1.SelectedItem as Item;


        if (string.IsNullOrEmpty(CountText.Text) || selectedUs == null || selectedIt == null) // Проверка заполнения полей
        {
            return;
        }


        if (!int.TryParse(CountText.Text, out int count)) // Проверка, что количество - число
        {
            return;
        }

        if (BasketContextData.selectedBasket != null)
        {

            var idBasket = BasketContextData.selectedBasket.IdBasket;  // Редактирование существующей корзины
            var thisBasket = App.DbContext.Baskets.FirstOrDefault(x => x.IdBasket == idBasket);

            if (thisBasket == null) return;

            thisBasket.Count = count.ToString();
            thisBasket.UserId = selectedUs.IdUser;
            thisBasket.ItemId = selectedIt.IdItem;
        }
        else
        {

            var maxId = App.DbContext.Baskets.Any() ? // Создание новой корзины с ручной установкой ID
                App.DbContext.Baskets.Max(x => x.IdBasket) : 0;

            var newBasket = new Basket()
            {
                IdBasket = maxId + 1,
                Count = count.ToString(),
                UserId = selectedUs.IdUser,
                ItemId = selectedIt.IdItem,
            };
            App.DbContext.Baskets.Add(newBasket);
        }

        App.DbContext.SaveChanges();
        this.Close();
    }

}
