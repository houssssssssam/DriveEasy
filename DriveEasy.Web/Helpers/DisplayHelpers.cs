using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using DriveEasy.Web.Models;
using DriveEasy.Web.Models.Enums;

namespace DriveEasy.Web.Helpers;

public static class DisplayHelpers
{
    private static readonly CultureInfo Fr = new("fr-FR");

    // Libellé français d'un enum (attribut [Display])
    public static string DisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
    }

    public static string Money(this decimal value) => value.ToString("N0", Fr) + " DH";

    public static string Money(this decimal? value) => (value ?? 0).Money();

    public static string FrDate(this DateTime value) => value.ToString("dd/MM/yyyy");

    public static string BadgeClass(this ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => "bg-warning text-dark",
        ReservationStatus.Confirmed => "bg-primary",
        ReservationStatus.InProgress => "bg-info text-dark",
        ReservationStatus.Completed => "bg-success",
        ReservationStatus.Rejected => "bg-danger",
        ReservationStatus.Cancelled => "bg-secondary",
        _ => "bg-light text-dark"
    };

    public static string ImageOrPlaceholder(this Car car) =>
        string.IsNullOrWhiteSpace(car.ImageUrl) ? "/images/car-placeholder.svg" : car.ImageUrl;
}
