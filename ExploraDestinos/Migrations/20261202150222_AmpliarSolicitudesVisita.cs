
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExploraDestinos.Migrations
{
    public partial class AmpliarSolicitudesVisita : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "SolicitudesVisita",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "CantidadPersonas",
                table: "SolicitudesVisita",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime?>(
                name: "FechaVisita",
                table: "SolicitudesVisita",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsuarioId",
                table: "SolicitudesVisita",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitudesVisita_UsuarioId",
                table: "SolicitudesVisita",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_SolicitudesVisita_AspNetUsers_UsuarioId",
                table: "SolicitudesVisita",
                column: "UsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SolicitudesVisita_AspNetUsers_UsuarioId",
                table: "SolicitudesVisita");

            migrationBuilder.DropIndex(
                name: "IX_SolicitudesVisita_UsuarioId",
                table: "SolicitudesVisita");

            migrationBuilder.DropColumn(
                name: "CantidadPersonas",
                table: "SolicitudesVisita");

            migrationBuilder.DropColumn(
                name: "FechaVisita",
                table: "SolicitudesVisita");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "SolicitudesVisita");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "SolicitudesVisita",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(30)",
                oldMaxLength: 30)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
