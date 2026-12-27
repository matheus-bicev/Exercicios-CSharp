// Faça um programa que leia o nome do aluno e leia as noats dos 4 bimestre que tem, e depois fazer a média desse aluno, e por fim mostra na saida o nome do aluno e a média que ele ficou.
Console.Write("Digite o nome do aluno: ");
string nomeAluno = Console.ReadLine();
Console.Write("Digite a nota do 1 bimestre: ");
double nota1Bimestre = double.Parse(Console.ReadLine());
Console.Write("Digite a nota do 2 bimestre: ");
double nota2Bimestre = double.Parse(Console.ReadLine());
Console.Write("Digite a nota do 3 bimestre: ");
double nota3Bimestre = double.Parse(Console.ReadLine());
Console.Write("Digite a nota do 4 bimestre: ");
double nota4Bimestre = double.Parse(Console.ReadLine());
double media = (nota1Bimestre + nota2Bimestre + nota3Bimestre + nota4Bimestre) / 4;
Console.Write($"O aluno {nomeAluno} da turma do 3 ANO A teve a média de {media:F2}");