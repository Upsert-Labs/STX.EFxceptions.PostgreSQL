// ----------------------------------------------------------------------------------
// Copyright (c) The Standard Organization: A coalition of the Good-Hearted Engineers
// ----------------------------------------------------------------------------------

using System;
using STX.EFxceptions.Abstractions.Models.Exceptions;
using STX.EFxceptions.PostgreSQL.Tests.Acceptance.Models.Clients;
using STX.EFxceptions.PostgreSQL.Tests.Acceptance.Models.Orders;

namespace STX.EFxceptions.PostgreSQL.Tests.Acceptance
{
    public partial class EFxceptionsContextTests
    {
        [Fact]
        public void ShouldSaveChangesSuccessfully()
        {
            // given
            var client = new Client
            {
                Id = Guid.NewGuid()
            };

            // when
            context.Clients.Add(client);
            context.SaveChanges();

            // then
            context.Clients.Remove(client);
            context.SaveChanges();
        }

        [Fact]
        public void ShouldThrowDuplicateKeyExceptionOnSaveChanges()
        {
            // given
            var client = new Client
            {
                Id = Guid.NewGuid()
            };

            var clientWithSameId = new Client
            {
                Id = client.Id
            };

            context.Clients.Add(client);
            context.SaveChanges();

            // when . then
            try
            {
                using MyEFxceptionsContext otherContext = CreateNewContext();
                otherContext.Clients.Add(clientWithSameId);

                Assert.Throws<DuplicateKeyException>(() =>
                    otherContext.SaveChanges());
            }
            finally
            {
                context.Clients.Remove(client);
                context.SaveChanges();
            }
        }

        [Fact]
        public void ShouldThrowForeignKeyConstraintConflictExceptionOnSaveChanges()
        {
            // given
            var orderWithoutClient = new Order
            {
                Id = Guid.NewGuid(),
                ClientId = Guid.NewGuid()
            };

            // when
            context.Orders.Add(orderWithoutClient);

            // then
            Assert.Throws<ForeignKeyConstraintConflictException>(() =>
                context.SaveChanges());
        }
    }
}
