using System.Globalization;
using Bhaskara = BhaskaraApp.Calculos;

int passed = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception($"Falhou: {name}");
    passed++;
    Console.WriteLine($"OK: {name}");
}
bool Near(double actual, double expected) => Math.Abs(actual - expected) <= Math.Max(1e-12, Math.Abs(expected) * 1e-12);
void Invalid(Action action, string name)
{
    bool rejected = false;
    try { action(); } catch (ArgumentException) { rejected = true; }
    Check(rejected, name);
}

// Executa os mesmos arquivos de cálculo usados pelos aplicativos, sem depender da interface.
foreach (string culture in new[] { "pt-BR", "en-US" })
{
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
    foreach (var reader in new Func<string?, (bool Ok, double Value)>[]
    {
        text => (Bhaskara.TryReadNumber(text, out double v), v)
    })
    {
        Check(reader("-2,5") == (true, -2.5), $"Vírgula e negativo em {culture}");
        Check(reader(" 2.5 ") == (true, 2.5), $"Ponto e espaços em {culture}");
        foreach (string? invalid in new[] { null, "", " ", "abc", "1,2,3", "1.000,5", "NaN", "Infinity", "1e999" })
            Check(!reader(invalid).Ok, $"Entrada inválida rejeitada: '{invalid}' em {culture}");
    }
}

var duas = Bhaskara.Bhaskara(1, -3, 2);
Check(duas.Delta == 1 && Near(duas.X1!.Value, 2) && Near(duas.X2!.Value, 1), "Delta positivo e duas raízes");
var unica = Bhaskara.Bhaskara(1, 2, 1);
Check(unica.Delta == 0 && unica.X1 == -1 && unica.X2 is null, "Delta zero e somente uma raiz");
var nenhuma = Bhaskara.Bhaskara(1, 0, 1);
Check(nenhuma.Delta == -4 && nenhuma.X1 is null && nenhuma.X2 is null, "Delta negativo sem raízes reais");
var negativo = Bhaskara.Bhaskara(-1, 3, -2);
Check(negativo.X1 == 1 && negativo.X2 == 2, "Coeficiente A negativo e sinais da fórmula");
var zero = Bhaskara.Bhaskara(1, 0, 0);
Check(zero.Delta == 0 && zero.X1 == 0 && zero.X2 is null, "B e C iguais a zero");
var constanteZero = Bhaskara.Bhaskara(1, -4, 0);
Check(constanteZero.X1 == 4 && constanteZero.X2 == 0, "C igual a zero");
var decimalResult = Bhaskara.Bhaskara(0.5, -1.5, 1);
Check(decimalResult.X1 == 2 && decimalResult.X2 == 1, "Coeficientes decimais");
var preciso = Bhaskara.Bhaskara(1, 1e8, 1);
Check(Near(preciso.X1!.Value, -1e-8) && Near(preciso.X2!.Value, -1e8), "Raízes de magnitudes diferentes");
Invalid(() => Bhaskara.Bhaskara(0, 2, 1), "A igual a zero");
Invalid(() => Bhaskara.Bhaskara(1, double.PositiveInfinity, 1), "Coeficiente não finito");
Invalid(() => Bhaskara.Bhaskara(1, double.MaxValue, 1), "Delta fora do limite");
Invalid(() => Bhaskara.Bhaskara(1e-200, 0, 1e-200), "Evita classificar delta que sofreu underflow como zero");

Console.WriteLine($"\n{passed} verificações passaram.");
