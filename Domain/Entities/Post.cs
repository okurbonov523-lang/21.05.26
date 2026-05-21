using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Post
{
    [Key]
    public int Id { get; set; }
    public int UserId { get; set; }

    [Required]
    [StringLength(500)]
    public string Content { get; set; }
    public DateTime Createdat { get; set; }
    public User User { get; set; }
    public ICollection<Comment> Comments { get; set; }
}
