using HBTChatApp.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace HBTChatApp.Server.Data;

public class AppDBContext : DbContext
{
    #region Constructor

    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
    }

    #endregion

    #region DbSets

    public DbSet<UserModel> Users { get; set; }
    public DbSet<ChatingMessagesModel> ChatMessages { get; set; }

    #endregion

    #region Model Configuration

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ChatingMessagesModel>()
            .HasOne<UserModel>()
            .WithMany()
            .HasForeignKey(x => x.SentBy)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChatingMessagesModel>()
            .HasOne<UserModel>()
            .WithMany()
            .HasForeignKey(x => x.SentTO)
            .OnDelete(DeleteBehavior.Restrict);
    }

    #endregion
}
