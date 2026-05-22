namespace Domain.DTO;

public class RecentlyActiveUserDto
{
    public string Username { get; set; }
    public DateTime LastPostDate { get; set; }
    public int PostCount { get; set; }
}