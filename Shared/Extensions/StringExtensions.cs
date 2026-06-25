using System.Text.RegularExpressions;

namespace DeliveryFlowManager.Shared.Extensions;

public static class StringExtensions
{
    public static bool IsValidReference(this string reference)
    {
        return Regex.IsMatch(reference, @"^[A-Z]{2}\d{4}$");
    }
}
