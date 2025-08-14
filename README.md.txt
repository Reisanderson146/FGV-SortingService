# Serviço de Ordenação de Livros - Avaliação Técnica FGV

Este projeto foi desenvolvido como parte da avaliação técnica da FGV, implementando um serviço de ordenação de livros conforme as regras fornecidas.

## 📂 Estrutura do Projeto

- **FGV.ConsoleApp** → Aplicação console para executar o serviço de ordenação.
- **SortingServiceLib** → Biblioteca principal contendo as classes e interfaces de ordenação.
- **FGV.Tests** → Projeto de testes unitários utilizando o MSTest.
- **TestResults** → Resultados de execução dos testes.
- **Documentacao_FGV_Com_Testes.docx** → Documentação com diagrama, explicações e prints da execução dos testes.

## 🚀 Funcionalidades

O serviço permite ordenar uma lista de livros por:
- Título (ascendente e descendente)
- Autor (ascendente e descendente)
- Ano/Edição (ascendente e descendente)
- Tratamento de lista nula (lança exceção)
- Tratamento de lista vazia (retorna lista vazia)

## 🛠 Tecnologias Utilizadas

- **.NET 8**
- **C#**
- **MSTest** para testes unitários

## 📌 Como Executar

1. Clone este repositório:
   ```bash
   git clone https://github.com/seuusuario/seurepositorio.git
   ```
2. Abra a solução `SortingServiceLib.sln` no Visual Studio.
3. Configure o projeto **FGV.ConsoleApp** como projeto de inicialização.
4. Compile e execute com **Ctrl + F5**.

## 📌 Como Executar os Testes

1. Abra o **Gerenciador de Testes** no Visual Studio (`Test > Test Explorer`).
2. Clique em **Executar Todos os Testes**.
3. Os testes devem passar conforme o esperado.

## 📊 Resultados dos Testes

Todos os testes definidos no documento da FGV foram implementados e aprovados.  
Veja o resultado abaixo:

![Resultados dos Testes](TestResults/test_results.png)

## 📄 Documentação

A documentação detalhada (incluindo diagrama UML e prints dos testes) está disponível no arquivo:
```
Documentacao_FGV_Com_Testes.docx
```

---

**Autor:** Anderson Reis  
**Data:** 14/08/2025
