using DriveEasy.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace DriveEasy.Web.Hubs;

// Messages que le serveur envoie au navigateur de l'admin
public interface INotificationClient
{
    Task ReservationCreated(ReservationNotification notification);
}

public record ReservationNotification(
    string Number, string ClientName, string CarName, string Period, string Total, int PendingCount);

// Notifications en temps réel : seuls les admins peuvent se connecter au hub
[Authorize(Roles = DbSeeder.AdminRole)]
public class NotificationHub : Hub<INotificationClient>
{
}
