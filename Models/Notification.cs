using System.ComponentModel.DataAnnotations;

public class Notification
{
    public int NotificationId { get; set; }

    public string Message { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public bool IsRead { get; set; } = false;
}