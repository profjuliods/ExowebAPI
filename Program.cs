using Exo.WebApi.Contexts;
using Exo.WebApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

try
{
    builder.Services.AddScoped<ExoContext, ExoContext>();
    builder.Services.AddTransient<ProjetoRepository, ProjetoRepository>();
}
catch (Exception ex)
{
    Console.WriteLine("Erro ao configurar banco: " + ex.Message);
}

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseRouting();

app.MapGet("/", () => "API Exo.WebApi rodando com sucesso! Acesse /api/projetos");

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
