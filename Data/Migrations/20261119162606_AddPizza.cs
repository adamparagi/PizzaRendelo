using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PizzaRendelo.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPizza : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pizzas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Price = table.Column<int>(type: "INTEGER", nullable: false),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pizzas", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Pizzas",
                columns: new[] { "Id", "Description", "IsAvailable", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Paradicsomszósz, mozzarella, friss bazsalikom", true, "Margherita", 2490 },
                    { 2, "Paradicsomszósz, mozzarella, főtt sonka", true, "Sonkás", 2790 },
                    { 3, "Paradicsomszósz, mozzarella, sonka, gomba, kukorica", true, "Songoku", 2990 },
                    { 4, "Paradicsomszósz, mozzarella, sonka, ananász", true, "Hawaii", 2990 },
                    { 5, "Paradicsomszósz, mozzarella, csípős pepperoni szalámi", true, "Pepperoni", 3190 },
                    { 6, "Tejfölös alap, mozzarella, trappista, gorgonzola, parmezán", true, "Négysajtos", 3290 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pizzas");
        }
    }
}
