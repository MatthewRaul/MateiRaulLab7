using MateiRaulLab7.Models;

namespace MateiRaulLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        // WINDOWS: fără Geocoding (evităm MapServiceToken)
        var shopLocation = new Location(46.7492379, 23.5745597);
        var myLocation = new Location(46.7731796289, 23.6213886738);

        var distanceKm = myLocation.CalculateDistance(shopLocation, DistanceUnits.Kilometers);

        // TEMP: doar testăm că se calculează distanța (fără notificare încă)
        await DisplayAlert("Distance", $"Distance to shop: {distanceKm:F2} km", "OK");

        var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };
        await Map.OpenAsync(shopLocation, options);
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.DeleteShopAsync(shop);
        await Navigation.PopAsync();
    }

}
