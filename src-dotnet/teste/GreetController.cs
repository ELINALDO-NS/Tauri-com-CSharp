namespace teste;

public class GreetController
{
    public string Greet(GreetRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("O nome fornecido não pode ser vazio!");
        }
        
        return $"Olá, {request.Name.ToLower()}! Este é um retorno vindo diretamente de um Controller escrito em C# (.NET 10) através da ponte de comunicação do Tauri!";
    }
}

public class GreetRequest
{
    public string Name { get; set; } = string.Empty;
}
