//Cálculo de média ponderada e conceito

//Solicite três notas e seus respectivos pesos.

//Calcule a média ponderada:

// Média=
//       (nota1×peso1)+(nota2×peso2)+(nota3×peso3)
//                    / (dividido)
//                (peso1+peso2+peso3)

//Classifique:

//A(≥ 9)

//B(≥ 7 e < 9)

//C(≥ 5 e < 7)

//D(< 5)

float Nota1, Nota2, Nota3, Peso1, Peso2, Peso3, Media;

Console.WriteLine("Digite a 1° Nota e Peso:");
Nota1 = float.Parse(Console.ReadLine());
Peso1 = float.Parse(Console.ReadLine());
Console.WriteLine("Digite a 2° Nota e Peso:");
Nota2 = float.Parse(Console.ReadLine());
Peso2 = float.Parse(Console.ReadLine());
Console.WriteLine("Digite a 3° Nota e Peso:");
Nota3 = float.Parse(Console.ReadLine());
Peso3 = float.Parse(Console.ReadLine());

Media = ((Nota1 * Peso1) + (Nota2 * Peso2) + (Nota3 * Peso3)) / (Peso1 + Peso2 + Peso3);


if (Media >= 9)
    Console.WriteLine($"Média = {Media}\nClassificação = A");
else if (Media >= 7 && Media < 9)
    Console.WriteLine($"Média = {Media}\nClassificação = B");
else if (Media >= 5 && Media < 7)
    Console.WriteLine($"Média = {Media}\nClassificação = C");
else
    Console.WriteLine($"Média = {Media}\nClassificação = D");
Console.ReadKey();