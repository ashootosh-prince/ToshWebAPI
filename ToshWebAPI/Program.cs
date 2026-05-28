using BusinessService.EComm.MapperRules;
using Microsoft.EntityFrameworkCore;
using Repositories;
using ToshWebAPI.Helpers;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Version = "v1",
                Title = "Tosh Web API",
                Description = "A simple example ASP.NET Core Web API",
                Contact = new Microsoft.OpenApi.Models.OpenApiContact
                {
                    Name = "Tosh Team Support",
                    Email = "tosh@gmail .com",
                    Url = new Uri("https://www.tosh.com/support")
                },
                License = new Microsoft.OpenApi.Models.OpenApiLicense
                {
                    Name = "Use under LICX",
                    Url = new Uri("https://www.tosh.com/license")
                }
            });
        });

        var connectionString = builder.Configuration.GetConnectionString("SqlDBConnection");
        builder.Services.AddDbContext<ECommDBContext>(options =>
            options.UseSqlServer(connectionString));

    //    builder.Services.AddDbContext<ECommDBContext>(options =>
    //options.UseSqlServer(builder.Configuration.GetConnectionString("SqlDBConnection")));

       // builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
       builder.Services.AddAutoMapper(typeof(MapperProfile ));


        //Dependency Injection
        ServiceConfig.AddServiceConfig(builder.Services);


        builder.Services.AddCors(opction =>
            {
                opction.AddPolicy("CorsPolicy", policy =>
             {
                 policy.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader();
             });
            });




        var app = builder.Build();
        ServiceConfig.AddConfigure(app, app.Environment);
        app.MapControllers();
        app.Run();
    }
}