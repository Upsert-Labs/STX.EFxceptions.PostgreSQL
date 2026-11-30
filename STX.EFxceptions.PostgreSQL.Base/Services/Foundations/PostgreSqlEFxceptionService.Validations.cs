// ----------------------------------------------------------------------------------
// Copyright (c) The Standard Organization: A coalition of the Good-Hearted Engineers
// ----------------------------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace STX.EFxceptions.PostgreSQL.Base.Services.Foundations
{
    public partial class PostgreSqlEFxceptionService
    {
        public void ValidateInnerException(DbUpdateException dbUpdateException)
        {
            if (dbUpdateException.InnerException is not NpgsqlException)
            {
                throw dbUpdateException;
            }
        }
    }
}
