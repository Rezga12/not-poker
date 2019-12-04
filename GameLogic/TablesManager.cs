using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLogic
{
    public class TableManager
    {
        public Dictionary<int, CashTable> Tables { get; private set; }

        public TableManager()
        {
            Tables = new Dictionary<int, CashTable>();
            CreateDefaultTables();
        }

        //TOCHANGE (Must get from Database)
        private void InitiateDefaultTables()
        {
            int newTableId = 1;
            var cashTable = new CashTable(newTableId, 
                "Minnesota II", 
                new NoLimitTexasHoldem(new Stakes(5, 10), false, false), 
                6, 
                40, 
                100);
            Tables.Add(newTableId, cashTable);
            
            newTableId = 2;
            cashTable = new CashTable(newTableId, 
                "Charlotte III",
                new NoLimitTexasHoldem(new Stakes(10, 20), false, false), 
                4, 
                40, 
                100);
            Tables.Add(newTableId,cashTable);
        }

        public void CreateDefaultTables()
        {
            InitiateDefaultTables();
        }

        public void AddTable(CashTable table)
        {
            Tables.Add(table.Id, table);
        }

        public void RemoveTable(int id)
        {
            Tables.Remove(id);
        }

        public List<CashTable> GetTableList()
        {
            return Tables.Values.ToList();
        }
    }
}
