using TauriDotNetBridge.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace teste;

public class PlugIn : IPlugIn
{
    public void Initialize(IServiceCollection services)
    {
        services.AddSingleton<GreetController>();
        services.AddSingleton<SalvaArquivoController>();
    }
}
