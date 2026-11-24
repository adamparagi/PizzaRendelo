using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PizzaRendelo.Data.Migrations
{
    /// <inheritdoc />
    public partial class PizzaKepek : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageFileName",
                table: "Pizzas",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageFileName" },
                values: new object[] { "Paradicsomszósz, mozzarella, oregánó", "margherita.jpg" });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageFileName", "Name", "Price" },
                values: new object[] { "Paradicsomszósz, mozzarella, sonka, gomba", "prosciutto-funghi.jpg", "Prosciutto Funghi", 2990 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "ImageFileName", "Name", "Price" },
                values: new object[] { "BBQ szósz, mozzarella, színes kaliforniai paprika, lilahagyma", "texas-bbq.jpg", "Texas BBQ", 3390 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageFileName",
                value: "hawaii.jpg");

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageFileName",
                value: "pepperoni.jpg");

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "ImageFileName", "Name", "Price" },
                values: new object[] { "Paradicsomszósz, mozzarella, gomba, kaliforniai paprika, lilahagyma, fekete olívabogyó", "vegetarianus.jpg", "Vegetáriánus", 2890 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageFileName",
                table: "Pizzas");

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Paradicsomszósz, mozzarella, friss bazsalikom");

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "Paradicsomszósz, mozzarella, főtt sonka", "Sonkás", 2790 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "Paradicsomszósz, mozzarella, sonka, gomba, kukorica", "Songoku", 2990 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "Name", "Price" },
                values: new object[] { "Tejfölös alap, mozzarella, trappista, gorgonzola, parmezán", "Négysajtos", 3290 });
        }
    }
}
