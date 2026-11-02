using Banco_Relacional.Models;
using Banco_Relacional.ModelViews;

namespace Banco_Relacional.Views;

public partial class SelecProdutoView : ContentPage
{
    private CompraView _paginaAnterior;
    private readonly ProdutoService _produtoService;
    private List<Produto> _listaProdutos = new List<Produto>();
    public SelecProdutoView(CompraView paginaAnterior)
    {
        InitializeComponent();
        _paginaAnterior = paginaAnterior;
        txQuantidade.Text = "1";
        _produtoService = new ProdutoService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _listaProdutos = await _produtoService.GetAllProdutosAsync();
        svListaProdutos.ItemsSource = _listaProdutos;
    }

    private async void btSelecionarProduto_Clicked(object sender, EventArgs e)
    {
        if (svListaProdutos.SelectedItem == null)
        {
            await DisplayAlertAsync("Erro", "Selecione um produto.", "OK");
            return;
        }
        if (!int.TryParse(txQuantidade.Text, out int quantidade) || quantidade <= 0)
        {
            await DisplayAlertAsync("Erro", "Digite uma quantidade válida.", "OK");
            return;
        }
        Produto produto = (Produto)svListaProdutos.SelectedItem;
        _paginaAnterior.ProdutoSelecionado(produto, quantidade);
        await Navigation.PopAsync();
    }
}