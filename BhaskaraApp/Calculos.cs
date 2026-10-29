using System.Globalization;

namespace BhaskaraApp;

public readonly record struct ResultadoBhaskara(double Delta, double? X1, double? X2);

public static class Calculos
{
    public static bool TryReadNumber(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text) || (text.Contains(',') && text.Contains('.')))
            return false;
        return double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out value) && double.IsFinite(value);
    }

    public static ResultadoBhaskara Bhaskara(double a, double b, double c)
    {
        if (!double.IsFinite(a) || !double.IsFinite(b) || !double.IsFinite(c))
            throw new ArgumentException("Use apenas números finitos nos coeficientes.");
        if (a == 0)
            throw new ArgumentException("A deve ser diferente de zero em uma equação do segundo grau.");

        double quadradoB = b * b;
        double quatroAC = 4 * a * c;
        if ((b != 0 && quadradoB == 0) || (a != 0 && c != 0 && quatroAC == 0))
            throw new ArgumentException("Os coeficientes são pequenos demais para este cálculo. Use outra escala.");
        double delta = quadradoB - quatroAC;
        if (!double.IsFinite(delta))
            throw new ArgumentException("Os coeficientes são grandes demais. Use valores menores.");

        if (delta < 0)
            return new(delta, null, null);

        // Divide antes de multiplicar para não estourar 2*a desnecessariamente.
        if (delta == 0)
        {
            double raiz = -0.5 * (b / a);
            if (!double.IsFinite(raiz))
                throw new ArgumentException("O resultado excede o limite numérico. Use outros valores.");
            return new(delta, raiz, null);
        }

        double sqrtDelta = Math.Sqrt(delta);
        // Forma equivalente à fórmula de Bhaskara que reduz perda de precisão
        // quando -b e sqrt(delta) têm valores quase iguais.
        double q = -0.5 * b - 0.5 * Math.CopySign(sqrtDelta, b);
        double primeira = q / a;
        double segunda = c / q;
        if (!double.IsFinite(primeira) || !double.IsFinite(segunda))
            throw new ArgumentException("O resultado excede o limite numérico. Use outros valores.");

        // X1 corresponde ao sinal + da fórmula, X2 ao sinal -.
        return b < 0 ? new(delta, primeira, segunda) : new(delta, segunda, primeira);
    }
}
