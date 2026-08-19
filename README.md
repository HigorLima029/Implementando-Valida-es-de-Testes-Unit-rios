# Implementando Validações de Testes Unitários com C#

Projeto de exemplo criado para o desafio da trilha .NET (DIO) sobre Testes Unitários.

## Estrutura

- **ContaBancaria/** — biblioteca de classes com a regra de negócio (`Conta.cs`), contendo validações de:
  - Criação de conta (titular obrigatório, saldo inicial não pode ser negativo)
  - Depósito (valor deve ser maior que zero)
  - Saque (valor deve ser maior que zero e não pode exceder o saldo)
  - Transferência entre contas
- **ContaBancaria.Tests/** — projeto de testes unitários em **xUnit** (`ContaTests.cs`), cobrindo casos de sucesso e de falha (exceções) para cada regra acima.

## Como executar

Pré-requisito: [.NET SDK 8.0](https://dotnet.microsoft.com/download) instalado.

```bash
# Restaurar dependências
dotnet restore

# Rodar todos os testes
dotnet test
```

## Conceitos de xUnit demonstrados

- `[Fact]` — testes de um único cenário fixo.
- `[Theory]` + `[InlineData]` — testes parametrizados (mesmo teste rodando com vários valores de entrada).
- `Assert.Equal` — valida igualdade de valores (saldo esperado).
- `Assert.Throws<TException>` — valida que uma exceção específica é lançada em cenários inválidos.
- Padrão **AAA** (Arrange, Act, Assert) nos métodos de teste.

## Publicando no GitHub

```bash
git init
git add .
git commit -m "Implementando validações de testes unitários com C#"
git branch -M main
git remote add origin <URL_DO_SEU_REPOSITORIO>
git push -u origin main
```
