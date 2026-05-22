using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string UserName { get; set; }

    [Required]
    [StringLength(100)]
    public string Email { get; set; }

    [StringLength(200)]
    public string? Bio { get; set; }

    public DateTime JoinDate { get; set; }

    public ICollection<Post> Posts { get; set; } = new List<Post>();
}