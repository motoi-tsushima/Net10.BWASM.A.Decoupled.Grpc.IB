using Grpc.Net.Client;
using IssueBoard.Grpc;
using Net10.BWASM.A.Decoupled.Grpc.IB.Components;

var builder = WebApplication.CreateBuilder(args);

var grpcApiUrl = builder.Configuration["GrpcApiUrl"] ?? "https://localhost:7253";

// サーバーサイドレンダリング用 gRPC クライアント（ネイティブ HTTP/2）
builder.Services.AddSingleton(new IssueBoardService.IssueBoardServiceClient(
    GrpcChannel.ForAddress(grpcApiUrl)));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Net10.BWASM.A.Decoupled.Grpc.IB.Client._Imports).Assembly);

app.Run();
