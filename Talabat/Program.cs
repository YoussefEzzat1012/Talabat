namespace Talabat;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Talabat.Core.Repositories.Contract;
using Talabat.Core.Specifications;
using Talabat.Errors;
using Talabat.Helpers;
using Talabat.Middlewares;
using Talabat.Repository;
using Talabat.Repository.Data;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        #region Services
    
        builder.Services.AddControllers(); 
        builder.Services.AddEndpointsApiExplorer(); 
        builder.Services.AddSwaggerGen();   
        builder.Services.AddDbContext<StoreContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("TalabatConnection"));
        });
        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        builder.Services.AddTransient<ProductPictureUrlResolver>();
        builder.Services.AddAutoMapper(M => M.AddProfile(new MappingProfile()));
        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = actionContext =>
            {
                var errors = actionContext.ModelState
                    .Where(e => e.Value.Errors.Count > 0)
                    .SelectMany(x => x.Value.Errors)
                    .Select(x => x.ErrorMessage).ToArray();

                var errorResponse = new ApiValidationErrorResponse()
                {
                    Errors = errors
                };

                return new BadRequestObjectResult(errorResponse);

            };
        });
 
        #endregion

        var app = builder.Build();

        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var _dbcontext = services.GetRequiredService<StoreContext>();
        var loggerFactory = services.GetRequiredService<ILoggerFactory>();
        try
        {
            await _dbcontext.Database.MigrateAsync(); 
            await StoreContextSeed.SeedAsync(_dbcontext);
        }
        catch (Exception ex)
        {
            var logger = loggerFactory.CreateLogger<Program>();
            logger.LogError(ex, "An error occurred during migration");
        }

        #region Middleware 
        //Kestrel: it's a web server that pass the http request to the web application 
        // Configure Kestrel Middleware
        // Configure the HTTP request pipeline
        app.UseMiddleware<ExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.UseStatusCodePagesWithReExecute("/errors/{0}"); // This middleware will handle the status code pages and redirect to the ErrorsController with the status code as a parameter.
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseAuthorization();

        #endregion

        app.MapControllers();
       

        app.Run();
    }
}

