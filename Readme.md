# Desafio Estacionamento (C#) 🚗🅿️

Projeto do **Desafio de Fundamentos** da **DIO (Digital Innovation One)** na trilha **.NET**.

Este sistema simula o gerenciamento de um estacionamento via **console**, permitindo **cadastrar veículos**, **remover veículos** (calculando o valor a pagar) e **listar veículos estacionados**.

---

## 📌 Sobre o desafio

Você foi contratado para construir um sistema para um estacionamento, que será usado para gerenciar os veículos estacionados e realizar operações como:

- Adicionar um veículo
- Remover um veículo (exibindo o valor cobrado pelo período)
- Listar os veículos

O projeto parte de um código inicial com trechos marcados com **`TODO`**, e a tarefa é concluir a implementação seguindo as regras descritas no desafio.

---

## 🧩 Diagrama de classe

O projeto gira em torno da classe **`Estacionamento`**, conforme o diagrama abaixo:

![Diagrama de classe do Estacionamento](utils/images/diagrama_classe_estacionamento.png)

---

## 🏗️ Estrutura da classe `Estacionamento`

### Variáveis (atributos)

- **`precoInicial`** (`decimal`)  
  Valor fixo cobrado ao estacionar o veículo.

- **`precoPorHora`** (`decimal`)  
  Valor cobrado por hora de permanência.

- **`veiculos`** (`List<string>`)  
  Lista contendo apenas as **placas** dos veículos estacionados.

### Métodos

- **`AdicionarVeiculo()`**  
  Recebe uma placa digitada pelo usuário e adiciona à lista `veiculos`.

- **`RemoverVeiculo()`**  
  Verifica se o veículo está estacionado. Se estiver:
  - solicita a quantidade de horas estacionado
  - calcula o valor a pagar
  - remove o veículo da lista
  - exibe o total cobrado

- **`ListarVeiculos()`**  
  Lista todos os veículos estacionados.  
  Caso não haja nenhum veículo, exibe: **"Não há veículos estacionados"**.

---

## 📋 Funcionalidades do sistema (Menu interativo)

O programa deve exibir um menu no console com as opções:

1. **Cadastrar veículo**
2. **Remover veículo**
3. **Listar veículos**
4. **Encerrar**

---

## 🧮 Regra de cálculo (remoção)

Ao remover um veículo, o sistema deve solicitar quantas horas ele permaneceu no estacionamento e calcular o valor:

**Valor total = preço inicial + (preço por hora × horas)**

> Observação: essa é a regra padrão desse desafio da DIO (cobrança fixa + cobrança por tempo).

---

## ▶️ Como executar

### Pré-requisitos

- .NET SDK instalado (recomendado: .NET 6+)

### Executar no terminal

Dentro da pasta do projeto:

```bash
dotnet run
```
