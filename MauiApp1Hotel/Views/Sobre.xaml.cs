namespace MauiApp1Hotel.Views;

public partial class Sobre : ContentPage
{
	public Sobre()
	{
		InitializeComponent();
	}

    public async void Button_Clicked_1(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

}