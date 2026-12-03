using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rastro.API.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Citizens_AddInitialTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CitizenProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Municipality = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReferenceZone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SkillsSummary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Availability = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AcceptsPrivacyPolicy = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PolicyAcceptedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CitizenProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CitizenProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CitizenReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrackingCode = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReporterUserId = table.Column<int>(type: "int", nullable: false),
                    AssignedOrganizationId = table.Column<int>(type: "int", nullable: true),
                    ReviewerUserId = table.Column<int>(type: "int", nullable: true),
                    IncidentType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    ObservedSpeciesText = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EstimatedCount = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    ObservedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Municipality = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GeneralZone = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ExactAddressReference = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    ContactPhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "received"),
                    PublicResolutionSummary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReviewedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CitizenReports", x => x.Id);
                    table.CheckConstraint("CK_CitizenReports_CoordinatesPair", "([Latitude] IS NULL AND [Longitude] IS NULL) OR ([Latitude] IS NOT NULL AND [Longitude] IS NOT NULL)");
                    table.CheckConstraint("CK_CitizenReports_EstimatedCount", "[EstimatedCount] >= 1");
                    table.CheckConstraint("CK_CitizenReports_IncidentType", "[IncidentType] IN ('injured', 'trapped', 'abandoned', 'at_risk', 'urban_sighting', 'trafficking', 'other')");
                    table.CheckConstraint("CK_CitizenReports_Latitude", "[Latitude] IS NULL OR ([Latitude] >= -90 AND [Latitude] <= 90)");
                    table.CheckConstraint("CK_CitizenReports_Longitude", "[Longitude] IS NULL OR ([Longitude] >= -180 AND [Longitude] <= 180)");
                    table.CheckConstraint("CK_CitizenReports_Status", "[Status] IN ('received', 'in_review', 'needs_info', 'derived', 'accepted', 'linked', 'resolved', 'rejected', 'cancelled')");
                    table.ForeignKey(
                        name: "FK_CitizenReports_Organizations_AssignedOrganizationId",
                        column: x => x.AssignedOrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CitizenReports_Users_ReporterUserId",
                        column: x => x.ReporterUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CitizenReports_Users_ReviewerUserId",
                        column: x => x.ReviewerUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ParticipationRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitizenUserId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    ReviewedByUserId = table.Column<int>(type: "int", nullable: true),
                    ReferenceType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "general"),
                    ReferenceId = table.Column<int>(type: "int", nullable: true),
                    ReferenceKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "general"),
                    ReferenceTitleSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    InterestArea = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    Availability = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "pending"),
                    OrganizationResponse = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReviewedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParticipationRequests", x => x.Id);
                    table.CheckConstraint("CK_ParticipationRequests_ReferenceType", "[ReferenceType] IN ('general', 'campaign', 'need')");
                    table.CheckConstraint("CK_ParticipationRequests_Status", "[Status] IN ('pending', 'in_review', 'approved', 'rejected', 'cancelled')");
                    table.ForeignKey(
                        name: "FK_ParticipationRequests_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParticipationRequests_Users_CitizenUserId",
                        column: x => x.CitizenUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParticipationRequests_Users_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportEvidences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportId = table.Column<int>(type: "int", nullable: false),
                    UploadedByUserId = table.Column<int>(type: "int", nullable: false),
                    StoredFileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportEvidences", x => x.Id);
                    table.CheckConstraint("CK_ReportEvidences_ContentType", "[ContentType] IN ('image/jpeg', 'image/png', 'image/webp')");
                    table.CheckConstraint("CK_ReportEvidences_SizeBytes", "[SizeBytes] > 0 AND [SizeBytes] <= 5242880");
                    table.ForeignKey(
                        name: "FK_ReportEvidences_CitizenReports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "CitizenReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportEvidences_Users_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportStatusHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportId = table.Column<int>(type: "int", nullable: false),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: false),
                    TargetOrganizationId = table.Column<int>(type: "int", nullable: true),
                    PreviousStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    NewStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PublicComment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    InternalComment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ChangedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportStatusHistories", x => x.Id);
                    table.CheckConstraint("CK_ReportStatusHistories_NewStatus", "[NewStatus] IN ('received', 'in_review', 'needs_info', 'derived', 'accepted', 'linked', 'resolved', 'rejected', 'cancelled')");
                    table.ForeignKey(
                        name: "FK_ReportStatusHistories_CitizenReports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "CitizenReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportStatusHistories_Organizations_TargetOrganizationId",
                        column: x => x.TargetOrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportStatusHistories_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CitizenProfiles_UserId",
                table: "CitizenProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CitizenReports_AssignedOrganizationId_Status",
                table: "CitizenReports",
                columns: new[] { "AssignedOrganizationId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_CitizenReports_ReporterUserId_CreatedAtUtc",
                table: "CitizenReports",
                columns: new[] { "ReporterUserId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CitizenReports_ReviewerUserId",
                table: "CitizenReports",
                column: "ReviewerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CitizenReports_Status_CreatedAtUtc",
                table: "CitizenReports",
                columns: new[] { "Status", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CitizenReports_TrackingCode",
                table: "CitizenReports",
                column: "TrackingCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParticipationRequests_CitizenUserId_CreatedAtUtc",
                table: "ParticipationRequests",
                columns: new[] { "CitizenUserId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ParticipationRequests_CitizenUserId_OrganizationId_ReferenceKey",
                table: "ParticipationRequests",
                columns: new[] { "CitizenUserId", "OrganizationId", "ReferenceKey" },
                unique: true,
                filter: "[Status] IN ('pending', 'in_review')");

            migrationBuilder.CreateIndex(
                name: "IX_ParticipationRequests_OrganizationId_Status",
                table: "ParticipationRequests",
                columns: new[] { "OrganizationId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ParticipationRequests_ReviewedByUserId",
                table: "ParticipationRequests",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportEvidences_ReportId",
                table: "ReportEvidences",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportEvidences_UploadedByUserId",
                table: "ReportEvidences",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportStatusHistories_ChangedByUserId",
                table: "ReportStatusHistories",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportStatusHistories_ReportId_ChangedAtUtc",
                table: "ReportStatusHistories",
                columns: new[] { "ReportId", "ChangedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ReportStatusHistories_TargetOrganizationId",
                table: "ReportStatusHistories",
                column: "TargetOrganizationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CitizenProfiles");

            migrationBuilder.DropTable(
                name: "ParticipationRequests");

            migrationBuilder.DropTable(
                name: "ReportEvidences");

            migrationBuilder.DropTable(
                name: "ReportStatusHistories");

            migrationBuilder.DropTable(
                name: "CitizenReports");
        }
    }
}
