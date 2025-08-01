using System.ComponentModel.DataAnnotations;

namespace E_CommerceAPI.models
{
    public class Model
    {
        [Key]
        public int ModelId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Product>? Products { get; set; }
    }
}