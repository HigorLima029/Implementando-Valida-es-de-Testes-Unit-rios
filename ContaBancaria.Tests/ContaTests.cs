using System;
using Xunit;
using ContaBancaria;

namespace ContaBancaria.Tests
{
    public class ContaTests
    {
        // ---------- Criação da conta ----------

        [Fact]
        public void Deve_Criar_Conta_Com_Titular_E_Saldo_Valido()
        {
            // Arrange & Act
            var conta = new Conta("Maria Silva", 100);

            // Assert
            Assert.Equal("Maria Silva", conta.Titular);
            Assert.Equal(100, conta.Saldo);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Nao_Deve_Criar_Conta_Com_Titular_Invalido(string titularInvalido)
        {
            // Assert
            var excecao = Assert.Throws<ArgumentException>(() => new Conta(titularInvalido, 100));
            Assert.Equal("O titular da conta não pode ser vazio.", excecao.Message);
        }

        [Fact]
        public void Nao_Deve_Criar_Conta_Com_Saldo_Inicial_Negativo()
        {
            Assert.Throws<ArgumentException>(() => new Conta("João Souza", -50));
        }

        // ---------- Depósito ----------

        [Fact]
        public void Deve_Aumentar_Saldo_Ao_Depositar_Valor_Valido()
        {
            var conta = new Conta("Ana Paula", 100);

            conta.Depositar(50);

            Assert.Equal(150, conta.Saldo);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Nao_Deve_Depositar_Valor_Zero_Ou_Negativo(double valorInvalido)
        {
            var conta = new Conta("Carlos Lima", 100);

            Assert.Throws<ArgumentException>(() => conta.Depositar(valorInvalido));
        }

        // ---------- Saque ----------

        [Fact]
        public void Deve_Diminuir_Saldo_Ao_Sacar_Valor_Valido()
        {
            var conta = new Conta("Beatriz Alves", 200);

            conta.Sacar(80);

            Assert.Equal(120, conta.Saldo);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-20)]
        public void Nao_Deve_Sacar_Valor_Zero_Ou_Negativo(double valorInvalido)
        {
            var conta = new Conta("Pedro Costa", 100);

            Assert.Throws<ArgumentException>(() => conta.Sacar(valorInvalido));
        }

        [Fact]
        public void Nao_Deve_Sacar_Valor_Maior_Que_Saldo()
        {
            var conta = new Conta("Julia Ramos", 50);

            var excecao = Assert.Throws<InvalidOperationException>(() => conta.Sacar(100));
            Assert.Equal("Saldo insuficiente para realizar o saque.", excecao.Message);
        }

        // ---------- Transferência ----------

        [Fact]
        public void Deve_Transferir_Valor_Entre_Contas()
        {
            var contaOrigem = new Conta("Rafael Dias", 300);
            var contaDestino = new Conta("Fernanda Melo", 50);

            contaOrigem.Transferir(contaDestino, 100);

            Assert.Equal(200, contaOrigem.Saldo);
            Assert.Equal(150, contaDestino.Saldo);
        }

        [Fact]
        public void Nao_Deve_Transferir_Para_Conta_Nula()
        {
            var contaOrigem = new Conta("Rafael Dias", 300);

            Assert.Throws<ArgumentNullException>(() => contaOrigem.Transferir(null, 100));
        }

        [Fact]
        public void Nao_Deve_Transferir_Valor_Maior_Que_Saldo_Disponivel()
        {
            var contaOrigem = new Conta("Rafael Dias", 50);
            var contaDestino = new Conta("Fernanda Melo", 0);

            Assert.Throws<InvalidOperationException>(() => contaOrigem.Transferir(contaDestino, 100));

            // Garante que nenhuma conta foi alterada em caso de falha
            Assert.Equal(50, contaOrigem.Saldo);
            Assert.Equal(0, contaDestino.Saldo);
        }
    }
}
