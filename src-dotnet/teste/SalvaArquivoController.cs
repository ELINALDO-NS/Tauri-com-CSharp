namespace teste;

public class SalvaArquivoController
{
    public string Salvar(SalvarArquivoRequest request)
    {

        if (request == null)
        {
            throw new ArgumentNullException(nameof(request), "A requisição não pode ser nula!");
        }

        if (string.IsNullOrWhiteSpace(request.Caminho))
        {
            throw new ArgumentException("O caminho do arquivo não pode ser vazio!");
        }
        
        if (request.Texto == null || string.IsNullOrWhiteSpace(request.Texto.Frase))
        {
            throw new ArgumentException("O conteúdo do arquivo não pode ser vazio!");
        }
        
        using (var salvarArquivo = new StreamWriter(request.Caminho))
        {
            salvarArquivo.WriteLine(request.Texto.Frase);
        }
        
        return $"Arquivo salvo com sucesso em '{request.Caminho}'! Conteúdo gravado: {request.Texto.Frase}";
    }
}