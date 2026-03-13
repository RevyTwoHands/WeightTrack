using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WeightTrack.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aliments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Marque = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    CodeBarre = table.Column<string>(type: "TEXT", nullable: true),
                    CaloriesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    ProteinesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    GlucidesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    LipidesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    FibresPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    AcidesGrasSaturesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    SucresPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    SelPour100g = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aliments", x => x.Id);
                    table.CheckConstraint("CK_Aliment_Marque_CodeBarre", "[CodeBarre] IS NOT NULL OR [Marque] IS NULL");
                });

            migrationBuilder.CreateTable(
                name: "JournalEntity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Date = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalEntity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Repas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TypeRepas = table.Column<int>(type: "INTEGER", nullable: false),
                    JournalId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Repas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Repas_JournalEntity_JournalId",
                        column: x => x.JournalId,
                        principalTable: "JournalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RepasAliments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RepasId = table.Column<int>(type: "INTEGER", nullable: false),
                    AlimentId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuantiteGrammes = table.Column<decimal>(type: "TEXT", nullable: false),
                    CaloriesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    ProteinesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    GlucidesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    LipidesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    FibresPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    AcidesGrasSaturesPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    SucresPour100g = table.Column<decimal>(type: "TEXT", nullable: false),
                    SelPour100g = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepasAliments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RepasAliments_Aliments_AlimentId",
                        column: x => x.AlimentId,
                        principalTable: "Aliments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RepasAliments_Repas_RepasId",
                        column: x => x.RepasId,
                        principalTable: "Repas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Aliments_CodeBarre",
                table: "Aliments",
                column: "CodeBarre",
                unique: true,
                filter: "[CodeBarre] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Aliments_Nom",
                table: "Aliments",
                column: "Nom",
                unique: true,
                filter: "[CodeBarre] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntity_Date",
                table: "JournalEntity",
                column: "Date",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Repas_JournalId_TypeRepas",
                table: "Repas",
                columns: new[] { "JournalId", "TypeRepas" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RepasAliments_AlimentId_RepasId",
                table: "RepasAliments",
                columns: new[] { "AlimentId", "RepasId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RepasAliments_RepasId",
                table: "RepasAliments",
                column: "RepasId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RepasAliments");

            migrationBuilder.DropTable(
                name: "Aliments");

            migrationBuilder.DropTable(
                name: "Repas");

            migrationBuilder.DropTable(
                name: "JournalEntity");
        }
    }
}
