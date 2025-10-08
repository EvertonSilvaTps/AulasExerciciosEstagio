//Classificação de triângulo

//Peça três lados de um triângulo.

//Verifique se eles formam um triângulo (condição: cada lado<soma dos outros dois).

//Caso formem:

//Se todos os lados forem iguais → Equilátero

//Se dois lados forem iguais → Isósceles

//Se todos diferentes → Escaleno

float Trian1, Trian2, Trian3;

Console.Write("Digite o primeiro lado: ");
Trian1 = float.Parse(Console.ReadLine());

Console.Write("Digite o segundo lado: ");
Trian2 = float.Parse(Console.ReadLine());

Console.Write("Digite o terceiro lado: ");
Trian3 = float.Parse(Console.ReadLine());

if ((Trian1 < (Trian2 + Trian3)) && (Trian2 < (Trian1 + Trian3)) && (Trian3 < (Trian2 + Trian1))){
    if ((Trian1 == Trian2) && (Trian2 == Trian3))
        Console.WriteLine("É um triângulo Equilátero");
    else if ((Trian1 == Trian2) || (Trian1 == Trian3) || (Trian2 == Trian3))
        Console.WriteLine("É um triângulo Isósceles");
    else if ((Trian1 != Trian2) && (Trian2 != Trian3))
        Console.WriteLine("É um triângulo Escaleno");
}
else
    Console.WriteLine("Os lados não formam um triângulo");
Console.ReadKey();