using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogPost.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required (ErrorMessage = "User Name is Required")]
        [MaxLength(100, ErrorMessage = "User Name can not exceed 100 characters")]
        public string UserName { get; set; }

        [DataType(DataType.Date)]
        public DateTime CommentDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "the Content is Required ")]
        public string Content { get; set; }

        [ForeignKey("Post")]
        public int PostId { get; set; }

        public Post Post { get; set; }//navigation Property
    }
}
