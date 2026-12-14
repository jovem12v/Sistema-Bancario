using System;
using System.Collections.Generic;
using System.Text;

namespace sei_la
{
    class Contas
    {
        private List<ContaBancaria> contasLista = new List<ContaBancaria>();
        public void CriarConta(string nome, int Id, double saldo)
        {
            ContaBancaria conta = new ContaBancaria(nome, Id);
            conta.SetSaldo(saldo);
            contasLista.Add(conta);
        }
        public List<ContaBancaria> GetContasLista()
        {
            return contasLista;
        }
    }
}
