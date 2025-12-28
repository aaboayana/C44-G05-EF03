using DatabaseFirst.Context;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst;

class Program
{
    static void Main(string[] args)
    {

        using MyDbContext dbContext = new MyDbContext();

        #region RunSqlRow

        // var res = dbContext.Books.FromSql($"select * from book ").ToList();
        //
        // foreach (var r in res)
        // {
        //     Console.WriteLine(r.Title);
        // }
        //
        // string sf = "A1";
        // res = dbContext.Books.FromSqlInterpolated($"SELECT * FROM Book b WHERE b.Shelf_code={sf}").ToList();
        // int catid = 1;
        // res = dbContext.Books.FromSqlRaw($"SELECT * FROM Book b WHERE b.Cat_id={0}",catid).ToList();


        // string Title = "C#";
        // int CatId = 1;
        // int PublisherId = 3;
        // string ShelfCode = "A2";
       
        
        //         
        //         int rowAffected=dbContext.Database.ExecuteSqlInterpolated($@"
        //             insert into Book(Title,Cat_id,Publisher_id,Shelf_code)
        //             values ({Title},{CatId},{PublisherId},{ShelfCode})
        // ");
        //
        //         Console.WriteLine(rowAffected);


        // var res = dbContext.Database.ExecuteSql($"delete from Book where Id=25");
        // res = dbContext.Database.ExecuteSqlRaw($"delete from Book where Id={0}",5);
        // res = dbContext.Database.ExecuteSqlInterpolated($"delete from Book where Id={0}");
        

        #endregion

        #region SP

        // var res = dbContext.Books.FromSqlInterpolated($"exec GetBooksByCategory {1}").ToList();
        //
        // foreach (var book in res)
        // {
        //     Console.WriteLine(book.Title);
        // }

        #endregion

        #region View

        // var res = dbContext.BookWithCatAndPublisher.Where(x => x.PublisherName = "Faisal");

        #endregion
    }
}