namespace ECommerce.Domain.Models.Ordering
{
    /// <summary>Owned by <see cref="Order"/> - it has no table or identity of its own.</summary>
    public class Address
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string PostalCode { get; set; } = null!;
    }
}
