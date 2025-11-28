using CategoryProductAPI.Entity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CategoryProductAPI.Entities
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("product_id")]
        public int Id { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
        public int CategoryId { get; set; }

        [Column("product_name")]
        public string Name { get; set; }

        [Column("Product_price")]
        public double Price { get; set; }

        [Column("description")]
        public string Description { get; set; }
    }
}
