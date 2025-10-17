using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace CandidateSelection.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add Admin Users
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "FullName", "Login", "Password" },
                values: new object[,]
                {
                    { Guid.NewGuid(), "Admin User 1", "admin1", "admin1" }, // In a real app, hash this password
                    { Guid.NewGuid(), "Admin User 2", "admin2", "admin2" }  // In a real app, hash this password
                });

            // Add CandidateData
            var candidateData1Id = Guid.NewGuid();
            var candidateData2Id = Guid.NewGuid();
            var employeeData1Id = Guid.NewGuid();

            migrationBuilder.InsertData(
                table: "CandidateDatas",
                columns: new[] { "Id", "FirstName", "LastName", "MiddleName", "Email", "PhoneNumber", "Country", "DateOfBirth" },
                values: new object[,]
                {
                    { candidateData1Id, "John", "Doe", "M", "john.doe@example.com", "1234567890", "USA", new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                    { candidateData2Id, "Jane", "Smith", "F", "jane.smith@example.com", "0987654321", "Canada", new DateTime(1992, 2, 2, 0, 0, 0, DateTimeKind.Utc) },
                    { employeeData1Id, "Peter", "Jones", "K", "peter.jones@example.com", "5555555555", "UK", new DateTime(1988, 3, 3, 0, 0, 0, DateTimeKind.Utc) }
                });

            // Add Candidates
            migrationBuilder.InsertData(
                table: "Candidates",
                columns: new[] { "Id", "CandidateDataId", "LastUpdatedAt", "Schedule" },
                values: new object[,]
                {
                    { Guid.NewGuid(), candidateData1Id, DateTime.UtcNow, 0 /* Office */ },
                    { Guid.NewGuid(), candidateData2Id, DateTime.UtcNow, 2 /* Remote */ }
                });

            // Add Employee
            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CandidateDataId", "HireDate" },
                values: new object[] { Guid.NewGuid(), employeeData1Id, DateTime.UtcNow });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // You might want to add code here to remove the seeded data if you rollback the migration
        }
    }
}