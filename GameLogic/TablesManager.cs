using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLogic
{
    public class TablesManager
    {
        public Dictionary<string, Table> Tables { get; }

        public TablesManager()
        {
            Tables = new Dictionary<string, Table>();
        }

        public void AddTable(Table table)
        {
            Tables.Add(table.Name, table);
        }

        public void RemoveTable(string name)
        {
            Tables.Remove(name);
        }

        public List<Table> GetTableList()
        {
            return Tables.Values.ToList();
        }
    }
}
