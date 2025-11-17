using MauiAppEventos.Models;

namespace MauiAppEventos.Views;

public partial class CadastroEventos : ContentPage
{
	App propriedadesApp;
	public CadastroEventos()
	{
		InitializeComponent();

		
		

	}


    private async void Button_Clicked(object sender,EventArgs e)
    {
		try
		{
			Evento h = new Evento
			{

				custoparticipantes = Participantes.
				Qntparticipantes.convert
			};

			await Navigation.PushAsync(new EventosCadastrados()
			{

				BindingContext = h
			});

        }
        catch (Exception ex)
		{
			await DisplayAlert("Ops", ex.Message, "OK");
        }

    }
}