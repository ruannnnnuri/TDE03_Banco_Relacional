using System.Collections.ObjectModel;
using Banco_Relacional.Models;
using Banco_Relacional.ModelViews;

namespace Banco_Relacional.Views;

public partial class ProdutoView : ContentPage
{
    private readonly ProdutoService _viewModel;
    ObservableCollection<Produto> _listaProdutos = new ObservableCollection<Produto>();
    public ProdutoView()
	{
		InitializeComponent();
        _viewModel = new ProdutoService();
        BindingContext = _viewModel;

        lvListaProdutos.ItemsSource = _listaProdutos;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            _listaProdutos.Clear();
            List<Produto> aux = await _viewModel.GetAllProdutosAsync();
            aux.ForEach(i => _listaProdutos.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", $"{ex.Message}", "OK");
            return;
        }
    }

    private async void btCadastrarProduto_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txNome.Text) ||
            string.IsNullOrWhiteSpace(txTipo.Text) ||
            string.IsNullOrWhiteSpace(txPreco.Text) ||
            string.IsNullOrWhiteSpace(txQtd.Text))
        {
            await DisplayAlertAsync("Erro", "Preencha todos os campos.", "OK");
            return;
        }

        Produto produto = new Produto
        {
            Nome = txNome.Text,
            Tipo = txTipo.Text,
            Preco = decimal.Parse(txPreco.Text),
            QtdEstoque = int.Parse(txQtd.Text)
        };

        await _viewModel.InsertProdutoAsync(produto).ContinueWith(async t =>
        {
            if (t.IsFaulted)
            {
                await DisplayAlertAsync("Erro", $"Erro ao cadastrar produto!", "OK");
            }
            else
            {
                await DisplayAlertAsync("Sucesso", "Produto cadastrado com sucesso!", "OK");
            }
        });

        txNome.Text = string.Empty;
        txTipo.Text = string.Empty;
        txPreco.Text = string.Empty;
        txQtd.Text = string.Empty;

        refreshView.IsRefreshing = true;
    }

    private async void refreshView_Refreshing(object sender, EventArgs e)
    {
        try
        {
            _listaProdutos.Clear();
            List<Produto> aux = await _viewModel.GetAllProdutosAsync();
            aux.ForEach(i => _listaProdutos.Add(i));
            lvListaProdutos.ItemsSource = _listaProdutos;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("ERRO", ex.Message, "OK");
        }

        refreshView.IsRefreshing = false;
    }
}