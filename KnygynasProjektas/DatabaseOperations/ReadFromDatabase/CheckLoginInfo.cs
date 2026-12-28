using System.Data.SQLite;

public class CheckLoginInfo : ReadFromDatabase<UserInfo>
{
    private string _username;
    public CheckLoginInfo(string username, string password)
    {
        _username = username;
        _SQLQuery = $"SELECT * FROM vartotojai WHERE username = @UsernameParam";
    }

    protected override List<UserInfo> ReadData(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@UsernameParam", _username);

        try
        {
            using (SQLiteDataReader MyReader = command.ExecuteReader())
            {
                while (MyReader.Read())
                {
                    UserInfo user = new UserInfo();

                    user.UserName = MyReader.GetString(1);
                    user.Password = MyReader.GetString(2);
                    user.UserType = MyReader.GetString(3);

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