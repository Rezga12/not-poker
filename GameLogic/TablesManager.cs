using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLogic
{
    public class TableManager
    {
        public Dictionary<int, Table> Tables { get; }

        public TableManager()
        {
            Tables = new Dictionary<int, Table>();
            Tables = GetDefaultTables();
        }
        //TOCHANGE (Must get from Database)
        private Dictionary<int, Table> GetDefaultTables()
        {
            Dictionary<int, Table> defaultTables = new Dictionary<int, Table>();
            
            int newTableId = 1;
            defaultTables.Add(newTableId, new Table(newTableId, "Minnesota II", new NoLimitTexasHoldem(new Stakes(5, 10), false, false), 6, 40, 100));
            
            newTableId = 2;
            defaultTables.Add(newTableId, new Table(newTableId, "Charlotte III", new NoLimitTexasHoldem(new Stakes(10, 20), false, false), 4, 40, 100));
            
            return defaultTables;
        }

        public void AddTable(Table table)
        {
            Tables.Add(table.Id, table);
        }

        public void RemoveTable(int id)
        {
            Tables.Remove(id);
        }

        public List<Table> GetTableList()
        {
            return Tables.Values.ToList();
        }
    }
}
