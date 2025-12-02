using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogPost.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The Title is Required")]
        [MaxLength(400, ErrorMessage ="The Title can not exceed 400 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "The Content is Required")]
        public string Content { get; set; }

        [Required(ErrorMessage = "The Author is Required")]
        [MaxLength(100, ErrorMessage = "The Name can not exceed 100 characters")]
        public string Author { get; set; }

        [ValidateNever]
        public string FeatureImagePath { get; set; }//for storing the path of images in database not the acctual image
        
        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; } = DateTime.Now;

        
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        [ValidateNever]
        public Category Category { get; set; }//Navigation Property

        [ValidateNever]
        public ICollection<Comment> Comments { get; set; }//Describes the relationship between Post and Comment (One to Many)
    }
}
