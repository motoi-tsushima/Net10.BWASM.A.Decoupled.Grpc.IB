using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using IssueBoard.Grpc;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

var grpcApiUrl = builder.Configuration["GrpcApiUrl"] ?? "https://localhost:7253";

var handler = new GrpcWebHandler(GrpcWebMode.GrpcWebText, new HttpClientHandler());
var channel = GrpcChannel.ForAddress(grpcApiUrl, new GrpcChannelOptions { HttpHandler = handler });
builder.Services.AddSingleton(new IssueBoardService.IssueBoardServiceClient(channel));

await builder.Build().RunAsync();
