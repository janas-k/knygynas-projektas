using System.Data.SQLite;

public class SelectUsersNotInGroup : ReadFromDatabase<UserInfo>
{
    private string _groupName;
    public SelectUsersNotInGroup(string group)
    {
        _groupName = group;
        _SQLQuery = "SELECT * FROM vartotojai WHERE (grupe <> @group OR grupe IS NULL);";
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
                    user.UserType = MyReader.GetString(3);
                    user.Group = MyReader["grupe"] == DBNull.Value ? null : MyReader["grupe"].ToString();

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
