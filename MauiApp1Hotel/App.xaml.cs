
using MauiApp1Hotel.Models;
using MauiApp1Hotel.Views;

namespace MauiApp1Hotel
{
	public partial class App : Application
	{
        public List<Quarto> lista_quartos = new List<Quarto>
        {
            new Quarto()
            {
                Descricao = "Suíte Master com Varanda",
                ValorDiariaAdulto = 110.0,
                ValorDiariaCriaca = 55.0
            },

            new Quarto()
            {
                Descricao = "Suíte Master",
                ValorDiariaAdulto = 80.0,
                ValorDiariaCriaca = 40.0
            },

            new Quarto()
            {
                Descricao = "Suíte Super Luxo",
                ValorDiariaAdulto = 50.0,
                ValorDiariaCriaca = 25.0
            },

            new Quarto()
            {
                Descricao = "Suíte Standard",
                ValorDiariaAdulto = 25.0,
                ValorDiariaCriaca = 12.0
            }
        };
		


		public App()
		{
			InitializeComponent();

            MainPage = new NavigationPage(new ContratacaoHospedagem());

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
