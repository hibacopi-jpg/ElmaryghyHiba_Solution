using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElmaryghyHiba_MVC.Migrations
{
    /// <inheritdoc />
    public partial class AdaptationZone7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "PeriodeFin",
                table: "Paiements",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PeriodeDebut",
                table: "Paiements",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "AbonnementId",
                table: "Paiements",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateAnnulation",
                table: "Paiements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotifAnnulation",
                table: "Paiements",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Paiements",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Abonnement");

            migrationBuilder.AddColumn<string>(
                name: "Genre",
                table: "Adherents",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodeInconnu",
                table: "Acces",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstSimulation",
                table: "Acces",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Formule",
                table: "Abonnements",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Musculation");

            migrationBuilder.CreateTable(
                name: "DataProtectionKeys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FriendlyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Xml = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataProtectionKeys");

            migrationBuilder.DropColumn(
                name: "DateAnnulation",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "MotifAnnulation",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "Genre",
                table: "Adherents");

            migrationBuilder.DropColumn(
                name: "CodeInconnu",
                table: "Acces");

            migrationBuilder.DropColumn(
                name: "EstSimulation",
                table: "Acces");

            migrationBuilder.DropColumn(
                name: "Formule",
                table: "Abonnements");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PeriodeFin",
                table: "Paiements",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "PeriodeDebut",
                table: "Paiements",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AbonnementId",
                table: "Paiements",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
