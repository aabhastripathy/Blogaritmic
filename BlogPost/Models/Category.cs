using System.ComponentModel.DataAnnotations;

namespace BlogPost.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The Category Name is Required ")]
        [MaxLength(200,ErrorMessage = "The Category Name can not be more than 200 characters ")]
        public string Name { get; set; }
        public string? Description { get; set; }

        public ICollection<Post> Posts { get; set; }//Describes the relationship between Category and Post (One to Many)
    }
}
 