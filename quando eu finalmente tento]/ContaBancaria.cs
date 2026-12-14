using System;
using System.Collections.Generic;
using System.Text;

namespace sei_la
{
    class ContaBancaria
    {
        private int contaId;
        private string nome;
        private decimal saldo = 0;
        private List<string> historicoDeTransferencias = new List<string>();
        private int qtdTransferencias = 0;

        public ContaBancaria(string nome, int contaId)
        {
            this.contaId = contaId;
            this.nome = nome;
        }
        public ContaBancaria()
        {
        }
        public void SetSaldo(decimal saldo)
        {
            this.saldo = saldo;
        }
        public decimal GetSaldo()
        {
            return saldo;
        }
        public int GetId()
        {
            return this.contaId;
        }


        public void Depositar(decimal deposito)
        {
            if (deposito > 0)
            {
                saldo += deposito;
                Console.WriteLine("Deposito efetuado com sucesso");
            }
            else
            {
                Console.WriteLine("Deposito invalido");
            }
        }
        public void Sacar(decimal saque)
        {
            if (saldo >= saque && saque > 0)
            {
                saldo -= saque;
                Console.WriteLine("Saque efetuado com sucesso");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente ou valor de saque inválido");
            }
        }
        public void ConsultarSaldo()
        {
            Console.WriteLine($"Saldo disponivel é R${saldo}");
        }
        public void TransferirConta(ContaBancaria destino, decimal valor)
        {
            if (this.saldo >= valor && valor > 0)
            {
                this.saldo -= valor;
                destino.saldo += valor;
                Console.WriteLine("Transferencia concluida");
                historicoDeTransferencias.Add($"A conta de Id {this.contaId} fez uma transferencia de R${valor} para a conta de id {destino.contaId}");
                qtdTransferencias++;
            }
        }
        public void ExibirDados()
        {
            Console.WriteLine("ID: " + contaId);
            Console.WriteLine("Nome: " + nome);
            Console.WriteLine("Saldo: R$" + saldo);
            Console.WriteLine("===================");
        }
        public void ExibirHistorico()
        {
            if (qtdTransferencias > 0)
            {
                Console.WriteLine("Historico de transferencias:");
                foreach (string h in historicoDeTransferencias)
                {
                    Console.WriteLine(h);
                }
            }
            else
            {
                Console.WriteLine("Nenhuma transferencia efetuada");
            }

        }
    }
}
