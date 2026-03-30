using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Practice1.Migrations
{
    /// <inheritdoc />
    public partial class extend_identitytable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
            name: "City",
            table: "AspNetUsers",
            nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
           name: "City",
           table: "AspNetUsers");
        }
    }
}
