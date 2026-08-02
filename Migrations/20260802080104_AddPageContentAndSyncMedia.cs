using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EISAdvisors.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddPageContentAndSyncMedia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Medias table already exists (created by the earlier AddMediaTable migration, already
            // applied live). Only DbContext/snapshot were out of sync with it, so no schema change
            // is needed here for Medias itself.

            migrationBuilder.AddColumn<string>(
                name: "TitleAr",
                table: "Videos",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            // PageMedias (created by AddPageMediaTable) is superseded by PageContents below.
            migrationBuilder.DropTable(
                name: "PageMedias");

            migrationBuilder.CreateTable(
                name: "PageContents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PageKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectionKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ItemIndex = table.Column<int>(type: "int", nullable: false),
                    FieldKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContentType = table.Column<int>(type: "int", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ValueEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ValueAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MediaId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PageContents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PageContents_Medias_MediaId",
                        column: x => x.MediaId,
                        principalTable: "Medias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PageContents_MediaId",
                table: "PageContents",
                column: "MediaId");

            migrationBuilder.CreateIndex(
                name: "IX_PageContents_PageKey_SectionKey_ItemIndex_FieldKey",
                table: "PageContents",
                columns: new[] { "PageKey", "SectionKey", "ItemIndex", "FieldKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PageContents");

            migrationBuilder.CreateTable(
                name: "PageMedias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PageName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SectionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayLabel = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MediaId = table.Column<int>(type: "int", nullable: true),
                    DefaultMediaPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MediaType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PageMedias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PageMedias_Medias_MediaId",
                        column: x => x.MediaId,
                        principalTable: "Medias",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PageMedias_MediaId",
                table: "PageMedias",
                column: "MediaId");

            migrationBuilder.DropColumn(
                name: "TitleAr",
                table: "Videos");
        }
    }
}
