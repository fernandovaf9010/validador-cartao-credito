using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Digite o número do cartão: ");
        string numero = Console.ReadLine().Replace(" ", "");

        if (!CartaoUtils.LuhnValido(numero))
        {
            Console.WriteLine("Cartão inválido (falhou no Luhn)");
            return;
        }

        string bandeira = CartaoUtils.IdentificarBandeira(numero);

        Console.WriteLine($"Bandeira: {bandeira}");
    }
}