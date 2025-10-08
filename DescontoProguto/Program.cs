//Cálculo de desconto em produto

//Peça o valor de um produto e a forma de pagamento (1 - à vista, 2 - parcelado).

//Se for à vista, aplique 10% de desconto.

//Caso contrário, mantenha o valor original.

using System;

float Valor, FormaPgto;

Console.Write("Digite o valor do produto: ");
Valor = float.Parse(Console.ReadLine());

while (true)
{
    Console.WriteLine("Informe a forma de pagamento:\n[1] À vista\n[2] Parcelado) ");
    FormaPgto = float.Parse(Console.ReadLine());

    if (FormaPgto == 1)
    {
        Console.WriteLine($"Aplicado 10% de desconto. Valor a ser pago: R$ {Valor - (Valor / 10)}");
        break;
    }
    else if (FormaPgto == 2)
    {
        Console.WriteLine($"Valor a ser pago: R$ {Valor}");
        break;
    }
    else
        Console.WriteLine("Por gentileza, escolha uma das opções indicadas");
}
Console.ReadKey();