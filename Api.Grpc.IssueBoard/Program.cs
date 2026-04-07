using Api.Grpc.IssueBoard.Data;
using Api.Grpc.IssueBoard.Services;
using Grpc.AspNetCore.Web;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<IssuesDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddGrpc();

var corsOrigins = builder.Configuration.GetSection("CorsAllowedOrigins").Get<string[]>()
    ?? ["https://localhost:7168", "http://localhost:5244"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins(corsOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("Grpc-Status", "Grpc-Message", "Grpc-Encoding", "Grpc-Accept-Encoding");
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<IssuesDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors("AllowBlazor");
app.UseGrpcWeb(new GrpcWebOptions { DefaultEnabled = true });

app.MapGrpcService<IssueBoardGrpcService>().EnableGrpcWeb().RequireCors("AllowBlazor");
app.MapGet("/", () => "課題掲示板 gRPC API");

app.Run();
