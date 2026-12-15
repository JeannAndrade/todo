using Application.Tarefas.Commands.CreateTarefa;
using LumiaFoundation.AspNetCore.Api.Commons.Extensions;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// builder.Configuration já inclui appsettings.json, appsettings.{Environment}.json e as
// variáveis de ambiente (que têm precedência sobre os arquivos). JWT_SECRET continua
// sendo lido só do ambiente: não o coloque em arquivos de configuração.
var configuration = builder.Configuration;

builder.Services.AddValidationFilters();

#region Serviços da camada de aplicação
builder.Services.AddServicesFromAssembly(typeof(ICreateTarefaCommand).Assembly);
#endregion

builder.Services.AddControllers();

#region Configurando comportamento tratamento de exceções
builder.Services.Configure<ApiBehaviorOptions>(options => { options.SuppressModelStateInvalidFilter = true; });
builder.Services.AddExceptionHandlers();
#endregion

var app = builder.Build();

app.UseExceptionHandler(opt => { });
app.UseHsts();
//app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseForwardedHeaders(new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.All });
app.UseCors("CorsPolicy");

app.MapControllers();
app.Run();