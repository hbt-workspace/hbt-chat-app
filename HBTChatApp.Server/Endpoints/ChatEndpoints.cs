
using HBTChatApp.Server.Data;
using HBTChatApp.Server.Models;
using Microsoft.EntityFrameworkCore;
using HBTChatApp.Server.DTOs;
using HBTChatApp.Server.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace HBTChatApp.Server.Endpoints;

public static class ChatEndpoints
{
    public static void MapChatEndpoints(this WebApplication app)
    {
        var messages = app.MapGroup("/api/messages");

        #region Send Message

        // api/messages/send 
        // Send a text message
        messages.MapPost("/send", async (SendMessageRequestDto requestdto, AppDBContext db,
         IHubContext<ChatHub> hubContext) =>
        {
            if (string.IsNullOrWhiteSpace(requestdto.Message))
                return Results.BadRequest("Message cannot be empty.");

            if (requestdto.SentBy == requestdto.SentTo)
                return Results.BadRequest("Cannot send a message to yourself.");

            var senderExists = await db.Users.AnyAsync
            (x => x.Id == requestdto.SentBy && x.IsActive && !x.IsDeleted);

            var receiverExists = await db.Users.AnyAsync
            (x => x.Id == requestdto.SentTo && x.IsActive && !x.IsDeleted);

            if (!senderExists || !receiverExists)
                return Results.NotFound("Sender or receiver not found.");

            var chatMessage = new ChatingMessagesModel
            {
                MessageType = 1,
                Message = requestdto.Message.Trim(),
                SentBy = requestdto.SentBy,
                SentTO = requestdto.SentTo,
                IsDeleted = false,
                CreatedBy = requestdto.SentBy,
                CreatedOn = DateTime.UtcNow
            };

            db.ChatMessages.Add(chatMessage);
            await db.SaveChangesAsync();

            var response = new
            {
                chatMessage.Id,
                chatMessage.Message,
                chatMessage.MessageType,
                chatMessage.SentBy,
                chatMessage.SentTO,
                chatMessage.CreatedOn
            };

            await hubContext.Clients
                .Group($"user_{chatMessage.SentTO}")
                .SendAsync("ReceiveMessage", response);


            return Results.Ok(response);

        });

        #endregion

        #region Get Conversation

        // api/messages?currentUserId=1&otherUserId=2
        // Get conversation history
        messages.MapGet("/", async (int currentUserId, int otherUserId, AppDBContext db) =>
        {
            var conversation = await db.ChatMessages
                .Where(x =>
                    !x.IsDeleted &&
                    (
                        (x.SentBy == currentUserId &&
                         x.SentTO == otherUserId)
                        ||
                        (x.SentBy == otherUserId &&
                         x.SentTO == currentUserId)
                    ))
                .OrderBy(x => x.CreatedOn)
                .Select(x => new
                {
                    x.Id,
                    x.Message,
                    x.MessageType,
                    x.SentBy,
                    x.SentTO,
                    x.CreatedOn
                })
                .ToListAsync();

            return Results.Ok(conversation);
        });

        #endregion
    }
}
