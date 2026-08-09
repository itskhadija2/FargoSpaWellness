namespace FargoSpaWellness.Models;

public class Appointment
{
    public int Id { get; set; }
    public string Service { get; set; } = "";
    public DateTime Date { get; set; }
    public TimeOnly? Time { get; set; }
    public string CustomerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Notes { get; set; } = "";
    public string Status { get; set; } = "Confirmed";
}