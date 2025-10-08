//Cálculo de média e aprovação

//Peça ao usuário para digitar três notas.

//Calcule a média aritmética.

//Se a média for maior ou igual a 7, exiba "Aprovado"; caso contrário, exiba "Reprovado".

float Nota1, Nota2, Nota3, Media;

Console.Write("Digite a primeira nota: ");
Nota1 = float.Parse(Console.ReadLine());

Console.Write("Digite a segunda nota: ");
Nota2 = float.Parse(Console.ReadLine());

Console.Write("Digite a terceira nota: ");
Nota3 = float.Parse(Console.ReadLine());

Media = (Nota1 + Nota2 + Nota3) / 3;

Console.WriteLine($"Sua média é: {Media}");

if (Media >= 7)
    Console.WriteLine($"Aprovado");
else
    Console.WriteLine($"Reprovado");
Console.ReadKey();