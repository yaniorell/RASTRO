using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rastro.API.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Animals_AddSpeciesAnimalsHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Species",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CommonName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ScientificName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Species", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Animals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    SpeciesId = table.Column<int>(type: "int", nullable: true),
                    InternalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Sex = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ApproximateAge = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AdmissionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AdmissionOrigin = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RescueDescription = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    GeneralStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsVoided = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    VoidReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VoidedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VoidedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animals", x => x.Id);
                    table.CheckConstraint("CK_Animals_GeneralStatus", "[GeneralStatus] IN ('bajo_gestion', 'en_rehabilitacion', 'liberado', 'trasladado', 'permanente', 'fallecido')");
                    table.CheckConstraint("CK_Animals_Sex", "[Sex] IN ('macho', 'hembra', 'desconocido')");
                    table.CheckConstraint("CK_Animals_Void", "([IsVoided] = 0 AND [VoidReason] IS NULL AND [VoidedAtUtc] IS NULL AND [VoidedByUserId] IS NULL) OR ([IsVoided] = 1 AND [VoidReason] IS NOT NULL AND [VoidedAtUtc] IS NOT NULL AND [VoidedByUserId] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_Animals_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Animals_Species_SpeciesId",
                        column: x => x.SpeciesId,
                        principalTable: "Species",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Animals_Users_VoidedByUserId",
                        column: x => x.VoidedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnimalHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PreviousStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NewStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    EventDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnimalHistories", x => x.Id);
                    table.CheckConstraint("CK_AnimalHistories_EventType", "[EventType] IN ('status_change', 'general_event')");
                    table.CheckConstraint("CK_AnimalHistories_StatusChange", "([EventType] = 'general_event' AND [PreviousStatus] IS NULL AND [NewStatus] IS NULL) OR ([EventType] = 'status_change' AND ([PreviousStatus] IS NULL OR ([PreviousStatus] IN ('bajo_gestion', 'en_rehabilitacion', 'liberado', 'trasladado', 'permanente', 'fallecido') AND [PreviousStatus] <> [NewStatus])) AND [NewStatus] IN ('bajo_gestion', 'en_rehabilitacion', 'liberado', 'trasladado', 'permanente', 'fallecido'))");
                    table.ForeignKey(
                        name: "FK_AnimalHistories_Animals_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnimalHistories_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnimalHistories_AnimalId_EventDateUtc",
                table: "AnimalHistories",
                columns: new[] { "AnimalId", "EventDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AnimalHistories_ChangedByUserId",
                table: "AnimalHistories",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Animals_OrganizationId_GeneralStatus",
                table: "Animals",
                columns: new[] { "OrganizationId", "GeneralStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_Animals_OrganizationId_InternalCode",
                table: "Animals",
                columns: new[] { "OrganizationId", "InternalCode" },
                unique: true,
                filter: "[InternalCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Animals_OrganizationId_SpeciesId",
                table: "Animals",
                columns: new[] { "OrganizationId", "SpeciesId" });

            migrationBuilder.CreateIndex(
                name: "IX_Animals_SpeciesId",
                table: "Animals",
                column: "SpeciesId");

            migrationBuilder.CreateIndex(
                name: "IX_Animals_VoidedByUserId",
                table: "Animals",
                column: "VoidedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Species_CommonName",
                table: "Species",
                column: "CommonName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Species_IsActive",
                table: "Species",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Species_ScientificName",
                table: "Species",
                column: "ScientificName",
                unique: true,
                filter: "[ScientificName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnimalHistories");

            migrationBuilder.DropTable(
                name: "Animals");

            migrationBuilder.DropTable(
                name: "Species");
        }
    }
}
