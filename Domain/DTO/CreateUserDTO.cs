namespace Domain.DTO;

public class CreateUserDTO
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Bio { get; set; }
    public DateTime JoinDate { get; set; }
}
