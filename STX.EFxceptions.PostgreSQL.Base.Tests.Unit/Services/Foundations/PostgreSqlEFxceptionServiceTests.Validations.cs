// ----------------------------------------------------------------------------------
// Copyright (c) The Standard Organization: A coalition of the Good-Hearted Engineers
// ----------------------------------------------------------------------------------

using System;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Npgsql;

namespace STX.EFxceptions.PostgreSQL.Base.Tests.Unit.Services.Foundations
{
    public partial class PostgreSqlEFxceptionServiceTests
    {
        [Fact]
        public void ShouldThrowDbUpdateExceptionIfNpgSqlExceptionWasNull()
        {
            // given
            var dbUpdateException = new DbUpdateException(null, default(Exception));
            DbUpdateException expectedDbUpdateException = dbUpdateException;

            // when 
            DbUpdateException actualDbUpdateException =
                Assert.Throws<DbUpdateException>(() =>
                    this.postgreSqlEFxceptionService
                        .ThrowMeaningfulException(dbUpdateException));

            // then
            actualDbUpdateException.Should()
                .BeEquivalentTo(
                expectation: expectedDbUpdateException,
                config: options => options
                        .Excluding(ex => ex.TargetSite)
                        .Excluding(ex => ex.StackTrace)
                        .Excluding(ex => ex.Source)
                        .Excluding(ex => ex.InnerException.TargetSite)
                        .Excluding(ex => ex.InnerException.StackTrace)
                        .Excluding(ex => ex.InnerException.Source));

            this.postgreSqlErrorBrokerMock.Verify(broker =>
                broker.GetErrorCode(It.IsAny<NpgsqlException>()),
                    Times.Never);

            this.postgreSqlErrorBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void ShouldThrowDbUpdateExceptionIfInnerExceptionIsNotNpgSqlException()
        {
            // given: EF's SaveChanges() calls the SaveChanges(bool) overload, and
            // DbContextBase overrides both, so an exception already translated by the inner
            // call reaches the service a second time, wrapping a non-PostgreSQL exception.
            string randomErrorMessage = CreateRandomErrorMessage();
            var alreadyTranslatedException = new DbUpdateException(message: randomErrorMessage);

            var dbUpdateException = new DbUpdateException(
                message: randomErrorMessage,
                innerException: alreadyTranslatedException);

            DbUpdateException expectedDbUpdateException = dbUpdateException;

            // when
            DbUpdateException actualDbUpdateException =
                Assert.Throws<DbUpdateException>(() =>
                    this.postgreSqlEFxceptionService
                        .ThrowMeaningfulException(dbUpdateException));

            // then
            actualDbUpdateException.Should().BeSameAs(expectedDbUpdateException);

            this.postgreSqlErrorBrokerMock.Verify(broker =>
                broker.GetErrorCode(It.IsAny<NpgsqlException>()),
                    Times.Never);

            this.postgreSqlErrorBrokerMock.VerifyNoOtherCalls();
        }
    }
}
