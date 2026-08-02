using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masar.Persistence.Migrations.MasarDb
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    Admin_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FullName = table.Column<string>(type: "VarChar(50)", maxLength: 50, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Addresses_Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Addresses_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Addresses_Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountStatus = table.Column<int>(type: "int", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonalPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.Admin_Id);
                });

            migrationBuilder.CreateTable(
                name: "Caregivers",
                columns: table => new
                {
                    Cav_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FullName = table.Column<string>(type: "VarChar(50)", maxLength: 50, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Addresses_Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Addresses_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Addresses_Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountStatus = table.Column<int>(type: "int", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonalPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Caregivers", x => x.Cav_Id);
                });

            migrationBuilder.CreateTable(
                name: "DriverRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ModelCar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LicensePlate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YearModel = table.Column<int>(type: "int", nullable: false),
                    VehicleType = table.Column<int>(type: "int", nullable: false),
                    Licences = table.Column<double>(type: "float", nullable: false),
                    ExpireYear = table.Column<int>(type: "int", nullable: false),
                    DrivingExperience = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rating = table.Column<float>(type: "real", nullable: false),
                    PersonalPhoto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoCar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CarLicensePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DriveLicensePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrugTestPhoto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CriminalRecord = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DriverRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Drivers",
                columns: table => new
                {
                    Driver_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelCar = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LicensePlate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Rating = table.Column<float>(type: "real", nullable: false),
                    YearModel = table.Column<int>(type: "int", nullable: false),
                    VehicleType = table.Column<int>(type: "int", nullable: false),
                    DrivingExperience = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoCar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonalPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrugTestPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpireYear = table.Column<int>(type: "int", nullable: false),
                    Licences = table.Column<double>(type: "float", nullable: false),
                    CriminalRecord = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CarLicensePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DriveLicensePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Addresses_Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Addresses_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Addresses_Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountStatus = table.Column<int>(type: "int", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drivers", x => x.Driver_Id);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyContacts",
                columns: table => new
                {
                    Contact_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsPrimaryFlag = table.Column<bool>(type: "bit", nullable: false),
                    Phone = table.Column<string>(type: "VarChar(11)", maxLength: 11, nullable: false),
                    Relation = table.Column<string>(type: "VarChar(50)", maxLength: 50, nullable: true),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyContacts", x => x.Contact_Id);
                });

            migrationBuilder.CreateTable(
                name: "EndUsers",
                columns: table => new
                {
                    EndUser_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Vision_Level = table.Column<int>(type: "int", nullable: false),
                    SurfacePreference = table.Column<int>(type: "int", nullable: false),
                    Hearing_Level = table.Column<int>(type: "int", nullable: false),
                    MobilityMode = table.Column<int>(type: "int", nullable: false),
                    SlopeTolerance = table.Column<int>(type: "int", nullable: false),
                    LightingPreference = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FullName = table.Column<string>(type: "VarChar(50)", maxLength: 50, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Addresses_Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Addresses_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Addresses_Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountStatus = table.Column<int>(type: "int", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonalPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EndUsers", x => x.EndUser_Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    Sent_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    TargetId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiverId = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CaregiverInvites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EndUserId = table.Column<int>(type: "int", nullable: false),
                    CaregiverId = table.Column<int>(type: "int", nullable: false),
                    Relation = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaregiverInvites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaregiverInvites_Caregivers_CaregiverId",
                        column: x => x.CaregiverId,
                        principalTable: "Caregivers",
                        principalColumn: "Cav_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaregiverInvites_EndUsers_EndUserId",
                        column: x => x.EndUserId,
                        principalTable: "EndUsers",
                        principalColumn: "EndUser_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LiveShareds",
                columns: table => new
                {
                    EndUser_Id = table.Column<int>(type: "int", nullable: false),
                    Cav_Id = table.Column<int>(type: "int", nullable: false),
                    Relation = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiveShareds", x => new { x.Cav_Id, x.EndUser_Id });
                    table.ForeignKey(
                        name: "FK_LiveShareds_Caregivers_Cav_Id",
                        column: x => x.Cav_Id,
                        principalTable: "Caregivers",
                        principalColumn: "Cav_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LiveShareds_EndUsers_EndUser_Id",
                        column: x => x.EndUser_Id,
                        principalTable: "EndUsers",
                        principalColumn: "EndUser_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    Report_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeverityLevel = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    ReportStatus = table.Column<int>(type: "int", nullable: false),
                    Admin_Id = table.Column<int>(type: "int", nullable: true),
                    EndUser_Id = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Report_Id);
                    table.CheckConstraint("CheckReportValid", "Len(Description) >= 10");
                    table.ForeignKey(
                        name: "FK_Reports_Admins_Admin_Id",
                        column: x => x.Admin_Id,
                        principalTable: "Admins",
                        principalColumn: "Admin_Id");
                    table.ForeignKey(
                        name: "FK_Reports_EndUsers_EndUser_Id",
                        column: x => x.EndUser_Id,
                        principalTable: "EndUsers",
                        principalColumn: "EndUser_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SOS_Alerts",
                columns: table => new
                {
                    SOS_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(15,7)", precision: 15, scale: 7, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(15,7)", precision: 15, scale: 7, nullable: false),
                    SOS_Status = table.Column<int>(type: "int", nullable: false),
                    EndUser_Id = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SOS_Alerts", x => x.SOS_Id);
                    table.ForeignKey(
                        name: "FK_SOS_Alerts_EndUsers_EndUser_Id",
                        column: x => x.EndUser_Id,
                        principalTable: "EndUsers",
                        principalColumn: "EndUser_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EndUserId = table.Column<int>(type: "int", nullable: false),
                    DriverId = table.Column<int>(type: "int", nullable: true),
                    Rating = table.Column<double>(type: "float", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PickupLatitude = table.Column<double>(type: "float", nullable: false),
                    PickupLongitude = table.Column<double>(type: "float", nullable: false),
                    PickupAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DropoffLatitude = table.Column<double>(type: "float", nullable: false),
                    DropoffLongitude = table.Column<double>(type: "float", nullable: false),
                    DropoffAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstimatedPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DistanceInKm = table.Column<double>(type: "float", nullable: true),
                    DurationInMinutes = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AcceptedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobilityMode = table.Column<int>(type: "int", nullable: false),
                    TripType = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trips_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Drivers",
                        principalColumn: "Driver_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Trips_EndUsers_EndUserId",
                        column: x => x.EndUserId,
                        principalTable: "EndUsers",
                        principalColumn: "EndUser_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "User_Emergancies",
                columns: table => new
                {
                    Emerg_Id = table.Column<int>(type: "int", nullable: false),
                    EndUser_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User_Emergancies", x => x.Emerg_Id);
                    table.ForeignKey(
                        name: "FK_User_Emergancies_EmergencyContacts_Emerg_Id",
                        column: x => x.Emerg_Id,
                        principalTable: "EmergencyContacts",
                        principalColumn: "Contact_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_User_Emergancies_EndUsers_EndUser_Id",
                        column: x => x.EndUser_Id,
                        principalTable: "EndUsers",
                        principalColumn: "EndUser_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Base_Alert<Admin>",
                columns: table => new
                {
                    SOS_Alert_Id = table.Column<int>(type: "int", nullable: false),
                    Resolver_Id = table.Column<int>(type: "int", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Base_Alert<Admin>", x => x.SOS_Alert_Id);
                    table.ForeignKey(
                        name: "FK_Base_Alert<Admin>_Admins_Resolver_Id",
                        column: x => x.Resolver_Id,
                        principalTable: "Admins",
                        principalColumn: "Admin_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Base_Alert<Admin>_SOS_Alerts_SOS_Alert_Id",
                        column: x => x.SOS_Alert_Id,
                        principalTable: "SOS_Alerts",
                        principalColumn: "SOS_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Base_Alert<Caregiver>",
                columns: table => new
                {
                    SOS_Alert_Id = table.Column<int>(type: "int", nullable: false),
                    Resolver_Id = table.Column<int>(type: "int", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Base_Alert<Caregiver>", x => x.SOS_Alert_Id);
                    table.ForeignKey(
                        name: "FK_Base_Alert<Caregiver>_Caregivers_Resolver_Id",
                        column: x => x.Resolver_Id,
                        principalTable: "Caregivers",
                        principalColumn: "Cav_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Base_Alert<Caregiver>_SOS_Alerts_SOS_Alert_Id",
                        column: x => x.SOS_Alert_Id,
                        principalTable: "SOS_Alerts",
                        principalColumn: "SOS_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Base_Alert<Admin>_Resolver_Id",
                table: "Base_Alert<Admin>",
                column: "Resolver_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Base_Alert<Caregiver>_Resolver_Id",
                table: "Base_Alert<Caregiver>",
                column: "Resolver_Id");

            migrationBuilder.CreateIndex(
                name: "IX_CaregiverInvites_CaregiverId",
                table: "CaregiverInvites",
                column: "CaregiverId");

            migrationBuilder.CreateIndex(
                name: "IX_CaregiverInvites_EndUserId",
                table: "CaregiverInvites",
                column: "EndUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveShareds_EndUser_Id",
                table: "LiveShareds",
                column: "EndUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_Admin_Id",
                table: "Reports",
                column: "Admin_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_EndUser_Id",
                table: "Reports",
                column: "EndUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_SOS_Alerts_EndUser_Id",
                table: "SOS_Alerts",
                column: "EndUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_DriverId",
                table: "Trips",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_EndUserId",
                table: "Trips",
                column: "EndUserId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Emergancies_EndUser_Id",
                table: "User_Emergancies",
                column: "EndUser_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Base_Alert<Admin>");

            migrationBuilder.DropTable(
                name: "Base_Alert<Caregiver>");

            migrationBuilder.DropTable(
                name: "CaregiverInvites");

            migrationBuilder.DropTable(
                name: "DriverRequests");

            migrationBuilder.DropTable(
                name: "LiveShareds");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "Trips");

            migrationBuilder.DropTable(
                name: "User_Emergancies");

            migrationBuilder.DropTable(
                name: "SOS_Alerts");

            migrationBuilder.DropTable(
                name: "Caregivers");

            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "Drivers");

            migrationBuilder.DropTable(
                name: "EmergencyContacts");

            migrationBuilder.DropTable(
                name: "EndUsers");
        }
    }
}
