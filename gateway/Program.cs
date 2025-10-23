using System.Net.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 🧩 Permitir requisições HTTP/HTTPS mistas (evita erro com HTTPS)
AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

// 🧩 URLs base dos microserviços
var stockBase = "http://localhost:5241";
var salesBase = "http://localhost:5235";
var httpClient = new HttpClient();

// ✅ Roteamento manual do Gateway
app.Map("/{**path}", async context =>
{
    var path = context.Request.Path.Value ?? "";
    var method = context.Request.Method;

    string? targetBase = null;

    if (path.StartsWith("/stock"))
        targetBase = stockBase;
    else if (path.StartsWith("/sales"))
        targetBase = salesBase;

    if (targetBase == null)
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("Serviço não encontrado.");
        return;
    }

    // 🧠 Monta URL de destino e mostra log no terminal
    var targetUrl = $"{targetBase}{path.Replace("/stock", "/api").Replace("/sales", "/api")}";
    Console.WriteLine($"➡️  {method} {targetUrl}");

    var requestMessage = new HttpRequestMessage(new HttpMethod(method), targetUrl);

    // Copiar body se houver
    if (context.Request.ContentLength > 0)
        requestMessage.Content = new StreamContent(context.Request.Body);

    // Copiar cabeçalhos relevantes
    foreach (var header in context.Request.Headers)
    {
        if (!requestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray()))
        {
            requestMessage.Content?.Headers.TryAddWithoutValidation(header.Key, header.Value.ToArray());
        }
    }

    // 🔐 garantir que o cabeçalho Authorization (JWT) é enviado corretamente
    if (context.Request.Headers.TryGetValue("Authorization", out var authHeader))
    {
        requestMessage.Headers.Add("Authorization", authHeader.ToString());
    }

    // 🔹 Enviar requisição ao microserviço
    var response = await httpClient.SendAsync(requestMessage);

    // Copiar resposta de volta
    context.Response.StatusCode = (int)response.StatusCode;
    foreach (var header in response.Headers)
        context.Response.Headers[header.Key] = header.Value.ToArray();

    foreach (var header in response.Content.Headers)
        context.Response.Headers[header.Key] = header.Value.ToArray();

    await response.Content.CopyToAsync(context.Response.Body);
});

app.Run("http://localhost:5239");









