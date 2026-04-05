using System.ComponentModel.DataAnnotations;

namespace EFCoreDemo.ViewModels
{
    public class ProductListVM
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Range(0.01, 10000)]
        public decimal Price { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Quantity { get; set; }

        [Required]
        public string CategoryName { get; set; }
    }
}
