using System.Data.SQLite;

public abstract class ModifyDatabase
{
    protected string _SQLQuery { get; set; }
    public void Execute()
    {
        using (SQLiteConnection SQLiteConnection = new SQLiteConnection(DBFile.ConnectionString))
        {
            SQLiteConnection.Open();

            using (SQLiteCommand command = new SQLiteCommand(_SQLQuery, SQLiteConnection))
            {
                RunCommand(command);
            }
        }
    }
    protected abstract void RunCommand(SQLiteCommand command);
}
