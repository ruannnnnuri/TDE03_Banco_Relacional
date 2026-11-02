using Banco_Relacional.Models;
using Banco_Relacional.ModelViews;

namespace Banco_Relacional.Views;

public partial class SelecClienteView : ContentPage
{
    private readonly CompraView _paginaAnterior;
    private readonly ClienteService _clienteService;
    private List<Cliente> _listaClientes = new List<Cliente>();
    public SelecClienteView(CompraView paginaAnterior)
	{
		InitializeComponent();
		_paginaAnterior = paginaAnterior;
        _clienteService = new ClienteService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _listaClientes = await _clienteService.GetAllClientesAsync();
        svListaClientes.ItemsSource = _listaClientes;
    }

    private async void btSelecionarCliente_Clicked(object sender, EventArgs e)
    {
        if (svListaClientes.SelectedItem == null)
        {
            await DisplayAlertAsync("Erro", "Selecione um cliente.", "OK");
            return;
        }
        Cliente cliente = (Cliente)svListaClientes.SelectedItem;
		_paginaAnterior.ClienteSelecionado(cliente);
		await Navigation.PopAsync();
    }
}