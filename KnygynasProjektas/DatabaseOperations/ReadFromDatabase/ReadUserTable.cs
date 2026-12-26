using System.Data.SQLite;

public class ReadUserTable : ReadFromDatabase<UserInfo>
{
    public ReadUserTable()
    {
        _SQLQuery = "SELECT * FROM vartotojai";
    }

    protected override List<UserInfo> ReadData(SQLiteCommand command)
    {

        using (SQLiteDataReader MyReader = command.ExecuteReader())
        {
            while (MyReader.Read())
            {
                UserInfo user = new UserInfo();

                user.ID = MyReader.GetInt32(0);
                user.UserName = MyReader.GetString(1);
                user.UserType = MyReader.GetString(3);

                _dataFromDB.Add(user);
            }

            return _dataFromDB;
        }
    }
}

public class UserInfo
{
    public int ID { get; set; }
    public string UserName { get; set; }
    public string UserType { get; set; }
}