using System.Globalization;

namespace BhaskaraApp;

public partial class MainPage : ContentPage
{
    private static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-BR");

    public MainPage() => InitializeComponent();

    private void OnCalculateClicked(object? sender, EventArgs e)
    {
        ResultCard.IsVisible = ErrorLabel.IsVisible = false;
        Root1Label.IsVisible = Root2Label.IsVisible = false;
        Entry[] campos = [AEntry, BEntry, CEntry];
        string[] nomes = ["A", "B", "C"];
        double[] valores = new double[3];

        for (int i = 0; i < campos.Length; i++)
        {
            if (!Calculos.TryReadNumber(campos[i].Text, out valores[i]))
            {
                ShowError($"Preencha {nomes[i]} com um número válido. Exemplo: -2,5.", campos[i]);
                return;
            }
        }

        try
        {
            var resultado = Calculos.Bhaskara(valores[0], valores[1], valores[2]);
            DeltaLabel.Text = $"Δ = {Format(resultado.Delta)}";
            if (resultado.Delta < 0)
            {
                CaseLabel.Text = "A equação não possui raízes reais";
            }
            else if (resultado.Delta == 0)
            {
                CaseLabel.Text = "Uma raiz real (delta igual a zero).";
                Root1Label.Text = $"x = {Format(resultado.X1!.Value)}";
                Root1Label.IsVisible = true;
            }
            else
            {
                CaseLabel.Text = "Duas raízes reais distintas.";
                Root1Label.Text = $"X1 = {Format(resultado.X1!.Value)}";
                Root2Label.Text = $"X2 = {Format(resultado.X2!.Value)}";
                Root1Label.IsVisible = Root2Label.IsVisible = true;
            }

            ResultCard.IsVisible = true;
            foreach (var campo in campos) campo.Unfocus();
            SemanticScreenReader.Default.Announce($"{DeltaLabel.Text}. {CaseLabel.Text}");
        }
        catch (ArgumentException error)
        {
            ShowError(error.Message, AEntry);
        }
    }

    private void ShowError(string message, Entry field)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
        field.Focus();
        SemanticScreenReader.Default.Announce(message);
    }

    private static string Format(double value) => (value == 0 ? 0 : value).ToString("G10", Portugues);

    private void OnInputChanged(object? sender, TextChangedEventArgs e)
    {
        if (ResultCard is not null) ResultCard.IsVisible = false;
        if (ErrorLabel is not null) ErrorLabel.IsVisible = false;
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        AEntry.Text = BEntry.Text = CEntry.Text = string.Empty;
        ResultCard.IsVisible = ErrorLabel.IsVisible = false;
        Root1Label.IsVisible = Root2Label.IsVisible = false;
        DeltaLabel.Text = CaseLabel.Text = Root1Label.Text = Root2Label.Text = string.Empty;
        AEntry.Focus();
    }

    private void OnACompleted(object? sender, EventArgs e) => BEntry.Focus();
    private void OnBCompleted(object? sender, EventArgs e) => CEntry.Focus();
}
