using System.Data.SQLite;

public class CreateGroup : ModifyDatabase
{
    private string _newGroupName;
    public CreateGroup(string name)
    {
        _newGroupName = name;
        _SQLQuery = @$"
                        CREATE TABLE IF NOT EXISTS {name} 
                        (id INTEGER PRIMARY KEY AUTOINCREMENT,
                        vartotojo_id INTEGER NOT NULL UNIQUE);
                        INSERT INTO grupes (pavadinimas, nuolaida) VALUES (@groupName, 0)";
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@groupName", _newGroupName);
        command.ExecuteNonQuery();
    }
}
