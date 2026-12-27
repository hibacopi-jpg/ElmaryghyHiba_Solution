using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElmaryghyHiba_MVC.Migrations
{
    /// <inheritdoc />
    public partial class QrPersonnelEtHistorique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "JetonHash",
                table: "TokensActivation",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "JetonHash",
                table: "QrCodes",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "JetonChiffre",
                table: "QrCodes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_TokensActivation_JetonHash",
                table: "TokensActivation",
                column: "JetonHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QrCodes_JetonHash",
                table: "QrCodes",
                column: "JetonHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Acces_DateHeure",
                table: "Acces",
                column: "DateHeure");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TokensActivation_JetonHash",
                table: "TokensActivation");

            migrationBuilder.DropIndex(
                name: "IX_QrCodes_JetonHash",
                table: "QrCodes");

            migrationBuilder.DropIndex(
                name: "IX_Acces_DateHeure",
                table: "Acces");

            migrationBuilder.DropColumn(
                name: "JetonChiffre",
                table: "QrCodes");

            migrationBuilder.AlterColumn<string>(
                name: "JetonHash",
                table: "TokensActivation",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "JetonHash",
                table: "QrCodes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);
        }
    }
}
