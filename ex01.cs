// Faça um programa que leia o nome do produto e o valor dele, e depois ele vai aplicar um desconto de 10% e no fim mostre o valor original e o valor com desconto
Console.Write("Digite o nome do produto: ");
string produto = Console.ReadLine();
Console.Write("Digite o preço do produto: ");
double preco = double.Parse(Console.ReadLine());
double precoFinal = preco * 0.90;
Console.Write($"O preço do {produto} {preco} com desconto é de {precoFinal:f2}");