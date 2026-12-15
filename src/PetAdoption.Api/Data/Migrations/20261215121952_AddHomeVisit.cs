using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetAdoption.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeVisit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "VisitDate",
                table: "Placements",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VisitNote",
                table: "Placements",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VisitResult",
                table: "Placements",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VisitDate",
                table: "Placements");

            migrationBuilder.DropColumn(
                name: "VisitNote",
                table: "Placements");

            migrationBuilder.DropColumn(
                name: "VisitResult",
                table: "Placements");
        }
    }
}
