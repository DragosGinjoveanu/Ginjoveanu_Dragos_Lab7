using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GinjoveanuDragosLab7.Models;

namespace GinjoveanuDragosLab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }
    
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        slist.ShopID = selectedShop.ID;
        
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
            this.BindingContext)
        {
            BindingContext = new Product()
        });

    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopl = (ShopList)BindingContext;

        if (shopl.ShopID != 0)
        {
            var selectedShop = items.FirstOrDefault(s => s.ID == shopl.ShopID);
            if (selectedShop != null)
            {
                ShopPicker.SelectedItem = selectedShop;
            }
        }

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        if (listView.SelectedItem != null)
        {
            var selectedProduct = listView.SelectedItem as Product;
            var shopList = BindingContext as ShopList;

            if (shopList != null && selectedProduct != null)
            {
            await App.Database.DeleteListProductAsync(shopList.ID, selectedProduct.ID);
                    listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
                    
                    listView.SelectedItem = null;
            }
        }
        else
        {
            await DisplayAlert("Eroare", "Te rog selectează un produs din listă pentru a-l șterge.", "OK");
        }
    }
}