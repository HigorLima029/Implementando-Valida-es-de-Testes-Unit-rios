using System;

namespace ContaBancaria
{
    public class Conta
    {
        public string Titular { get; private set; }
        public double Saldo { get; private set; }

        public Conta(string titular, double saldoInicial = 0)
        {
            if (string.IsNullOrWhiteSpace(titular))
                throw new ArgumentException("O titular da conta não pode ser vazio.");

            if (saldoInicial < 0)
                throw new ArgumentException("O saldo inicial não pode ser negativo.");

            Titular = titular;
            Saldo = saldoInicial;
        }

        public void Depositar(double valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do depósito deve ser maior que zero.");

            Saldo += valor;
        }

        public void Sacar(double valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do saque deve ser maior que zero.");

            if (valor > Saldo)
                throw new InvalidOperationException("Saldo insuficiente para realizar o saque.");

            Saldo -= valor;
        }

        public void Transferir(Conta contaDestino, double valor)
        {
            if (contaDestino == null)
                throw new ArgumentNullException(nameof(contaDestino), "A conta de destino não pode ser nula.");

            Sacar(valor);
            contaDestino.Depositar(valor);
        }
    }
}
