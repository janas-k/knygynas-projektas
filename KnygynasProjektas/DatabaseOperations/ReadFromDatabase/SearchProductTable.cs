using System.Data.SQLite;

public class SearchProductTable : ReadFromDatabase<ProductInfo>
{
    public SearchProductTable(string pattern)
    {
        _SQLQuery = $"SELECT * FROM knygos WHERE (autorius LIKE \"%{pattern}%\") " +
                    $"OR (pavadinimas LIKE \"%{pattern}%\")";
    }

    protected override List<ProductInfo> ReadData(SQLiteCommand command)
    {
        try
        {
            using (SQLiteDataReader MyReader = command.ExecuteReader())
            {
                while (MyReader.Read())
                {
                    ProductInfo book = new ProductInfo();

                    book.ID = Convert.ToInt32(MyReader["id"]);
                    book.Name = MyReader["pavadinimas"].ToString();
                    book.Author = MyReader["autorius"].ToString();
                    book.Price = Convert.ToDouble(MyReader["kaina"]);
                    book.Amount = Convert.ToInt32(MyReader["kiekis"]);
                    book.Pages = Convert.ToInt32(MyReader["puslapiai"]);
                    book.Year = Convert.ToInt32(MyReader["metai"]);
                    book.Language = MyReader["kalba"].ToString();
                    book.ISBN = Convert.ToInt64(MyReader["ISBN"]);
                    book.Description = MyReader["aprasymas"].ToString();


                    _dataFromDB.Add(book);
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
