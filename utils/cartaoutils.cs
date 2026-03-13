using System.Text.RegularExpressions;

public static class CartaoUtils
{
    private static readonly Dictionary<string, Regex> Bandeiras = new()
    {
        { "Visa", new Regex(@"^4(\d{12}|\d{15}|\d{18})$") },

        { "Mastercard", new Regex(@"^(5[1-5]\d{14}|2(2[2-9]\d{12}|[3-6]\d{13}|7([01]\d{12}|20\d{12})))$") },

        { "American Express", new Regex(@"^3[47]\d{13}$") },

        { "Diners Club", new Regex(@"^(30[0-5]\d{11}|3[68]\d{12,14})$") },

        { "Discover", new Regex(@"^(6011\d{12}|64[4-9]\d{13}|65\d{14})$") },

        { "JCB", new Regex(@"^35\d{14}$") },

        { "Hipercard", new Regex(@"^(38\d{11,17}|60\d{11,17})$") }
    };

    public static bool LuhnValido(string numero)
    {
        int soma = 0;
        bool dobrar = false;

        for (int i = numero.Length - 1; i >= 0; i--)
        {
            int digito = numero[i] - '0';

            if (dobrar)
            {
                digito *= 2;
                if (digito > 9)
                    digito -= 9;
            }

            soma += digito;
            dobrar = !dobrar;
        }

        return soma % 10 == 0;
    }

    public static string IdentificarBandeira(string numero)
    {
        foreach (var bandeira in Bandeiras)
        {
            if (bandeira.Value.IsMatch(numero))
                return bandeira.Key;
        }

        return "Bandeira desconhecida";
    }
}