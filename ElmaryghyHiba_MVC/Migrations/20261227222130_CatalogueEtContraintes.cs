using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElmaryghyHiba_MVC.Migrations
{
    /// <inheritdoc />
    public partial class CatalogueEtContraintes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Abonnements_TypesAbonnement_TypeAbonnementId",
                table: "Abonnements");

            migrationBuilder.AlterColumn<string>(
                name: "Libelle",
                table: "TypesAbonnement",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nom",
                table: "Activites",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_TypesAbonnement_Libelle",
                table: "TypesAbonnement",
                column: "Libelle",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Activites_Nom",
                table: "Activites",
                column: "Nom",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Abonnements_TypesAbonnement_TypeAbonnementId",
                table: "Abonnements",
                column: "TypeAbonnementId",
                principalTable: "TypesAbonnement",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Abonnements_TypesAbonnement_TypeAbonnementId",
                table: "Abonnements");

            migrationBuilder.DropIndex(
                name: "IX_TypesAbonnement_Libelle",
                table: "TypesAbonnement");

            migrationBuilder.DropIndex(
                name: "IX_Activites_Nom",
                table: "Activites");

            migrationBuilder.AlterColumn<string>(
                name: "Libelle",
                table: "TypesAbonnement",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Nom",
                table: "Activites",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddForeignKey(
                name: "FK_Abonnements_TypesAbonnement_TypeAbonnementId",
                table: "Abonnements",
                column: "TypeAbonnementId",
                principalTable: "TypesAbonnement",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
