using System.Data.SQLite;
using static System.ComponentModel.Design.ObjectSelectorEditor;

public class ReadGroupsFromTable : ReadFromDatabase<GroupInfo>
{
    public ReadGroupsFromTable()
    {
        _SQLQuery = "SELECT grupes.*, COUNT(vartotojai.id) FROM grupes " +
            "LEFT JOIN vartotojai ON grupes.pavadinimas = vartotojai.grupe " +
            "GROUP BY grupes.pavadinimas";        
    }

    protected override List<GroupInfo> ReadData(SQLiteCommand command)
    {

        using (SQLiteDataReader MyReader = command.ExecuteReader())
        {
            while (MyReader.Read())
            {
                GroupInfo group = new GroupInfo();

                group.GroupID = MyReader.GetInt32(0);
                group.GroupName = MyReader.GetString(1);
                group.Discount = MyReader.GetInt32(2);
                group.UserCount = MyReader.GetInt32(3);

                _dataFromDB.Add(group);
            }

            return _dataFromDB;
        }
    }
}
