# Desafio de POO .NET - Abstraindo um Celular

Este projeto foi desenvolvido como parte do desafio de Programação Orientada a Objetos (POO) do Bootcamp "Avanade - Back-end com .NET e IA" da DIO.

O objetivo foi construir uma aplicação de console (usando C# e .NET 8) para demonstrar os pilares da POO, especificamente **Herança** e **Polimorfismo**, através da abstração de um celular.

## Tecnologias Utilizadas

* **.NET 8 (C#)**
* **Programação Orientada a Objetos (POO)**
    * **Classe Abstrata (`Celular`):** Usada como "molde" base, definindo propriedades comuns (Numero, Modelo, etc.) e métodos que todas as classes filhas devem ter.
    * **Herança:** As classes `Nokia` e `Iphone` herdam da classe `Celular`, reutilizando os métodos `Ligar()` e `ReceberLigacao()`.
    * **Polimorfismo (Sobrescrita):** A classe `Celular` define um método `public abstract void InstalarAplicativo(string nomeApp)`. As classes filhas (`Nokia` e `Iphone`) são obrigadas a implementar (sobrescrever com `override`) este método, cada uma fornecendo um comportamento especializado (instalando pela "Nokia Store" ou "App Store").

## Funcionalidades Implementadas

O projeto é composto por 3 classes de modelo:

1.  **`Celular` (Abstrata):** A classe "mãe" que define o contrato e o comportamento básico.
2.  **`Nokia` (Concreta):** Herda de `Celular` e implementa `InstalarAplicativo` de forma específica.
3.  **`Iphone` (Concreta):** Herda de `Celular` e implementa `InstalarAplicativo` de forma específica.

O arquivo `Program.cs` serve como script de teste, onde:
1.  Uma instância de `Nokia` é criada e seus métodos são chamados.
2.  Uma instância de `Iphone` é criada e seus métodos são chamados.