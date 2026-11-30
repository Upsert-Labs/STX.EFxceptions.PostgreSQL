// ----------------------------------------------------------------------------------
// Copyright (c) The Standard Organization: A coalition of the Good-Hearted Engineers
// ----------------------------------------------------------------------------------

using System;

namespace STX.EFxceptions.PostgreSQL.Tests.Acceptance.Models.Orders
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }
    }
}
