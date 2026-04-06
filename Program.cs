Console.WriteLine("digite seu salario atual");
double SalarioAtual = Double.Parse(Console.ReadLine());
Console.WriteLine("Agora escolha uma opção: \na \nb \nc ");
char letra = char.Parse(Console.ReadLine());
double NovoSalario = 0;

switch (letra){
    case 'a':
        NovoSalario = SalarioAtual + (SalarioAtual * 0.08);

    break;
    case 'b':
        NovoSalario = SalarioAtual + (SalarioAtual * 0.11);

    break;

    case 'c':
        if(SalarioAtual <= 2000)
        {
            NovoSalario = SalarioAtual + 550;
        } else if (SalarioAtual > 2000)
        {
            NovoSalario = SalarioAtual + 400;
        }
    break;


    default:
        Console.WriteLine("digite um caracter valido");
    break;
}

Console.WriteLine($"Seu Salario agora {NovoSalario}");



double x, y;

Console.WriteLine("digite o valor de x");
x = double.Parse(Console.ReadLine());

if (x <= 1)
{
    Console.WriteLine("y é 1");
    
} else if(1 < x && x <=2){
    Console.WriteLine("y é 2");
    
}else if(2 < x && x <= 3){
    y = Math.Pow(x, 2);
    Console.WriteLine($"valor de y é {y}");
    
}else if(x > 3){
    y = Math.Pow(x, 3);
    Console.WriteLine($"valor de y é {y}");
}





int num1, num2;
double valorFinal;

Console.WriteLine("Digite um valor");
num1 = int.Parse(Console.ReadLine());
Console.WriteLine("Agora digite o segundo valor");
num2 = int.Parse(Console.ReadLine());

Console.WriteLine("digite agora qual operaçao será realizada \n(/) -divisao \n(*) -vezes \n(-) -menos \n(+) -mais ");
char o = char.Parse(Console.ReadLine());

switch (o)
{
    case '/':
        valorFinal = num1 / num2;
        Console.WriteLine($"Resultado {valorFinal}");

    break;

    case '*':
        valorFinal = num1 * num2;
        Console.WriteLine($"Resultado {valorFinal}");

    break;
        


    case '-':
        valorFinal = num1 - num2;
        Console.WriteLine($"Resultado {valorFinal}");


    break;


    case '+':
        valorFinal = num1 + num2;
        Console.WriteLine($"Resultado {valorFinal}");

    break;

    default:
        Console.WriteLine("digite um operador valido");

    break;

}



