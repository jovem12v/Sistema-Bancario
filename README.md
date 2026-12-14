# Sistema Bancário em C#

Projeto de um sistema bancário desenvolvido em **C#**, utilizando programação orientada a objetos (POO). O objetivo foi praticar a criação e o gerenciamento de contas bancárias, trabalhando com classes, encapsulamento, construtores, métodos e coleções.

## Funcionalidades

- **Criação de contas:** cadastro de novas contas com nome do titular, ID único e saldo inicial.
- **Acesso às contas:** seleção de uma conta por meio do seu ID.
- **Depósitos:** adição de valores ao saldo da conta.
- **Saques:** retirada de valores, com validação de saldo disponível.
- **Consulta de dados:** exibição das informações e do saldo da conta.
- **Transferências:** implementação inicial da lógica de transferência entre contas.
- **Histórico:** registro e consulta das transferências realizadas.

## Estrutura do projeto

O código foi organizado em três arquivos principais:

| Arquivo | Responsabilidade |
|---|---|
| `ContaBancaria.cs` | Representa uma conta bancária e contém seus atributos e operações. |
| `Contas.cs` | Gerencia a coleção de contas cadastradas. |
| `Program.cs` | Contém o menu principal e a interação com o usuário. |

## Conceitos praticados

- Programação Orientada a Objetos (POO).
- Classes e objetos.
- Encapsulamento.
- Construtores.
- Métodos e atributos.
- Modificadores de acesso (`private`).
- Listas genéricas (`List<T>`).
- Estruturas de repetição e condicionais.
- Manipulação de objetos e referências.

## Tecnologias utilizadas

- C#
- .NET
- Visual Studio
- Git e GitHub

## Observações

Este projeto foi desenvolvido com fins educacionais, como parte da minha jornada de aprendizado em C# e programação orientada a objetos.

Os dados das contas são armazenados em memória e não são persistidos após o encerramento da aplicação.
