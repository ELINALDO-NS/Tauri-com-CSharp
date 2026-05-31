# Guia Completo: Integração Tauri & .NET C# (TauriDotNetBridge)

https://lib.rs/crates/tauri-dotnet-bridge-host - Dcumentação

Este guia explica detalhadamente o funcionamento da ponte de comunicação (**`TauriDotNetBridge`**) entre o frontend web (Vue/Vite) e o backend em C# (.NET 10) do seu projeto, demonstrando como criar novos métodos e controladores.

---

## 1. Fluxo de Comunicação e Arquitetura

A comunicação ocorre de forma assíncrona baseada em troca de mensagens JSON serializadas. O Rust atua estritamente como um intermediário de baixíssimo nível que repassa a chamada do frontend para a DLL do C#.

```mermaid
graph TD
    A[Frontend: Vue 3 / Vite] -->|1. invoke 'dotnet_request' com payload JSON| B[Rust Backend: src-tauri]
    B -->|2. tauri_dotnet_bridge_host::process_request| C[CoreCLR: TauriDotNetBridge.dll]
    C -->|3. Router decodifica o payload JSON| D[Router C#]
    D -->|4. Busca via Reflection no Container DI| E[Controller registrado]
    E -->|5. Executa a Ação com Parâmetros mapeados| F[Método C#]
    F -->|6. Retorna valor ou dispara exceção| D
    D -->|7. Empacota em RouteResponse JSON| C
    C -->|8. Retorna string JSON| B
    B -->|9. Devolve resultado da Promise| A
```

> [!NOTE]
> O Rust apenas encaminha a string JSON bruta usando chamadas nativas de interoperabilidade. Toda a inteligência de roteamento, mapeamento de parâmetros e tratamento de erros reside no C#.

---

## 2. Como o Roteador C# funciona por debaixo dos panos

Quando o frontend envia uma requisição, o payload JSON precisa seguir este formato básico:

```json
{
  "controller": "NomeDoControllerSemOSufixo",
  "action": "NomeDoMetodoPublico",
  "data": {
    "propriedade1": "valor"
  }
}
```

> [!IMPORTANT]
> O objeto enviado para o metodo C# sempre deve ficar dentro de `"data"`. O roteador usa somente esse campo para montar a classe `Request` esperada pela action. Se voce enviar outro nome no mesmo nivel, por exemplo `"arquivo"` em vez de `"data"`, o controller sera encontrado, mas os dados nao serao mapeados corretamente.

Exemplo correto para o `SalvaArquivoController.Salvar`, que recebe um `SalvarArquivoRequest` com `Texto.Frase` e `Caminho`:

```typescript
const payload = {
  controller: "SalvaArquivo",
  action: "Salvar",
  data: {
    texto: {
      frase: "Conteudo do arquivo"
    },
    caminho: "C:\\tmp\\arquivo.txt"
  }
};
```

O **`Router`** interno do C# executa as seguintes operações:
1. **Identificação do Controller:** Pega o campo `"controller"`, adiciona a palavra `"Controller"` ao final (ex: `"Greet"` $\rightarrow$ `"GreetController"`) e busca no container de Injeção de Dependência por um serviço registrado com esse nome de tipo.
2. **Localização do Método:** Usa **Reflexão (Reflection)** para encontrar o método público correspondente ao campo `"action"`.
3. **Conversão de Tipos:** Converte dinamicamente o objeto JSON contido em `"data"` para a classe de parâmetros esperada pelo método C#.
4. **Tratamento de Exceções:** 
   - Se o método executar com sucesso, o retorno é colocado no campo `"data"` da resposta.
   - Se o método disparar qualquer `Exception`, o roteador captura o erro e coloca a mensagem correspondente no campo `"errorMessage"`.

---

## 3. Guia Prático: Como adicionar novos métodos

Basta declarar um novo método público no seu Controller C# e criar as classes de dados de entrada que você precisa.

### Passo A: No C# ([GreetController.cs](file:///c:/Users/Elinaldo/Documents/Projetos/testeCSHARP/src-dotnet/teste/GreetController.cs))

