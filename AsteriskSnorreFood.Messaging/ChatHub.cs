using System;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using System.Linq;
namespace AsteriskSnorreFood.Messaging
{
    public class ChatHub : Hub
    {
        public void AddMessage(string name, string message)
        {  
            Clients.All.addNewMessageToPage(name, message);
        }

        public void Send(string name, string message)
        { 
            Clients.All.broadcastMessage(name, message); 
        }

        public override Task OnConnected()
        { 
            Console.WriteLine("Hub OnConnected {0}\n", Context.ConnectionId);
            return (base.OnConnected());
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            Console.WriteLine("Hub OnDisconnected {0}\n", Context.ConnectionId);
            return (base.OnDisconnected(stopCalled));
        }

        public override Task OnReconnected()
        {
            Console.WriteLine("Hub OnReconnected {0}\n", Context.ConnectionId);
            return (base.OnDisconnected(true));
        }
    }
}