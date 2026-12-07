using System.Text.Json;
using System.Diagnostics;
using HttpClient client = new HttpClient();
client.Timeout = TimeSpan.FromSeconds(10);

try
{
    HttpResponseMessage response = await client.GetAsync("https://dog.ceo/api/breeds/image/random");
    response.EnsureSuccessStatusCode();

    string jsonString = await response.Content.ReadAsStringAsync();

    var dados = JsonSerializer.Deserialize<DogResponse>(jsonString);
    string? urlImagem = dados?.message;

    if (!string.IsNullOrEmpty(urlImagem))
    {
        Console.WriteLine($"Abrindo Imagem: {urlImagem}");

        Process.Start(new ProcessStartInfo
        {
            FileName = urlImagem,
            UseShellExecute = true
        });
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Erro na requisição: {ex.Message}");
}

public record DogResponse(string message, string status);