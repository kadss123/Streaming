using Microsoft.EntityFrameworkCore;
using StreamingAPI.Data;
using StreamingAPI.Repositories;
using System.Text.Json.Serialization;
using StreamingAPI.Swagger;
using SQLitePCL;

namespace StreamingAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            SQLitePCL.Batteries_V2.Init();

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers().AddJsonOptions(opts =>
            {
                // Avoid serialization errors due to object cycles (EF navigation properties)
                opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                opts.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
            });

            // Configure DbContext to use SQLite. If no connection string is configured, use a local file database.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = "Data Source=streaming.db"; // default local database file
            }

            builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(connectionString));

            builder.Services.AddScoped<PlaylistRepository>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.EnableAnnotations();
                options.OperationFilter<FileUploadOperationFilter>();
            });

            var app = builder.Build();

            // Seed database
            // Ensure database is created and seed data
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                // When using SQL Server without migrations available, EnsureCreated will create the schema.
                db.Database.EnsureCreated();
                DbSeeder.Seed(db);
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
