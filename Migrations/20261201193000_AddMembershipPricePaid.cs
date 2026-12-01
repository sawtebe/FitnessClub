using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessClub.Migrations
{
    /// <inheritdoc />
    public partial class AddMembershipPricePaid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "PricePaid",
                table: "Memberships",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            // Для уже проданных абонементов фиксируем цену из справочника типов
            migrationBuilder.Sql(
                "UPDATE Memberships SET PricePaid = COALESCE((SELECT Price FROM MembershipTypes WHERE MembershipTypes.Id = Memberships.MembershipTypeId), 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PricePaid",
                table: "Memberships");
        }
    }
}
