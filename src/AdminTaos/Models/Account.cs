namespace AdminTaos.Models;

public class Account
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public AccountType Type { get; set; } = AccountType.Employee;
    public AccountStatus Status { get; set; } = AccountStatus.Pending;
    public List<string> JobRoleIds { get; set; } = new();
    public string? PhotoUrl { get; set; }
    public string? Phone { get; set; }
    public string? PostalAddress { get; set; }
    public string? Iban { get; set; }
    // Tailles de vêtements, en texte libre : « M », « 40 », « 32/34 », « 42,5 »…
    public string? TopSize { get; set; }
    public string? BottomSize { get; set; }
    public string? ShoeSize { get; set; }
    public List<StaffDocument> Documents { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
