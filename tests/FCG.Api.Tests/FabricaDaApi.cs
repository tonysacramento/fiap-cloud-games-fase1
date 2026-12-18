using System.Net.Http.Headers;
using System.Net.Http.Json;
using FCG.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FCG.Api.Tests;

/// <summary>
/// Sobe a API inteira (rotas, porteiro, middleware) trocando só o SQL Server por um banco em memória.
/// Cada fábrica tem o seu próprio banco, então os testes não interferem uns nos outros.
/// </summary>
public class FabricaDaApi : WebApplicationFactory<Program>
{
    private readonly string _nomeDoBanco = $"fcg-testes-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Jwt:Chave", "chave-somente-para-testes-com-mais-de-32-caracteres");
        builder.UseSetting("ConnectionStrings:FcgDatabase", "nao-usada-nos-testes");

        builder.ConfigureServices(servicos =>
        {
            var registroDoSqlServer = servicos.Single(s => s.ServiceType == typeof(DbContextOptions<FcgDbContext>));
            servicos.Remove(registroDoSqlServer);
            servicos.AddDbContext<FcgDbContext>(opcoes => opcoes.UseInMemoryDatabase(_nomeDoBanco));
        });
    }

    /// <summary>Cadastra um usuário pela própria API e devolve o token do login.</summary>
    public async Task<string> CadastrarELogarAsync(HttpClient cliente, string email, bool administrador = false)
    {
        const string senha = "Fiap@2026";
        (await cliente.PostAsJsonAsync("/api/usuarios", new { nome = "Teste", email, senha })).EnsureSuccessStatusCode();

        if (administrador)
        {
            using var escopo = Services.CreateScope();
            var banco = escopo.ServiceProvider.GetRequiredService<FcgDbContext>();
            var usuario = await banco.Usuarios.SingleAsync(u => u.Email == email);
            usuario.Promover();
            await banco.SaveChangesAsync();
        }

        var login = await cliente.PostAsJsonAsync("/api/usuarios/login", new { email, senha });
        login.EnsureSuccessStatusCode();
        return (await login.Content.ReadFromJsonAsync<RespostaDoLogin>())!.Token;
    }

    public static void UsarToken(HttpClient cliente, string token) =>
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    private record RespostaDoLogin(string Token);
}
