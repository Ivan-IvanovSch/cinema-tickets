using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cinemaTickets.Migrations;

public partial class RefactorMoviePriceAndIdentity : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "Price", table: "Movies", type: "decimal(10,2)",
            precision: 10, scale: 2, nullable: true,
            oldClrType: typeof(double), oldType: "float", oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "FullName", table: "AspNetUsers", type: "nvarchar(max)", nullable: true);

        // Replace legacy demo image URLs; retain user-supplied image URLs.
        migrationBuilder.Sql("UPDATE [Movies] SET [ImageURL] = '/images/placeholder.png' WHERE [ImageURL] LIKE 'http://dotnethow.net/images/%'");
        migrationBuilder.Sql("UPDATE [Cinemas] SET [Logo] = '/images/placeholder.png' WHERE [Logo] LIKE 'http://dotnethow.net/images/%'");
        migrationBuilder.Sql("UPDATE [Actors] SET [ProfilePictureURL] = '/images/placeholder.png' WHERE [ProfilePictureURL] LIKE 'http://dotnethow.net/images/%'");
        migrationBuilder.Sql("UPDATE [Producers] SET [ProfilePictureURL] = '/images/placeholder.png' WHERE [ProfilePictureURL] LIKE 'http://dotnethow.net/images/%'");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "FullName", table: "AspNetUsers");
        migrationBuilder.AlterColumn<double>(
            name: "Price", table: "Movies", type: "float", nullable: true,
            oldClrType: typeof(decimal), oldType: "decimal(10,2)",
            oldPrecision: 10, oldScale: 2, oldNullable: true);
    }
}
