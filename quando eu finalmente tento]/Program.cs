using sei_la;
using System;
class Program
{
    static void Main(string[] args)
    {
        int op1 = 0, op2 = 0, idDigitado;
        bool foi = false, foi2 = false, idexistente = false;
        Contas conta = new Contas();
        ContaBancaria contaEscolhida = new ContaBancaria();
        conta.CriarConta("Joao", 123, 1000);
        conta.CriarConta("Marcio", 12345, 2000);
        conta.CriarConta("Cleiton", 54321, 750);
        while (op2 != 3)
        {
            Console.WriteLine("Digite o que deseja fazer:");
            Console.WriteLine("    1-Logar em uma conta");
            Console.WriteLine("    2-Criar uma conta");
            Console.WriteLine("    3-Sair");
            op2 = int.Parse(Console.ReadLine());
            if (op2 == 3)
            {
                Console.WriteLine("Programa encerrando");
                op2 = 3;
            }
            if (op2 == 2)
            {
                string nome;
                int id;
                double saldo;
                Console.WriteLine("Digite o nome do titular da conta");
                nome = Console.ReadLine();
                Console.WriteLine("Digite o id da conta");
                id = int.Parse(Console.ReadLine());
                foreach (ContaBancaria c in conta.GetContasLista())
                {
                    if (c.GetId() == id)
                    {
                        Console.WriteLine("Id ja existente, tente outro");
                        Console.WriteLine("Voltando para pagina inicial");
                        Console.WriteLine();
                        idexistente = true;
                        break;
                    }
                }
                if(idexistente == false)
                {
                    Console.WriteLine("Digite o saldo inicial da conta");
                    saldo = double.Parse(Console.ReadLine());
                    if(saldo > 0) { 
                        conta.CriarConta(nome, id, saldo);
                        Console.WriteLine("Conta criada com sucesso!!");
                    }
                    else
                    {
                        Console.WriteLine("Saldo inicial não pode ser negativo");
                        Console.WriteLine("Voltando para pagina inicial");
                        Console.WriteLine();
                    }
                }
            }
            if (op2 == 1)
            {
                Console.WriteLine("Digite a conta que deseja logar");

                foreach (ContaBancaria c in conta.GetContasLista())
                {
                    c.ExibirDados();
                }
                Console.WriteLine("Digite o Id da conta escolhida");
                idDigitado = int.Parse(Console.ReadLine());
                foreach (ContaBancaria c in conta.GetContasLista())
                {
                    if (c.GetId() == idDigitado)
                    {
                        contaEscolhida = c;
                        Console.WriteLine("CONTA LOGADA COM SUCESSO!!");
                        op1 = 0;
                        foi2 = true;
                        break;
                    }
                    else
                    {
                        foi2 = false;
                    }
                }
                if (foi2 == false)
                {
                    Console.WriteLine();
                    Console.WriteLine("Conta inexistente");
                    Console.WriteLine("Voltando para pagina inicial");
                    Console.WriteLine();
                    op1 = 6;
                }
                while (op1 != 6)
                {
                    Console.WriteLine("Digite o que deseja fazer:");
                    Console.WriteLine("    1-Depositar");
                    Console.WriteLine("    2-Sacar");
                    Console.WriteLine("    3-Consultar dados da conta");
                    Console.WriteLine("    4-Efetuar uma trasnferencia");
                    Console.WriteLine("    5-Consultar historico de transferencias");
                    Console.WriteLine("    6-Sair");
                    op1 = int.Parse(Console.ReadLine());
                    if (op1 == 1)
                    {
                        Console.WriteLine("Digite o valor que deseja depositar");
                        contaEscolhida.Depositar(int.Parse(Console.ReadLine()));
                        Console.WriteLine("Agora o saldo disponivel na conta é " + contaEscolhida.GetSaldo());
                    }
                    if (op1 == 2)
                    {
                        Console.WriteLine("Digite o valor que deseja sacar");
                        contaEscolhida.Sacar(int.Parse(Console.ReadLine()));
                        Console.WriteLine("Agora o saldo disponivel na conta é " + contaEscolhida.GetSaldo());
                        Console.WriteLine("======================");                    
                    }
                    if (op1 == 3)
                    {
                        contaEscolhida.ExibirDados();
                        Console.WriteLine("======================");
                    }
                    if (op1 == 4)
                    {
                        foi = false;
                        int contafimid;
                        double valorTrans;
                        Console.WriteLine("Digite o id da conta que deseja fazer a transferencia");
                        contafimid = int.Parse(Console.ReadLine());
                        foreach (ContaBancaria c in conta.GetContasLista())
                        {
                            if (contafimid == c.GetId())
                            {
                                Console.WriteLine("Digte o valor da transferencia ");
                                valorTrans = double.Parse(Console.ReadLine());
                                if (valorTrans <= contaEscolhida.GetSaldo() && valorTrans > 0)
                                {
                                    contaEscolhida.TransferirConta(contaEscolhida, valorTrans);
                                    Console.WriteLine("======================");
                                }
                                else
                                {
                                    Console.WriteLine("Saldo insuficiente para transferencia");
                                    Console.WriteLine("======================");
                                }
                                foi = true;
                                break;
                            }
                        }
                        if(foi == false)
                        {
                            Console.WriteLine("Conta não encontrada");
                        }
                    }
                    if (op1 == 5)
                    {
                        Console.WriteLine("Historico de transferencias da conta de id " + contaEscolhida.GetId());
                        contaEscolhida.ExibirHistorico();
                    }
                }
            }
        }
    }
}