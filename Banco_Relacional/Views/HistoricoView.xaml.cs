using Banco_Relacional.Models;
using Banco_Relacional.ModelViews;
using System.Diagnostics;

namespace Banco_Relacional.Views;

public partial class HistoricoView : ContentPage
{
    private readonly CompraService _compraService;

    public HistoricoView()
    {
        InitializeComponent();
        _compraService = new CompraService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var compras = await _compraService.GetAllComprasAsync();
            lvListaCompras.ItemsSource = compras
                .OrderByDescending(c => c.Data)
                .ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro ao carregar histórico", ex.ToString(), "OK");
        }
    }
}