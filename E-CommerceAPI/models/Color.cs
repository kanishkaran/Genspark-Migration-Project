using System.ComponentModel.DataAnnotations;


namespace E_CommerceAPI.models
{
    public class Color
    {
        [Key]
        public int ColorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Product>? Products { get; set; }
    }
}