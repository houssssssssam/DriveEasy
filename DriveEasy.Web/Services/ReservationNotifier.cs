using DriveEasy.Web.Helpers;
using DriveEasy.Web.Hubs;
using DriveEasy.Web.Models;
using Microsoft.AspNetCore.SignalR;

namespace DriveEasy.Web.Services;

// Prévient les admins connectés, via SignalR
public class ReservationNotifier
{
    private readonly IHubContext<NotificationHub, INotificationClient> _hub;
    private readonly ReservationService _reservations;
    private readonly ILogger<ReservationNotifier> _logger;

    public ReservationNotifier(IHubContext<NotificationHub, INotificationClient> hub,
        ReservationService reservations, ILogger<ReservationNotifier> logger)
    {
        _hub = hub;
        _reservations = reservations;
        _logger = logger;
    }

    public async Task ReservationCreatedAsync(Reservation r, Car car, ApplicationUser user)
    {
        try
        {
            // Le hub n'accepte que les admins : Clients.All = tous les admins connectés
            await _hub.Clients.All.ReservationCreated(new ReservationNotification(
                $"DE-{r.Id:D5}",
                user.FullName ?? user.Email ?? "Client",
                $"{car.Brand} {car.Model}",
                $"{r.StartDate.FrDate()} → {r.EndDate.FrDate()}",
                r.TotalPrice.Money(),
                await _reservations.CountPendingAsync()));
        }
        catch (Exception ex)
        {
            // La réservation est déjà enregistrée : une notification ratée ne doit pas bloquer le client
            _logger.LogError(ex, "Échec de la notification pour la réservation {Id}", r.Id);
        }
    }
}
