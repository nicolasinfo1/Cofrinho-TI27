# 💰 Cofrinho Digital – Projeto em C# (.NET)

## 📌 Sobre o projeto
Este projeto é uma aplicação de estudo desenvolvida em C# com Windows Forms (.NET), que simula um cofrinho digital.  
O usuário pode depositar valores, sacar dinheiro e visualizar o saldo atual.

O projeto foi desenvolvido seguindo a separação de responsabilidades entre interface (UI) e regras de negócio (Core), como prática de boa arquitetura de software.

## 🧱 Estrutura da Solução
O projeto é dividido em dois projetos dentro da mesma solução:

### 📁 Cofrinho-TI27.Core
Responsável pelas regras de negócio, como depósito, saque e cálculo de taxas.

Contém:
- CofrinhoService.cs  
- ResultadoSaque.cs  

### 📁 Cofrinho-TI27.UI
Responsável pela interface gráfica (Windows Forms), onde o usuário interage com o sistema.

Contém:
- frmCofrinho.cs  
- frmCofrinho.Designer.cs  
- frmCofrinho.resx  

## ⚙️ Funcionalidades
- Depositar valores no cofrinho  
- Sacar valores  
- Exibir saldo  
- Aplicar taxa de 2% para saques acima de R$ 100,00  
- Exibir mensagem informando o valor sacado e a taxa aplicada  
- Validações de valor inválido e saldo insuficiente  

## 🛠️ Tecnologias Utilizadas
- C#  
- .NET  
- Windows Forms  
- Visual Studio  

## 🎯 Objetivo do Projeto
Este projeto foi desenvolvido como atividade prática do curso Técnico em Informática, com o objetivo de treinar:

- Separação de camadas (Core e UI)  
- Boas práticas de organização de código  
- Manipulação de eventos no Windows Forms  
- Lógica de negócios sem dependência da interface  

## 📚 Observações
Projeto de fins educacionais, voltado para aprendizado de programação em C# e organização de projetos em camadas.
