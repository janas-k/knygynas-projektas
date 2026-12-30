using System.Data.SQLite;

public class InsertUser : ModifyDatabase
{
    private UserInfo _user;

    public InsertUser(UserInfo user)
    {
        _user = user;
        _SQLQuery = "INSERT INTO vartotojai " +
            "(prisijung_vard,slaptazodis,vartotojo_tipas,grupe,druska,vardas,pavarde) " +
            "VALUES " +
            "(@username,@password,@type,@group,@salt,@firstName,@lastName)";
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
