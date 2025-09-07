using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace SignalrExample.Hubs;

public sealed class ChatHub : Hub
{
    public async Task JoinToChat(string chatName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, chatName);
    }

    public async Task SendMessage(string chatName, string user, string message)
    {
        await Clients.Group(chatName)
            .SendAsync("ReceiveMessage", $"User {user} says - {message} from chat {chatName}");
    }
}
