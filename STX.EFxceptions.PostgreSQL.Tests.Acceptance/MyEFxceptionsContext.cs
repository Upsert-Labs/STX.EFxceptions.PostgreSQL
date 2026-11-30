// ----------------------------------------------------------------------------------
// Copyright (c) The Standard Organization: A coalition of the Good-Hearted Engineers
// ----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using STX.EFxceptions.PostgreSQL.Tests.Acceptance.Models.Clients;
using STX.EFxceptions.PostgreSQL.Tests.Acceptance.Models.Orders;

namespace STX.EFxceptions.PostgreSQL.Tests.Acceptance
{
    public class MyEFxceptionsContext : EFxceptionsContext
    {
        public MyEFxceptionsContext(DbContextOptions<EFxceptionsContext> options)
            : base(options)
        { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>()
                .HasOne<Client>()
                .WithMany()
                .HasForeignKey(order => order.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
