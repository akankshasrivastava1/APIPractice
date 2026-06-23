namespace MyWebApi.Model;
public class Appointment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? ServiceType { get; set; }
    public DateTime PreferredDate { get; set; }
    public string? PreferredTime { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = "Pending";
}
