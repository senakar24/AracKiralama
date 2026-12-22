using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AracKiralama.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        public const string StaffGroup = "Personel";

        public override async Task OnConnectedAsync()
        {
            if (Context.User != null && (Context.User.IsInRole("Admin") || Context.User.IsInRole("Calisan")))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, StaffGroup);
            }
            await base.OnConnectedAsync();
        }
    }
}
