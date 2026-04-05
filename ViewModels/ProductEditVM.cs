using System.ComponentModel.DataAnnotations;

namespace EFCoreDemo.ViewModels
{
    public class ProductEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "*Name is Required*")]
        [MinLength(3, ErrorMessage = "*Must not be less than 3 characters*"), MaxLength(50, ErrorMessage = "*Must not be more than 50 characters*")]
        public string Name { get; set; }

        [Required(ErrorMessage = "*Price is Required*")]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "*Quantity is Required*")]
        [Range(1, 1000)]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "*Category is Required*")]
        public int CategoryId { get; set; }
    }
}
