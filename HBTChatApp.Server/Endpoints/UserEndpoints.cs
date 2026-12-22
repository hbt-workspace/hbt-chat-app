
using HBTChatApp.Server.Data;
using HBTChatApp.Server.Models;
using Microsoft.EntityFrameworkCore;


namespace HBTChatApp.Server.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var users = app.MapGroup("/api/users");

        #region Register User

        // Post : api/users/register
        users.MapPost("/register", async (string userName, AppDBContext db) =>
        {
            if (string.IsNullOrWhiteSpace(userName))
                return Results.BadRequest("Windows username is required.");

            userName = userName.Trim();

            var user = await db.Users.FirstOrDefaultAsync(x => x.UserName == userName && !x.IsDeleted);

            if (user == null)
            {
                user = new UserModel
                {
                    UserName = userName,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow
                };

                db.Users.Add(user);
                await db.SaveChangesAsync();
            }

            return Results.Ok(new
            {
                user.Id,
                user.UserName,
                user.IsActive
            });
        });

        #endregion

        #region Get Employees

        // Get : api/users/register
        users.MapGet("/", async (int currentUserId, AppDBContext db) =>
        {
            var employees = await db.Users
                .Where(x => x.IsActive && !x.IsDeleted && x.Id != currentUserId)
                .Select(x => new
                {
                    x.Id,
                    x.UserName,
                    x.IsActive
                })
                .ToListAsync();

            return Results.Ok(employees);
        });

        #endregion
    }
}
