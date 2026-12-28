using System.Data;
using System.Data.SQLite;
using static System.ComponentModel.Design.ObjectSelectorEditor;

public class ReadUserTable : ReadFromDatabase<UserInfo>
{
    public ReadUserTable()
    {
        _SQLQuery = "SELECT * FROM vartotojai";
    }

    protected override List<UserInfo> ReadData(SQLiteCommand command)
    {
        try
        {
            using (SQLiteDataReader MyReader = command.ExecuteReader())
            {
                while (MyReader.Read())
                {
                    UserInfo user = new UserInfo();

                    user.ID = MyReader.GetInt32(0);
                    user.UserName = MyReader.GetString(1);
                    user.UserType = MyReader.GetString(3);
                    user.Group = MyReader["grupe"] == DBNull.Value ? "" : MyReader["grupe"].ToString();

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
