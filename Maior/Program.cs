//Maior de dois números

//Solicite dois números ao usuário.

//Use uma estrutura if para determinar e exibir qual número é maior, ou se são iguais.

float N1, N2, Maior;

Console.Write("Digite o primeiro número: ");
N1 = float.Parse(Console.ReadLine());

Console.Write("Digite o segundo número: ");
N2 = float.Parse(Console.ReadLine());

if (N1 > N2)
    Console.WriteLine($"O número {N1} é Maior!");
else if (N1 == N2)
    Console.WriteLine("Os números são iguais!");
else
    Console.WriteLine($"O número {N2} é Maior!");
Console.ReadKey();