# Calculadora

Projeto simples em `.NET Core 3.1` com uma classe de serviço (`CalculadoraService`) para operações básicas:
- Soma
- Subtração
- Multiplicação
- Divisão
- Histórico das últimas operações

Os testes estão no projeto `CalculadoraTests`, usando `xUnit`.

## TDD aplicado no projeto

Este projeto foi construído com a prática de **TDD (Test-Driven Development)**:
1. Criar um teste descrevendo o comportamento esperado.
2. Implementar o mínimo de código para fazer o teste passar.
3. Refatorar mantendo todos os testes verdes.

Com isso, o código fica mais confiável, com comportamento validado por testes automatizados desde o início.