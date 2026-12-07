# Gerador de Imagens de Cachorros

Atividade pratica do **SENAI Centro 4.0**, realizada no curso tecnico de **Desenvolvimento de Sistemas**.

O enunciado completo da atividade esta disponivel em:

- [`Atividade Prática_ Explorando a API Dog CEO - Gerador de Imagens de Cães.md.pdf`](Atividade%20Pr%C3%A1tica_%20Explorando%20a%20API%20Dog%20CEO%20-%20Gerador%20de%20Imagens%20de%20C%C3%A3es.md.pdf)

## Sobre a atividade

A atividade tem como objetivo explorar uma API publica, realizar uma requisicao HTTP, processar uma resposta em formato JSON e utilizar a informacao recebida em um programa.

Para isso, foi utilizada a API **Dog CEO**, que fornece imagens aleatorias de cachorros. A aplicacao solicita uma imagem por meio do endpoint:

```text
https://dog.ceo/api/breeds/image/random
```

## O que foi feito

Foi desenvolvido um programa de console em C# que:

1. Cria uma instancia de `HttpClient`.
2. Define um tempo limite de 10 segundos para a requisicao.
3. Envia uma requisicao GET para a API Dog CEO.
4. Verifica se a resposta HTTP foi bem-sucedida.
5. Lê o corpo da resposta em formato JSON.
6. Converte o JSON em uma classe de dados usando `JsonSerializer`.
7. Obtém a URL contida no campo `message`.
8. Verifica se a URL foi recebida corretamente.
9. Abre a imagem no navegador ou aplicativo padrao do sistema.
10. Exibe uma mensagem de erro caso a requisicao ou o processamento falhe.

## Como foi feito

### Tecnologias utilizadas

- C#
- .NET 10
- `HttpClient`
- `System.Text.Json`
- `System.Diagnostics`

### Estrutura principal

```text
gerador_doguinho/
├── Program.cs
├── gerador_doguinho.csproj
├── README.md
└── Atividade Prática_ Explorando a API Dog CEO - Gerador de Imagens de Cães.md.pdf
```

### Requisicao a API

O programa utiliza `HttpClient.GetAsync` para acessar o endpoint e `EnsureSuccessStatusCode` para confirmar que a resposta HTTP foi aceita.

```csharp
HttpResponseMessage response =
    await client.GetAsync("https://dog.ceo/api/breeds/image/random");

response.EnsureSuccessStatusCode();
```

### Processamento do JSON

A API devolve uma resposta semelhante a:

```json
{
  "message": "https://images.dog.ceo/breeds/.../imagem.jpg",
  "status": "success"
}
```

Para converter essa resposta, o programa utiliza o tipo `DogResponse`:

```csharp
public record DogResponse(string message, string status);
```

Em seguida, o campo `message` e usado como URL da imagem:

```csharp
var dados = JsonSerializer.Deserialize<DogResponse>(jsonString);
string? urlImagem = dados?.message;
```

### Abertura da imagem

A imagem encontrada na resposta e aberta pelo programa associado a URL no sistema operacional:

```csharp
Process.Start(new ProcessStartInfo
{
    FileName = urlImagem,
    UseShellExecute = true
});
```

### Tratamento de erros

O bloco `try/catch` evita que a aplicacao termine com uma excecao nao tratada. Caso aconteca um problema na rede, na API ou no processamento da resposta, uma mensagem com o motivo do erro e exibida no console.

## Requisitos

- .NET SDK 10 ou superior
- Conexao com a internet
- Navegador ou aplicativo configurado para abrir imagens pela URL

## Como executar

No terminal, dentro da pasta do projeto:

```bash
dotnet run
```

A aplicacao consulta a API, exibe a URL da imagem no console e tenta abrir essa imagem automaticamente no navegador ou no programa padrao do sistema.

## Possiveis erros

- **Sem internet:** a requisicao nao sera concluida.
- **API indisponivel:** o servidor pode retornar um erro HTTP.
- **Tempo excedido:** o limite configurado para a requisicao e de 10 segundos.
- **Resposta invalida:** o JSON recebido pode nao estar no formato esperado.
- **URL vazia:** o programa nao tenta abrir o navegador quando o campo `message` nao possui valor.
