
namespace CoachDesk.Models;

public class Client
{
    public long ClientID { get; set; }

    public long CoachUserID { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Phone { get; set; }

}