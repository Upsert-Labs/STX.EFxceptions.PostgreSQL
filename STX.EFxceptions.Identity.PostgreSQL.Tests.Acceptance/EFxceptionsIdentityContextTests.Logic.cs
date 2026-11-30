// ----------------------------------------------------------------------------------
// Copyright (c) The Standard Organization: A coalition of the Good-Hearted Engineers
// ----------------------------------------------------------------------------------

using System;
using Microsoft.AspNetCore.Identity;
using STX.EFxceptions.Abstractions.Models.Exceptions;
using STX.EFxceptions.Identity.PostgreSQL.Tests.Acceptance.Models.Clients;

namespace STX.EFxceptions.Identity.PostgreSQL.Tests.Acceptance
{
    public partial class EFxceptionsIdentityContextTests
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
                using var otherContext = CreateNewContext();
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
        public void ShouldThrowDuplicateKeyExceptionOnSaveChangesIfUserNameAlreadyExists()
        {
            // given: Identity's unique UserNameIndex on NormalizedUserName
            string userName = $"user-{Guid.NewGuid():N}";
            IdentityUser<Guid> user = CreateUser(userName);
            IdentityUser<Guid> userWithSameName = CreateUser(userName);

            context.Users.Add(user);
            context.SaveChanges();

            // when . then
            try
            {
                using var otherContext = CreateNewContext();
                otherContext.Users.Add(userWithSameName);

                Assert.Throws<DuplicateKeyException>(() =>
                    otherContext.SaveChanges());
            }
            finally
            {
                context.Users.Remove(user);
                context.SaveChanges();
            }
        }

        private static IdentityUser<Guid> CreateUser(string userName) =>
            new IdentityUser<Guid>
            {
                Id = Guid.NewGuid(),
                UserName = userName,
                NormalizedUserName = userName.ToUpperInvariant()
            };
    }
}
