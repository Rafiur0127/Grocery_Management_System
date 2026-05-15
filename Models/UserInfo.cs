namespace Grocery_Management_System.Models
{
    /// <summary>Represents a user account stored in UserInfoTable.</summary>
    public sealed class UserInfo
    {
        public int    Id       { get; set; }
        public string Name     { get; set; }
        public string Email    { get; set; }
        public string Password { get; set; }   // stored as SHA-256 hex hash
        public string Type     { get; set; }   // "Customer" | "Salesman" | "Admin"
        public string Address  { get; set; }
        public string ShopName { get; set; }
        public byte[] Image    { get; set; }
    }
}
