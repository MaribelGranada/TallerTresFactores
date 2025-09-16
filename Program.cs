using Models;

class Program
{
    static void Main()
    {
        // Primer número
        Console.Write("Ingrese el primer número a descomponer: ");
        int n1 = int.Parse(Console.ReadLine()!);

        NumberDecomposer decomposer1 = new PrimeFactorDecomposer(n1);
        decomposer1.Decompose();
        decomposer1.PrintDecomposition();

        Console.WriteLine(); // Línea en blanco

        // Segundo número
        Console.Write("Ingrese el segundo número a descomponer: ");
        int n2 = int.Parse(Console.ReadLine()!);

        NumberDecomposer decomposer2 = new PrimeFactorDecomposer(n2);
        decomposer2.Decompose();
        decomposer2.PrintDecomposition();
    }
}
