using System;

class Program
{
    static void Main()
    {

        Func<decimal, decimal> aplicarDescuento = precio =>
        {
            decimal descuento = precio * 0.10m;
            return precio - descuento;
        };

        decimal precioOriginal = 100m;
        decimal precioFinal = aplicarDescuento(precioOriginal);

        Console.WriteLine($"Precio original: ${precioOriginal}");
        Console.WriteLine($"Precio con descuento: ${precioFinal}");
    }
}

