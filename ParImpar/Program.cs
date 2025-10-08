//Verificação de número par ou ímpar

//Leia um número inteiro.

//Use o operador módulo (%) para verificar se o número é par ou ímpar.

//Exiba o resultado na tela.

int N;
Console.Write("Digite um número para saber se ele é Par ou Ímpar: ");
N = int.Parse(Console.ReadLine());

if (N % 2 == 0)
    Console.WriteLine("O número é Par");
else
    Console.WriteLine("O número é Ímpar");
Console.ReadKey();