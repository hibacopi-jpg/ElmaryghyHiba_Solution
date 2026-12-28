using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElmaryghyHiba_MVC.Migrations
{
    /// <inheritdoc />
    public partial class ParametresDeLaSalle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Horaires",
                columns: table => new
                {
                    Jour = table.Column<int>(type: "int", nullable: false),
                    Public = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Ouvre = table.Column<int>(type: "int", nullable: false),
                    Ferme = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horaires", x => x.Jour);
                });

            migrationBuilder.CreateTable(
                name: "ParametresSalle",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Telephone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TarifTaekwondo = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    TarifInscription = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParametresSalle", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Horaires");

            migrationBuilder.DropTable(
                name: "ParametresSalle");
        }
    }
}
