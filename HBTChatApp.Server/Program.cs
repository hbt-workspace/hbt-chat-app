using HBTChatApp.Server.Data;
using Microsoft.EntityFrameworkCore;
using HBTChatApp.Server.Endpoints;
using HBTChatApp.Server.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddSignalR();

var app = builder.Build();

#region  Map endpoints

app.MapUserEndpoints();
app.MapChatEndpoints();
app.MapHub<ChatHub>("/hubs/chat");

#endregion 

app.Run();
