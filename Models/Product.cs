namespace Grocery_Management_System.Models
{
    /// <summary>Represents a grocery product stored in ProductInfoTable.</summary>
    public sealed class Product
    {
        public int    ProductId   { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string Price       { get; set; }
        public string Type        { get; set; }
        public int    Stock       { get; set; }
        public byte[] ImageData   { get; set; }
        public int    SellerId    { get; set; }
    }
}
