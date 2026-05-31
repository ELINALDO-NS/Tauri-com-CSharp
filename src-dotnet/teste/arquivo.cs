namespace teste;

public class Arquivo
{
    public string Frase { get; set; } = string.Empty;
}

public class SalvarArquivoRequest
{
    public Arquivo Texto { get; set; } = new();
    public string Caminho { get; set; } = string.Empty;
}