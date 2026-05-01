using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace G_NET_9_EF02.Migrations
{
    /// <inheritdoc />
    public partial class attendeeBadgeRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Badges_AttendeeId",
                table: "Badges",
                column: "AttendeeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Badges_Attendees_AttendeeId",
                table: "Badges",
                column: "AttendeeId",
                principalTable: "Attendees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Badges_Attendees_AttendeeId",
                table: "Badges");

            migrationBuilder.DropIndex(
                name: "IX_Badges_AttendeeId",
                table: "Badges");
        }
    }
}
