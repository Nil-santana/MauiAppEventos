namespace MauiAppEventos.Views;

public partial class EventosCadastrados : ContentPage
{

	App propriedadesApp;
	public EventosCadastrados()
	{
		InitializeComponent();

		propriedadesApp = (App)Application.Current;


    }

    private void Button_Clicked(object sender, EventArgs e)
    {
		try
		{
			 
			Navigation.PopAsync();

        } catch (Exception ex)
		{
			DisplayAlert("Ops", ex.Message, "Ok");
		}
    }
}