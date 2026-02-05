using System;

namespace RentARideDomain.Common
{
    public interface IAuditable
    {
        DateTime CreatedOnUtc { get; set; }
        DateTime? ModifiedOnUtc { get; set; }
    }
}
