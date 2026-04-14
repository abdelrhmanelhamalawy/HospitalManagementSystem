using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalMS.Migrations
{
    /// <inheritdoc />
    public partial class ediiiiit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appoinments_Doctors_doctorsId",
                table: "Appoinments");

            migrationBuilder.DropIndex(
                name: "IX_Appoinments_doctorsId",
                table: "Appoinments");

            migrationBuilder.DropColumn(
                name: "doctorsId",
                table: "Appoinments");

            migrationBuilder.CreateIndex(
                name: "IX_Appoinments_DoctorId",
                table: "Appoinments",
                column: "DoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appoinments_Doctors_DoctorId",
                table: "Appoinments",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appoinments_Doctors_DoctorId",
                table: "Appoinments");

            migrationBuilder.DropIndex(
                name: "IX_Appoinments_DoctorId",
                table: "Appoinments");

            migrationBuilder.AddColumn<int>(
                name: "doctorsId",
                table: "Appoinments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Appoinments_doctorsId",
                table: "Appoinments",
                column: "doctorsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appoinments_Doctors_doctorsId",
                table: "Appoinments",
                column: "doctorsId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
