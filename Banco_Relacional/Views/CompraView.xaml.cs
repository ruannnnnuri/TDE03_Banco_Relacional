using Banco_Relacional.Models;
using Banco_Relacional.ModelViews;
using System.Collections.ObjectModel;
using System.Diagnostics;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace Banco_Relacional.Views;

public partial class CompraView : ContentPage
{
    private readonly CompraService _viewModel;
    private readonly ProdutoService _produtoService;
    private Cliente? clienteCompra;
    private Compra? _compra;
    private List<ItemCompra> _itensCompra = new List<ItemCompra>();

    ObservableCollection<ItemCompra> listaItens = new ObservableCollection<ItemCompra>();
    public CompraView()
	{
		InitializeComponent();
        _viewModel = new CompraService();
        _produtoService = new ProdutoService();
        BindingContext = _viewModel;
        lvListaItens.ItemsSource = _itensCompra;
    }

    public void ClienteSelecionado(Cliente cliente)
    {
        clienteCompra = cliente;
        txCliente.Text = cliente.Nome;
    }

    public void ProdutoSelecionado(Produto produto, int quantidade)
    {
        _itensCompra.Add(new ItemCompra
        {
            ProdutoId = produto.Id,
            Produto = produto,
            Quantidade = quantidade,
            ValorParcial = produto.Preco * quantidade
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        refreshView.IsRefreshing = true;
    }

    private async void btSelecionarCliente_Clicked(object sender, EventArgs e)
    {
        try
        {
            var selecaoPage = new SelecClienteView(this);
            await Navigation.PushAsync(selecaoPage);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("ERRO", ex.Message, "OK");
        }
    }

    private async void btAddProduto_Clicked(object sender, EventArgs e)
    {
        try
        {
            var selecaoPage = new SelecProdutoView(this);
            await Navigation.PushAsync(selecaoPage);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("ERRO", ex.Message, "OK");
        }
    }
    private async void refreshView_Refreshing(object sender, EventArgs e)
    {
        try
        {
            listaItens.Clear();
            _itensCompra.ForEach(i => listaItens.Add(i));
            lvListaItens.ItemsSource = listaItens;
            txValorTotal.Text = ($"Valor Total: R${_itensCompra.Sum(i => i.ValorParcial):F2}");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("ERRO", ex.Message, "OK");
        }

        refreshView.IsRefreshing = false;
    }

    private async void btFinalizarCompra_Clicked(object sender, EventArgs e)
    {
        if (clienteCompra == null)
        {
            await DisplayAlertAsync("Erro", "Selecione um cliente antes de finalizar a compra.", "OK");
            return;
        }
        if (_itensCompra.Count == 0)
        {
            await DisplayAlertAsync("Erro", "Adicione pelo menos um produto antes de finalizar a compra.", "OK");
            return;
        }

        try
        {
            foreach (var item in _itensCompra)
            {
                var produto = await _produtoService.GetProdutoByIdAsync(item.ProdutoId);

                if (produto == null)
                {
                    await DisplayAlertAsync("Erro", $"Produto {item.ProdutoId} não encontrado.", "OK");
                    return;
                }
                if (produto.QtdEstoque < item.Quantidade)
                {
                    await DisplayAlertAsync("Estoque insuficiente",
                        $"Produto '{produto.Nome}' tem apenas {produto.QtdEstoque} unidades.",
                        "OK");
                    return;
                }
            }
                _compra = new Compra
            {
                    ClienteId = clienteCompra.Id,
                    Cliente = clienteCompra,
                    Data = DateTime.Now,
                    ItensCompra = _itensCompra,
                    Valor = _itensCompra.Sum(i => i.ValorParcial)
            };
            await _viewModel.InsertCompraAsync(_compra);

            foreach (var item in _itensCompra)
            {
                var produto = await _produtoService.GetProdutoByIdAsync(item.ProdutoId);
                if (produto != null)
                {
                    produto.QtdEstoque -= item.Quantidade;
                    var linhas = await _produtoService.UpdateProdutoAsync(produto);
                }
            }

            await DisplayAlertAsync("Sucesso", "Compra finalizada com sucesso!", "OK");

            _itensCompra.Clear();
            lvListaItens.ItemsSource = null;
            txCliente.Text = string.Empty;
            clienteCompra = null;
            listaItens.Clear();
            txValorTotal.Text = "Valor Total: R$0,00";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
            return;
        }
    }
}