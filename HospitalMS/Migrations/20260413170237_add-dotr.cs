using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalMS.Migrations
{
    /// <inheritdoc />
    public partial class adddotr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

        migrationBuilder.Sql("insert into Doctors ( Name, Specialization, Img) values ( 'Dr Ali Ahmed', 'Cardiology', 'doctor1'); insert into Doctors ( Name, Specialization, Img) values ( 'Dr  Sayed Ali', 'Dermatology', 'doctor2'); insert into Doctors ( Name, Specialization, Img) values ( 'Dr Omar Ali', 'Pediatrics', 'doctor3'); insert into Doctors ( Name, Specialization, Img) values ( 'Dr  Ahmed Omar', 'Neurology', 'doctor4'); insert into Doctors ( Name, Specialization, Img) values ( 'Dr Hossam Taha', 'Orthopedics', 'doctor5'); insert into Doctors ( Name, Specialization, Img) values ( 'Dr Mohsen Alaa', 'Oncology', 'doctor6'); insert into Doctors ( Name, Specialization, Img) values ( 'Dr Ali Ahmed', 'Dentist', 'doctor1'); insert into Doctors ( Name, Specialization, Img) values ( 'Dr  Sayed Ali', 'Cardiology', 'doctor2'); insert into Doctors ( Name, Specialization, Img) values ( 'Dr Omar Ali', 'Dermatology', 'doctor3'); ");
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete from Doctors");

        }
    }
}
