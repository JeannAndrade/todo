using Application.Tarefas.Commands.CreateTarefa;
using LumiaFoundation.AspNetCore.Api.Commons.Extensions;
using LumiaFoundation.AspNetCore.Commons.Extensions;
using LumiaFoundation.Logger.Extensions;
using LumiaFoundation.Logger.LoggerService;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Persistence.Extensions;
using Service.Extensions;

var builder = WebApplication.CreateBuilder(args);

// builder.Configuration já inclui appsettings.json, appsettings.{Environment}.json e as
// variáveis de ambiente (que têm precedência sobre os arquivos). JWT_SECRET continua
// sendo lido só do ambiente: não o coloque em arquivos de configuração.
var configuration = builder.Configuration;

# region Configure Persistence
builder.Services.AddPersistence(configuration);
#endregion

builder.Services.AddValidationFilters();

#region Serviços da camada de aplicação
builder.Services.AddServicesFromAssembly(typeof(ICreateTarefaCommand).Assembly);
#endregion

#region Configurando logs
LoggerManager.LoadConfigurationFromFile(
    Path.Combine(builder.Environment.ContentRootPath, "nlog.config"));
builder.Services.ConfigureLoggerService();
#endregion

#region Configurando health checks
builder.Services.ConfigureHealthChecks();
#endregion

builder.Services.ConfigureCors();
builder.Services.AddControllers();

#region Configurando comportamento tratamento de exceções
builder.Services.Configure<ApiBehaviorOptions>(options => { options.SuppressModelStateInvalidFilter = true; });
builder.Services.AddExceptionHandlers();
#endregion

#region Configurando OpenAPI
builder.Services.ConfigureOpenApi("Todo API", "v1");
builder.Services.AddOpenApi(options =>
{
  options.AddDocumentTransformer((document, context, cancellationToken) =>
  {
    document.Info = new()
    {
      Title = "Todo API",
      Version = "v1"
    };
    return Task.CompletedTask;
  });
});
#endregion

var app = builder.Build();

app.UseExceptionHandler(opt => { });
app.UseHsts();
//app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseForwardedHeaders(new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.All });
app.UseCors("CorsPolicy");

app.MapOpenApiDevTools();
app.MapControllers();
app.MapLumiaHealthChecks();

app.Run();