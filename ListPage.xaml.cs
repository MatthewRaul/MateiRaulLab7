using MateiRaulLab7.Models;
using System.Linq;

namespace MateiRaulLab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var shopl = (ShopList)BindingContext;

        // Încarcă magazinele în Picker
        var shops = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)shops;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        // Selectează magazinul salvat anterior (dacă există)
        if (shopl.ShopID != 0)
        {
            var selectedShop = shops.FirstOrDefault(s => s.ID == shopl.ShopID);
            if (selectedShop != null)
                ShopPicker.SelectedItem = selectedShop;
        }

        // Încarcă produsele asociate listei (dacă există)
        if (shopl.ID != 0)
        {
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        }
        else
        {
            listView.ItemsSource = null; // Listă nouă, fără produse încă
        }
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;

        var selectedShop = ShopPicker.SelectedItem as Shop;
        if (selectedShop != null)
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

    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        var shopl = (ShopList)BindingContext;

        if (shopl.ID == 0)
            return; // lista nu e salvată încă

        if (listView.SelectedItem == null)
            return;

        var product = (Product)listView.SelectedItem;

        await App.Database.DeleteListProductAsync(shopl.ID, product.ID);

        // refresh listă produse
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
        listView.SelectedItem = null;
    }


    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)BindingContext)
        {
            BindingContext = new Product()
        });
    }
}
