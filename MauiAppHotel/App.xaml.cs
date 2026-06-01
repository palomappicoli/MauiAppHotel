using MauiAppHotel.Models;

namespace MauiAppHotel;

public partial class App : Application
{
    public List<Quarto> lista_quartos = new()
    {
        new Quarto()
        {
            Descricao = "Quarto Luxo",
            ValorDiariaAdulto = 300.0,
            ValorDiariaCrianca = 250.0
        },
        new Quarto()
        {
            Descricao = "Quarto Standard",
            ValorDiariaAdulto = 350.0,
            ValorDiariaCrianca = 250.0
        },
        new Quarto()
        {
            Descricao = "Quarto Suíte",
            ValorDiariaAdulto = 400.0,
            ValorDiariaCrianca = 350.0
        }
    };

    public App()
    {
        InitializeComponent();

        MainPage = new AppShell();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);

        window.Width = 400;
        window.Height = 600;

        return window;
    }
}
