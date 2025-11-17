using MauiAppEventos.Models;

namespace MauiAppEventos
{
    public partial class App : Application
    {
        public List<Evento> lista_eventos = new List<Evento>
        {
            new Evento()
            {

                custoparticipantes=50.00
            }

        };
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.CadastroEventos());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);
            window.Width = 400;
            window.Height = 600;
            return window;
        }

    } 
}
