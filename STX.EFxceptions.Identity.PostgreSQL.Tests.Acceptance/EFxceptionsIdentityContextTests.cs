// ----------------------------------------------------------------------------------
// Copyright (c) The Standard Organization: A coalition of the Good-Hearted Engineers
// ----------------------------------------------------------------------------------

using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace STX.EFxceptions.Identity.PostgreSQL.Tests.Acceptance
{
    // Unlike the SQL Server provider's tests, these run against a real PostgreSQL: the
    // in-memory provider never raises PostgreSQL errors, so it cannot prove the mapping.
    // Set POSTGRESQL_IDENTITY_CONNECTION_STRING to point at a disposable database.
    public partial class EFxceptionsIdentityContextTests
    {
        private readonly DbContextOptions<EFxceptionsIdentityContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>> options;
        private readonly MyEFxceptionsIdentityContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid> context;

        public EFxceptionsIdentityContextTests()
        {
            string connectionString =
                Environment.GetEnvironmentVariable("POSTGRESQL_IDENTITY_CONNECTION_STRING")
                    ?? "Host=localhost;Port=5432;Database=stx_efxceptions_identity_postgresql_tests";

            options = new DbContextOptionsBuilder<EFxceptionsIdentityContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>>()
                .UseNpgsql(connectionString)
                .Options;

            this.context = new MyEFxceptionsIdentityContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>(options);
            this.context.Database.EnsureCreated();
        }

        private MyEFxceptionsIdentityContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid> CreateNewContext() =>
            new MyEFxceptionsIdentityContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>(options);
    }
}
