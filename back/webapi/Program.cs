using application.interfaces.repositories;
using infrastructure;
using infrastructure.repositories;
using domain.validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// leemos en config
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// agregamos la fabrica de sqlite
builder.Services.AddSingleton<SqliteConnectionFactory>();

// registramos los repositorios
builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();
builder.Services.AddScoped<ISucursalRepository, SucursalRepository>();

// Serializacion
builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

// Validaciones Fluet
builder.Services.AddFluentValidationAutoValidation().AddValidatorsFromAssemblyContaining<EmpresaDtoValidator>();

// Cors
builder.Services.AddCors(options =>
    options.AddPolicy("cors-registrados", builder =>
    {
        builder.WithOrigins([
            //este es desde react
            "http://localhost:3000",
            //este es desde angular
            "http://localhost:4200",
            // este es desde el html
            "http://localhost:5000"
        ]).AllowAnyMethod().AllowAnyHeader();
    })
);

// Rate limit
builder.Services.AddRateLimiter(_ =>
    _.AddFixedWindowLimiter("fixed",
        options =>
        {
            options.PermitLimit = 100;
            options.Window = TimeSpan.FromMinutes(1);
            options.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
            options.QueueLimit = 0;
        }
    )
);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Log4net
builder.Logging.AddLog4Net("log4net.config");

var app = builder.Build();

//inicializamos la base de datos sqlite
using (var scope = app.Services.CreateScope())
{
    try
    {
        var cfg = scope.ServiceProvider.GetRequiredService<SqliteConnectionFactory>();
        Console.WriteLine(cfg.ToString());
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        throw;
    }
}


app.UseCors("cors-registrados");
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Gestion Empresas-Sucursales API [v1]");
        options.RoutePrefix = string.Empty;
        options.DocumentTitle = "Gestion Empresas-Sucursales API";
    });
}
app.UseHttpsRedirection();
app.MapControllers();
app.Run();