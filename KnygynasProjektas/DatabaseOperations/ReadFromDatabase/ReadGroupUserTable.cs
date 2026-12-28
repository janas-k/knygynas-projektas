using System.Data.SQLite;

public class ReadGroupUserTable : ReadFromDatabase<UserInfo>
{
    private string _groupName;
    public ReadGroupUserTable(string nameOfGroup)
    {
        _groupName = nameOfGroup;
        _SQLQuery = $"SELECT * FROM vartotojai WHERE grupe = @group";
            //$"RIGHT JOIN {nameOfGroup} ON {nameOfGroup}.vartotojo_id = vartotojai.id";
    }

    protected override List<UserInfo> ReadData(SQLiteCommand command)
    {
        try
        {
            command.Parameters.AddWithValue("@group", _groupName);
            using (SQLiteDataReader MyReader = command.ExecuteReader())
            {
                while (MyReader.Read())
                {
                    UserInfo user = new UserInfo();

                    user.ID = MyReader.GetInt32(0);
                    user.UserName = MyReader.GetString(1);

                    _dataFromDB.Add(user);
                }

                return _dataFromDB;
            }
        }
        catch (Exception ex)
        {
            return null;
        }
    }
}

