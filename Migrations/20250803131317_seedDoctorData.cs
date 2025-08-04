using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTask.Migrations
{
    /// <inheritdoc />
    public partial class seedDoctorData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(" insert into Doctors (Name, Specialization, Img)" +
    " values ('Randy Bourdon', 'Cardiology', 'Maecenas.mpeg');" +
    "insert into Doctors (Name, Specialization, Img)" +
    " values ('Linnet Moraleda', 'Pediatrics', 'FelisFuscePosuere.tiff');" +
    "insert into Doctors (Name, Specialization, Img) " +
    "values ('Devin Welband', 'Dermatology', 'FusceConsequatNulla.xls');" +
    "insert into Doctors (Name, Specialization, Img)" +
    " values ('Carmine Shields', 'Orthopedics', 'ProinInterdum.xls');" +
    "insert into Doctors (Name, Specialization, Img) " +
    "values ('Elmore Sauvain', 'Neurology', 'AccumsanFelisUt.avi');");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("truncate table Doctors;");
        }
    }
}
