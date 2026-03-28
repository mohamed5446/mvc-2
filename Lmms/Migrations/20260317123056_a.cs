using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lmms.Migrations
{
    /// <inheritdoc />
    public partial class a : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookAttachment_Books_BookId",
                table: "BookAttachment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookAttachment",
                table: "BookAttachment");

            migrationBuilder.RenameTable(
                name: "BookAttachment",
                newName: "Attachments");

            migrationBuilder.RenameIndex(
                name: "IX_BookAttachment_BookId",
                table: "Attachments",
                newName: "IX_Attachments_BookId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Attachments",
                table: "Attachments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_Books_BookId",
                table: "Attachments",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachments_Books_BookId",
                table: "Attachments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Attachments",
                table: "Attachments");

            migrationBuilder.RenameTable(
                name: "Attachments",
                newName: "BookAttachment");

            migrationBuilder.RenameIndex(
                name: "IX_Attachments_BookId",
                table: "BookAttachment",
                newName: "IX_BookAttachment_BookId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookAttachment",
                table: "BookAttachment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookAttachment_Books_BookId",
                table: "BookAttachment",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
