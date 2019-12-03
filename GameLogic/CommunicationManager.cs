using System.Collections.Generic;
using GameLogic.Models;

namespace GameLogic
{
    public class CommunicationManager
    {    
        
        
        // TODO Replace playerOnTable
        public Dictionary<string,ConnectedPlayer> Connections { get; set; }

        public CommunicationManager()
        {
            Connections = new Dictionary<string, ConnectedPlayer>();
        }

        public void AddConnection(string connectionId, ConnectedPlayer playerOnTable)
        {
            Connections[connectionId] = playerOnTable;
        }

        public void RemoveConnection(string connectionId)
        {
            Connections.Remove(connectionId);
        }

        public ConnectedPlayer GetConnection(string connectionId)
        {
            return Connections[connectionId];
        }
    }
}