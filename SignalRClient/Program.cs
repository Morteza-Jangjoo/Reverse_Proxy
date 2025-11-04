
using Microsoft.AspNetCore.SignalR.Client;
Console.WriteLine("Client connecting...");
var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:6000/hub/chat")
    .Build();
await connection.StartAsync();
Console.WriteLine("Connected to SignalR via Reverse Proxy!");
