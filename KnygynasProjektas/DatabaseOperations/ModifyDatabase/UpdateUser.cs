using System.Data.SQLite;

public class UpdateUser : ModifyDatabase
{
    private UserInfo _user;

    public UpdateUser(UserInfo user)
    {
        _user = user;
        _SQLQuery = "UPDATE vartotojai SET " +
            "prisijung_vard = @username," +
            "vartotojo_tipas = @type," +
            "grupe = @group," +
            "slaptazodis = @password," +
            "druska = @salt," +
            "vardas = @firstName," +
            "pavarde = @lastName," +
            "WHERE id = @id";
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@id", _user.ID);
        command.Parameters.AddWithValue("@username", _user.UserName);
        command.Parameters.AddWithValue("@type", _user.UserType);
        command.Parameters.AddWithValue("@group", _user.Group);
        command.Parameters.AddWithValue("@password", _user.PasswordHash);
        command.Parameters.AddWithValue("@salt", _user.Salt);
        command.Parameters.AddWithValue("@fistName", _user.FirstName);
        command.Parameters.AddWithValue("@lastName", _user.LastName);
        command.ExecuteNonQuery();
    }
}