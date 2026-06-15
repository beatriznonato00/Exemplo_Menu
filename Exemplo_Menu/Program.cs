int opt = -1;

double saldoConta1 = 0;
double saldoConta2 = 40000.60;

     int contaAtual = 1;

while (opt != 0)
{
    Console.Clear();

    Console.WriteLine("BANCO TRILHAS");
    Console.WriteLine("--------------------");
    Console.WriteLine($"Conta atual: {contaAtual}");
    Console.WriteLine("--------------------");
    Console.WriteLine("1 - SAQUE");
    Console.WriteLine("2 - DEPÓSITO");
    Console.WriteLine("3 - SALDO");
    Console.WriteLine("4 - TROCAR CONTA");
    Console.WriteLine("0 - SAIR");
    Console.Write("Digite a opção: ");

    opt = int.Parse(Console.ReadLine());

    double saldo;

    if (contaAtual == 1)
    {
        saldo = saldoConta1;
    }
    else
    {
        saldo = saldoConta2;
    }

    switch (opt)
    {
        case 1:

            Console.Write("Digite o valor do saque: ");
            double saque = double.Parse(Console.ReadLine());

            if (saque <= saldo)
            {
                saldo -= saque;

                if (contaAtual == 1)
                    saldoConta1 = saldo;
                else
                    saldoConta2 = saldo;

                Console.WriteLine("Saque realizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente!");
            }

            Console.ReadKey();
            break;

        case 2:

            Console.Write("Digite o valor do depósito: ");
            double deposito = double.Parse(Console.ReadLine());

            saldo += deposito;

            if (contaAtual == 1)
                saldoConta1 = saldo;
            else
                saldoConta2 = saldo;

            Console.WriteLine("Depósito realizado com sucesso!");

            Console.ReadKey();
            break;

        case 3:

            Console.WriteLine($"Saldo da conta {contaAtual}: R$ {saldo:F2}");

            Console.ReadKey();
            break;

        case 4:

            if (contaAtual == 1)
            {
                contaAtual = 2;
                Console.WriteLine("Você acessou a Conta 2.");
            }
            else
            {
                contaAtual = 1;
                Console.WriteLine("Você acessou a Conta 1.");
            }

            Console.ReadKey();
            break;

        case 0:

            Console.WriteLine("Obrigado por utilizar nossos serviços!");
            break;
            
        default:

            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            break;
    }
}