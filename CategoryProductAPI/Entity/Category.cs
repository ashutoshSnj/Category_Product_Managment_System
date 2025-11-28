using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using CategoryProductAPI.Entities;

namespace CategoryProductAPI.Entity
{
    [Table("Category")]
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("Category_Name")]
        public string Name { get; set; }

        [JsonIgnore]
        public List<Product> Products { get; set; }

        [Column("description")]
        public string Description { get; set; }
    }
}
