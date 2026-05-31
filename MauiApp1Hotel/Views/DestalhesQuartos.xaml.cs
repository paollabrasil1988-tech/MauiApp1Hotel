using MauiApp1Hotel.Models;

namespace MauiApp1Hotel.Views;

public partial class DestalhesQuartos : ContentPage
{
    public DestalhesQuartos()
    {
        InitializeComponent();
    }

    private async void BtnVoltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}