
using MauiApp1Hotel.Views;

namespace MauiApp1Hotel
{
	public partial class App : Application
	{
		public App()
		{
			InitializeComponent();

			MainPage = new NavigationPage (new Views.ContratacaoHospedagem());
		}

		protected override Window CreateWindow(IActivationState? activationState)
		{
			var window = base.CreateWindow(activationState);
			window.Width = 500;
			window.Height = 800;

            return window;


        }
    }
	
}
