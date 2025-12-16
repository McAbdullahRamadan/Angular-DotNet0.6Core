using System.ComponentModel.DataAnnotations;

namespace UserApp.Models
{
    public class Products
    {
        [Key]
        public int ID { get; set; }

        public string? NameProduct { get; set; }
        public string? Category { get; set; }

        public string? Price { get; set; }

        public string? Img { get; set; }


    }
}
