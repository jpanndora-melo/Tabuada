int n = 1;
int numeroDigitado;

Console.WriteLine("---Tabuada---");

Console.Write("Digite um número: ");
numeroDigitado = Convert.ToInt32(Console.ReadLine());

while (n <= 10)
{
    Console.WriteLine($"{numeroDigitado} x {n} = {numeroDigitado * n} ");
    n = n + 1;
}