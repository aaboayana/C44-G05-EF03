using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DatabaseFirst.Migrations
{
    /// <inheritdoc />
    public partial class AddBookWithPublisherWithCatViewsecond : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE VIEW BookWithCatndPublisher
                                AS
                                SELECT b.Title BookTitle,p.Name PublisherName,c.Cat_name CategoryName
                                from Book b,Publisher p,Category c
                                WHERE b.Cat_id=c.Id and b.Publisher_id=p.Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Drop View BookWithCatndPublisher");
        }
    }
}
