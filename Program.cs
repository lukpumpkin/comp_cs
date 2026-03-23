int Idade;

Console.Write("digite sua idade ");
int idade = int.Parse(Console.ReadLine());

if(idade > 0 && idade < 12)
    Console.WriteLine("criança");
else if (idade > 13 && idade < 17)
    Console.WriteLine("Adolecente");
else if(idade > 18 && idade < 64)
    Console.WriteLine("Adulto");
else
    Console.WriteLine("Idoso");





Console.WriteLine("Por Favor Digite seu nome");
string nome = (Console.ReadLine());
Console.Write("digite a primeira Nota: ");
double nota1 = double.Parse(Console.ReadLine());
Console.Write("digite a segunda Nota: ");
double nota2 = double.Parse(Console.ReadLine());
Console.Write("digite a terceira Nota: ");
double nota3 = double.Parse(Console.ReadLine());

double media = (nota1 + nota2 + nota3) / 3;

if (media >= 7)
    Console.WriteLine($"Seu nome: {nome}, Sua nota FINAL {media:f2} voce foi APROVADO");
else if(media >= 5 && media < 7)
    Console.WriteLine($"Seu nome: {nome}, Sua nota FINAL {media:f2} voce esta de RECUPERAÇAO");
else
    Console.WriteLine($"Seu nome: {nome}, Sua nota FINAL {media:f2} voce foi REPROVADO");


double Salarioliquido, SalarioBruto;

Console.WriteLine("digite suas horas trabalhadas");
int horasTrabalhadas = int.Parse(Console.ReadLine());
Console.WriteLine("seu valor por horas trabalhadas");
double VAlhorasTrabalhadas = double.Parse(Console.ReadLine());

SalarioBruto = horasTrabalhadas * VAlhorasTrabalhadas;


if(SalarioBruto > 900)
    Salarioliquido = SalarioBruto - (SalarioBruto * 0.08);
else if(SalarioBruto > 900.01 && SalarioBruto < 1500 )
    Salarioliquido = SalarioBruto - (SalarioBruto * 0.09);
else if(SalarioBruto > 1500.01 && SalarioBruto < 2500.00)
    Salarioliquido = SalarioBruto - (SalarioBruto * 0.10);
else
    Salarioliquido = SalarioBruto -  (SalarioBruto * 0.11);


Console.WriteLine($"Seu salario liquido é : {Salarioliquido}");





    