```csharp
namespace teste;

public class GreetController
{
    // Método padrão (já existente)
    public string Greet(GreetRequest request)
    {
        return $"Olá, {request.Name}!";
    }

    // NOVO método adicionado ao mesmo controlador
    public string SayGoodbye(GoodbyeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("O nome não pode ser nulo ou vazio!");
        }
        
        return $"Até logo, {request.Name}! Volte sempre para o projeto {request.ProjectName}!";
    }
}

// Classe de request customizada para o novo método
public class GoodbyeRequest
{
    public string Name { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
}
```

### Passo B: No Frontend (Vue / TypeScript)

Para chamar o novo método, altere o campo `action` no payload e adicione os novos campos no campo `data`:

```typescript
import { invoke } from "@tauri-apps/api/core";

async function despedir() {
  const payload = {
    controller: "Greet",       // Mantemos o mesmo controller
    action: "SayGoodbye",      // Nova ação declarada no C#
    data: {
      name: "Elinaldo",
      projectName: "Tauri com C#" // Mapeia exatamente para o 'GoodbyeRequest'
    }
  };

  try {
    const responseStr = await invoke<string>("dotnet_request", {
      request: JSON.stringify(payload)
    });
    
    const response = JSON.parse(responseStr);
    
    if (response.errorMessage) {
      console.error("Erro vindo do C#:", response.errorMessage);
    } else {
      console.log("Sucesso:", response.data); 
      // Saída: "Até logo, Elinaldo! Volte sempre para o projeto Tauri com C#!"
    }
  } catch (err) {
    console.error("Erro na comunicação:", err);
  }
}
```

---

## 4. Guia Prático: Como adicionar um NOVO Controller

Se você quer dividir a lógica da sua aplicação em vários arquivos (ex: um controlador para cálculos matemáticos e outro para acesso a dados), siga estes três passos:

### Passo A: Crie o novo arquivo (ex: `CalculatorController.cs`)
Crie a classe e seus métodos:

```csharp
namespace teste;

public class CalculatorController
{
    public double Add(AddRequest request)
    {
        return request.ValueA + request.ValueB;
    }
}

public class AddRequest
{
    public double ValueA { get; set; }
    public double ValueB { get; set; }
}
```

### Passo B: Registre no Plugin ([PlugIn.cs](file:///c:/Users/Elinaldo/Documents/Projetos/testeCSHARP/src-dotnet/teste/PlugIn.cs))

> [!IMPORTANT]
> Se você esquecer de registrar o seu novo controller no container de injeção de dependências do .NET, a ponte retornará um erro `"No controller found for: 'Calculator'"`.

```csharp
using TauriDotNetBridge.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace teste;

public class PlugIn : IPlugIn
{
    public void Initialize(IServiceCollection services)
    {
        // Registro dos controladores disponíveis
        services.AddSingleton<GreetController>();
        
        // REGISTRE O SEU NOVO CONTROLLER AQUI:
        services.AddSingleton<CalculatorController>();
    }
}
```

### Passo C: Chame o novo Controller no Frontend

```typescript
const payload = {
  controller: "Calculator", // Nome sem a palavra "Controller"
  action: "Add",
  data: {
    valueA: 10.5,
    valueB: 20.2
  }
};

const responseStr = await invoke<string>("dotnet_request", {
  request: JSON.stringify(payload)
});

const response = JSON.parse(responseStr);
console.log(response.data); // Saída: 30.7
```

---

## 5. Convenções e Boas Práticas

* **Sufixo dos Controllers:** Todas as classes controladoras no C# devem terminar com o nome `Controller` (ex: `DatabaseController`, `SystemController`).
* **Nomes dos Métodos (Actions):** Devem bater exatamente em maiúsculas/minúsculas com o campo `action` enviado pelo frontend (a reflexão do roteador diferencia maiúsculas de minúsculas).
* **Parâmetro Único:** Prefira criar métodos em C# que aceitem um único objeto do tipo `Request` contendo todas as propriedades (como `GreetRequest` ou `AddRequest`). Isso facilita o mapeamento automático do JSON vindo do JavaScript.
* **Sufixo `.TauriPlugIn` no C#:** Lembre-se que o assembly do C# precisa compilar para `*.TauriPlugIn.dll` para que o host Rust consiga carregá-lo ao iniciar o aplicativo.
