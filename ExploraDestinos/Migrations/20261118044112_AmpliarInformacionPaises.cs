using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExploraDestinos.Migrations
{
    /// <inheritdoc />
    public partial class AmpliarInformacionPaises : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ImagenUrl",
                table: "Paises",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Paises",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Capital",
                table: "Paises",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Continente",
                table: "Paises",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Costumbres",
                table: "Paises",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Cultura",
                table: "Paises",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
            name: "FechaRegistro",
            table: "Paises",
            type: "datetime(6)",
            nullable: false,
            defaultValue: new DateTime(2026, 11, 17, 0, 0, 0));

            migrationBuilder.AddColumn<string>(
                name: "Festividades",
                table: "Paises",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Gastronomia",
                table: "Paises",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "IdiomaOficial",
                table: "Paises",
                type: "varchar(150)",
                maxLength: 150,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Moneda",
                table: "Paises",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Patrimonio",
                table: "Paises",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Tradiciones",
                table: "Paises",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Capital",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "Continente",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "Costumbres",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "Cultura",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "FechaRegistro",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "Festividades",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "Gastronomia",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "IdiomaOficial",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "Moneda",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "Patrimonio",
                table: "Paises");

            migrationBuilder.DropColumn(
                name: "Tradiciones",
                table: "Paises");

            migrationBuilder.AlterColumn<string>(
                name: "ImagenUrl",
                table: "Paises",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Paises",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
