using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("========== PARTE II - BÚSQUEDA BINARIA ==========\n");

        // Ejercicio 1

        int[] notas = { 50, 55, 60, 65, 70, 75, 80, 85, 90, 95, 100 };

        Console.Write("Ejercicio 1 - Ingrese la nota que desea buscar: ");
        int notaBuscada = int.Parse(Console.ReadLine());

        int izquierda = 0;
        int derecha = notas.Length - 1;
        bool encontrada = false;

        while (izquierda <= derecha)
        {
            int medio = (izquierda + derecha) / 2;

            if (notas[medio] == notaBuscada)
            {
                Console.WriteLine("Nota encontrada en la posición " + medio);
                encontrada = true;
                break;
            }
            else if (notaBuscada < notas[medio])
            {
                derecha = medio - 1;
            }
            else
            {
                izquierda = medio + 1;
            }
        }

        if (!encontrada)
            Console.WriteLine("La nota no existe.");

        Console.WriteLine();

        // Ejercicio 2

        int[] codigosDescuento =
        {
            1001, 1010, 1025, 1030, 1050,
            1100, 1200, 1300, 1500
        };

        Console.Write("Ejercicio 2 - Ingrese el código de descuento: ");
        int codigo = int.Parse(Console.ReadLine());

        izquierda = 0;
        derecha = codigosDescuento.Length - 1;
        bool valido = false;

        while (izquierda <= derecha)
        {
            int medio = (izquierda + derecha) / 2;

            if (codigosDescuento[medio] == codigo)
            {
                valido = true;
                break;
            }
            else if (codigo < codigosDescuento[medio])
            {
                derecha = medio - 1;
            }
            else
            {
                izquierda = medio + 1;
            }
        }

        if (valido)
            Console.WriteLine("Código válido.");
        else
            Console.WriteLine("Código inválido.");
    }
}
