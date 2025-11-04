
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
var app = builder.Build();
app.MapGet("/", () => "SignalR Server Running");
app.MapHub<ChatHub>("/hub/chat");
app.Run();

public class ChatHub : Hub { }
