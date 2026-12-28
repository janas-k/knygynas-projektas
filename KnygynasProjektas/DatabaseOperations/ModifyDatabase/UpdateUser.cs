using System.Data.SQLite;

public class UpdateUser : ModifyDatabase
{
    private UserInfo _user;

    public UpdateUser(UserInfo user)
    {
        _user = user;
        _SQLQuery = "UPDATE vartotojai SET username = @name, type = @type WHERE id = @id";
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@id", _user.ID);
        command.Parameters.AddWithValue("@name", _user.UserName);
        command.Parameters.AddWithValue("@type", _user.UserType);
        command.ExecuteNonQuery();
    }
}