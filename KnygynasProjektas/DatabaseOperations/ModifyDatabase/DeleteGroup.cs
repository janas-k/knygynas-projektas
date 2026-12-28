using System.Data.SQLite;

public class DeleteGroup : ModifyDatabase
{
    private string _groupName;
    public DeleteGroup(string name)
    {
        _groupName = name;
        _SQLQuery = "DELETE FROM grupes WHERE pavadinimas = @groupName;" +
                    "UPDATE vartotojai SET grupe = NULL WHERE grupe = @groupName";
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@groupName", _groupName);
        command.ExecuteNonQuery();
    }
}
