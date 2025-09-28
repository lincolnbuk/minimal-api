using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace MinimalApi.DTOs
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var url = builder.Configuration["AppUrl"];
            if (!string.IsNullOrEmpty(url))
            {
                builder.WebHost.UseUrls(url);
            }
            var app = builder.Build();
            app.MapPost("/login", (MinimalApi.DTOs.LoginDto loginDTO) =>
            {
                if (loginDTO.Email == "adm@teste.com" && loginDTO.Senha == "123456")
                {
                    return Results.Ok("Login realizado com sucesso!");
                }
                else
                {
                    return Results.Unauthorized();
                }
            });

            await app.RunAsync();
        }
    }
}

  
