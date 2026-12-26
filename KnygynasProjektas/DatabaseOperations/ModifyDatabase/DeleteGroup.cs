using System.Data.SQLite;

public class DeleteGroup : ModifyDatabase
{
    private string _groupName;
    public DeleteGroup(string name)
    {
        _groupName = name;
        _SQLQuery = @$" DROP TABLE {name};
                        DELETE FROM grupes WHERE pavadinimas = @groupName";
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@groupName", _groupName);
        command.ExecuteNonQuery();
    }
}
