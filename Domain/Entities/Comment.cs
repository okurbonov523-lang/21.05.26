using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Comment
{
    [Key]
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PostId { get; set; }

    [Required]
    [StringLength(300)]
    public string Text { get; set; }
    public DateTime CreatedAt { get; set; }
    public User User { get; set; }
    public Post Post { get; set; }
}
