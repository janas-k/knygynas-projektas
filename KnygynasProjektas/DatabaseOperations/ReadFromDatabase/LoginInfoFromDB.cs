using System.Data.SQLite;

public class LoginInfoFromDB : ReadFromDatabase<UserInfo>
{
    private string _username;
    public LoginInfoFromDB(string username, string password)
    {
        _username = username;
        _SQLQuery = $"SELECT * FROM vartotojai WHERE prisijung_vard = @UsernameParam";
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
                    user.PasswordHash = MyReader.GetString(2);
                    user.UserType = MyReader.GetString(3);
                    user.Salt = MyReader["druska"].ToString();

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