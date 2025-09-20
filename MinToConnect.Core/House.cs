namespace MinToConnect.Core
{
    public class House : Entity
    {
        public int Number { get; set; }
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Postcode { get; set; } = string.Empty;
    }
}
