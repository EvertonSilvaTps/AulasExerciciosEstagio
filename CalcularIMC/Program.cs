//Cálculo de IMC (Índice de Massa Corporal)

//Peça o peso (kg) e a altura (m) do usuário.

//Calcule o IMC usando a fórmula IMC = peso / altura°  " °>2 " 

//Use condicionais para classificar:

//Abaixo do peso (< 18.5)

//Peso normal (18.5 a 24.9)

//Sobrepeso (25 a 29.9)

//Obesidade (≥ 30)

float Peso, Altura, Imc;

Console.Write("Digite o seu peso (kg): ");
Peso = float.Parse(Console.ReadLine());

Console.Write("Digite a sua altura (m): ");
Altura = float.Parse(Console.ReadLine());  // Entrada de valor com virgula

Imc = Peso / (Altura * Altura);

if (Imc < 18.5)
    Console.WriteLine("Abaixo do peso");
else if (Imc >= 18.50 && Imc <= 24.99)
    Console.WriteLine("Peso normal");
else if (Imc >= 25 && Imc <= 29.99)
    Console.WriteLine("Sobrepeso");
else
    Console.WriteLine("Obesidade");
Console.ReadKey();