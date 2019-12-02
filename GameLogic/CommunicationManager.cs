using System.Collections.Generic;

namespace GameLogic
{
    public class CommunicationManager
    {    
        
        
        // TODO Replace playerOnTable
        public Dictionary<string,PlayerOnTable> Connections { get; set; }

        public CommunicationManager()
        {
            Connections = new Dictionary<string, PlayerOnTable>();
        }

        public void AddConnection(string connectionId, PlayerOnTable playerOnTable)
        {
            Connections[connectionId] = playerOnTable;
        }

        public void RemoveConnection(string connectionId)
        {
            Connections.Remove(connectionId);
        }

        public PlayerOnTable GetConnection(string connectionId)
        {
            return Connections[connectionId];
        }
    }
}