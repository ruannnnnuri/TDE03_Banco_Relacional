using Banco_Relacional.ModelViews;
using Banco_Relacional.Models;
using System.Collections.ObjectModel;

namespace Banco_Relacional.Views;

public partial class ClienteView : ContentPage
{
	private readonly ClienteService _viewModel;
	ObservableCollection<Cliente> _listaClientes = new ObservableCollection<Cliente>();
	public ClienteView()
	{
		InitializeComponent();
		_viewModel = new ClienteService();
		BindingContext = _viewModel;

        lvListaClientes.ItemsSource = _listaClientes;
    }

	protected override async void OnAppearing()
    {
        base.OnAppearing();

		try
		{
            _listaClientes.Clear();
            List<Cliente> aux = await _viewModel.GetAllClientesAsync();
            aux.ForEach(i => _listaClientes.Add(i));
        }
		catch (Exception ex)
		{
			await DisplayAlertAsync("Erro", $"{ex.Message}", "OK");
			return;
		}
    }

    private async void btCadastrarCliente_Clicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(txNome.Text) || string.IsNullOrWhiteSpace(txRG.Text) || string.IsNullOrWhiteSpace(txTelefone.Text))
        {
            await DisplayAlertAsync("Erro", "Preencha todos os campos.", "OK");
            return;
        }

		Cliente cliente = new Cliente
		{
			Nome = txNome.Text,
			RG = txRG.Text,
			Telefone = txTelefone.Text
		};

		await _viewModel.InsertCLienteAsync(cliente).ContinueWith(async t =>
        {
            if (t.IsFaulted)
            {
                await DisplayAlertAsync("Erro", $"Erro ao cadastrar cliente!", "OK");
            }
            else
            {
                await DisplayAlertAsync("Sucesso", "Cliente cadastrado com sucesso!", "OK");
            }
        });

        txNome.Text = string.Empty;
        txRG.Text = string.Empty;
        txTelefone.Text = string.Empty;

        refreshView.IsRefreshing = true;
    }

    private async void refreshView_Refreshing(object sender, EventArgs e)
    {
        try
        {
            _listaClientes.Clear();
            List<Cliente> aux = await _viewModel.GetAllClientesAsync();
            aux.ForEach(i => _listaClientes.Add(i));
            lvListaClientes.ItemsSource = _listaClientes;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("ERRO", ex.Message, "OK");
        }

        refreshView.IsRefreshing = false;
    }
}