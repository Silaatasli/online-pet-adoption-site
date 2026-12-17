using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetAdoption.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class EnforceOneOpenApplicationPerApplicant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicantEmailKey",
                table: "Applications",
                type: "text",
                nullable: false,
                defaultValue: "");

            // Existing applications get the key from their email, so the new index also covers them.
            migrationBuilder.Sql(
                "UPDATE \"Applications\" SET \"ApplicantEmailKey\" = lower(trim(\"ApplicantEmail\"));");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_AnimalId_ApplicantEmailKey_Open",
                table: "Applications",
                columns: new[] { "AnimalId", "ApplicantEmailKey" },
                unique: true,
                filter: "\"Status\" IN ('Submitted', 'UnderReview', 'OnHold')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Applications_AnimalId_ApplicantEmailKey_Open",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "ApplicantEmailKey",
                table: "Applications");
        }
    }
}
