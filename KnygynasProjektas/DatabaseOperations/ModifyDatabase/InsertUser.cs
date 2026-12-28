using System.Data.SQLite;

public class InsertUser : ModifyDatabase
{
    private UserInfo _user;

    public InsertUser(UserInfo user)
    {
        _user = user;
        _SQLQuery = "INSERT INTO vartotojai (username,password,type) VALUES (@username,@password,@type)";

    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@username", _user.UserName);
        command.Parameters.AddWithValue("@password", _user.Password);
        command.Parameters.AddWithValue("@type", _user.UserType);

        command.ExecuteNonQuery();
    }
}
