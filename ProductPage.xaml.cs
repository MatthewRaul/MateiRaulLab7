using System;
using System.Collections.Generic;
using MateiRaulLab7.Models;

namespace MateiRaulLab7
{
    public partial class ProductPage : ContentPage
    {
        private ShopList _shopList;

        public ProductPage(ShopList slist)
        {
            InitializeComponent();
            _shopList = slist;
        }

        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var product = BindingContext as Product;
            if (product != null)
            {
                await App.Database.SaveProductAsync(product);
                listView.ItemsSource = await App.Database.GetProductsAsync();

                
                BindingContext = new Product();
            }
        }

        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            var product = listView.SelectedItem as Product;
            if (product != null)
            {
                await App.Database.DeleteProductAsync(product);
                listView.ItemsSource = await App.Database.GetProductsAsync();
            }
        }

       

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            listView.ItemsSource = await App.Database.GetProductsAsync();
        }

        async void OnAddButtonClicked(object sender, EventArgs e)
        {
            if (listView.SelectedItem is Product p)
            {
                var lp = new ListProduct
                {
                    ShopListID = _shopList.ID,
                    ProductID = p.ID
                };

                await App.Database.SaveListProductAsync(lp);
                p.ListProducts = new List<ListProduct> { lp };

                await Navigation.PopAsync();
            }
        }
    }
}
