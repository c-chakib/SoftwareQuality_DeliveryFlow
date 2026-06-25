namespace DeliveryFlowManager.Shared.Extensions;

public static class DateTimeExtensions
{
    public static string ToShortDateTime(this DateTime dateTime)
    {
        return dateTime.ToString("dd/MM/yyyy HH:mm");
    }
}
