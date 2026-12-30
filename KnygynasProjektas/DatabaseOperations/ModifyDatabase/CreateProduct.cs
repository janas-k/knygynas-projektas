using System.Data.SQLite;
using static System.Net.Mime.MediaTypeNames;

public class CreateProduct : ModifyDatabase
{
    private ProductInfo _book;

    public CreateProduct(ProductInfo book, string mode)
    {
        _book = book;
        _SQLQuery = mode switch
        {
            "create" => "INSERT INTO knygos " +
            "(pavadinimas,autorius,kaina,kiekis,puslapiai,metai,kalba,ISBN,aprasymas,paveikslelis) " +
            "VALUES (@name,@author,@price,@amount,@pages,@year,@language,@isbn,@description,@picture)",

            "update" => "UPDATE knygos SET " +
            "pavadinimas = @name," +
            "autorius = @author," +
            "kaina = @price," +
            "kiekis = @amount," +
            "puslapiai = @pages," +
            "metai = @year," +
            "kalba = @language," +
            "ISBN = @isbn," +
            "aprasymas = @description," +
            "paveikslelis = @picture " +
            "WHERE id = @id"
        };
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@id", _book.ID);
        command.Parameters.AddWithValue("@name", _book.Name);
        command.Parameters.AddWithValue("@author", _book.Author);
        command.Parameters.AddWithValue("@price", _book.Price);
        command.Parameters.AddWithValue("@amount", _book.Amount);
        command.Parameters.AddWithValue("@pages", _book.Pages);
        command.Parameters.AddWithValue("@year", _book.Year);
        command.Parameters.AddWithValue("@language", _book.Language);
        command.Parameters.AddWithValue("@isbn", _book.ISBN);
        command.Parameters.AddWithValue("@description", _book.Description);
        //command.Parameters.AddWithValue("@picture", _book.Picture);

        SQLiteParameter pictureParam = new SQLiteParameter("@picture", System.Data.DbType.Binary);
        pictureParam.Value = _book.Picture;
        command.Parameters.Add(pictureParam);

        command.ExecuteNonQuery();
    }
}