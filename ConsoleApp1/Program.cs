//string Nome;
//Console.WriteLine("Informe seu nome: ");
//Nome = Console.ReadLine();
//Console.WriteLine("Seja bem vindo " + Nome);
//Console.ReadKey();

float N1, N2;
Console.WriteLine("Informe primeiro número:");
N1 = float.Parse(Console.ReadLine());
Console.WriteLine("Informe o segundo número:");
N2 = float.Parse(Console.ReadLine());

float Subtração = N1 - N2;
float Multiplicação = N1 * N2;
float Divisão  = N1 / N2;

Console.WriteLine($"A soma é = " + (N1 + N2));
Console.WriteLine($"A subtração é = {Subtração}");
Console.WriteLine($"A multiplicação é = {Multiplicação}");

if (N2 == 0)
{
    Console.WriteLine($"A divisão por zero não é permitida");
}
else
    Console.WriteLine($"A divisão é = {Divisão}");