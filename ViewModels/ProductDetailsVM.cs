using System.ComponentModel.DataAnnotations;

namespace EFCoreDemo.ViewModels
{
    public class ProductDetailsVM
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }
        public decimal Total {  get; set; }

        public string CategoryName { get; set; }
    }
}
