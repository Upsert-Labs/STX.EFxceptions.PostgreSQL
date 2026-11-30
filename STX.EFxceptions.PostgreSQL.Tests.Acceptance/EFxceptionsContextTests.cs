// ----------------------------------------------------------------------------------
// Copyright (c) The Standard Organization: A coalition of the Good-Hearted Engineers
// ----------------------------------------------------------------------------------

using System;
using Microsoft.EntityFrameworkCore;

namespace STX.EFxceptions.PostgreSQL.Tests.Acceptance
{
    // Unlike the SQL Server provider's tests, these run against a real PostgreSQL: the
    // in-memory provider never raises PostgreSQL errors, so it cannot prove the mapping.
    // Set POSTGRESQL_CONNECTION_STRING to point at a disposable database.
    public partial class EFxceptionsContextTests
    {
        private readonly DbContextOptions<EFxceptionsContext> options;
        private readonly MyEFxceptionsContext context;

        public EFxceptionsContextTests()
        {
            string connectionString =
                Environment.GetEnvironmentVariable("POSTGRESQL_CONNECTION_STRING")
                    ?? "Host=localhost;Port=5432;Database=stx_efxceptions_postgresql_tests";

            options = new DbContextOptionsBuilder<EFxceptionsContext>()
                .UseNpgsql(connectionString)
                .Options;

            this.context = new MyEFxceptionsContext(options);
            this.context.Database.EnsureCreated();
        }

        private MyEFxceptionsContext CreateNewContext() =>
            new MyEFxceptionsContext(options);
    }
}
