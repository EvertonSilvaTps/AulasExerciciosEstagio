//Verificação de múltiplos

//Leia dois números inteiros.

//Verifique se um número é múltiplo do outro usando o operador %.

//Exiba uma mensagem apropriada.

int N1, N2;

Console.Write("Digite o primeiro número: ");
N1 = int.Parse(Console.ReadLine());

Console.Write("Digite o segundo número: ");
N2 = int.Parse(Console.ReadLine());

if (N1 % N2 == 0)
    Console.WriteLine($"Os números {N1} e {N2} são multiplos");
else
    Console.WriteLine($"Os números {N1} e {N2} NÃO são multiplos");
Console.ReadKey();