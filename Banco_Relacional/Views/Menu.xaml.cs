namespace Banco_Relacional.Views;

public partial class Menu : ContentPage
{
    public Menu()
	{
		InitializeComponent();
	}

    private async void btClientes_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ClienteView());
    }

    private async void btProdutos_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProdutoView());
    }

    private async void btVendas_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CompraView());
    }

    private async void btHistorico_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HistoricoView());
    }
}