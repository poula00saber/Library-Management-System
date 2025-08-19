using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Library_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Biography = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    BirthYear = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MembershipDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiaryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ISBN = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PublishedYear = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Books_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BorrowedBooks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    BorrowDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    ReturnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsReturned = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowedBooks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BorrowedBooks_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BorrowedBooks_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Biography", "BirthYear", "Name" },
                values: new object[,]
                {
                    { 1, "Creator of Harry Potter series", 1965, "J.K. Rowling" },
                    { 2, "Master of horror fiction", 1947, "Stephen King" },
                    { 3, "Author of 1984 and Animal Farm", 1903, "George Orwell" },
                    { 4, "Queen of mystery novels", 1890, "Agatha Christie" },
                    { 5, "Lord of the Rings author", 1892, "J.R.R. Tolkien" },
                    { 6, "English novelist", 1775, "Jane Austen" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Magical worlds and creatures", "Fantasy" },
                    { 2, "Scary stories and thrillers", "Horror" },
                    { 3, "Futuristic technology and space", "Science Fiction" },
                    { 4, "Crime and detective stories", "Mystery" },
                    { 5, "Timeless literary works", "Classic" },
                    { 6, "Love and relationships", "Romance" }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "DateOfBirth", "Email", "ExpiaryDate", "IsActive", "MembershipDate", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, new DateTime(1985, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "sarah.johnson@example.com", new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), true, new DateTime(2025, 6, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sarah Johnson", "+1 (555) 123-4567" },
                    { 2, new DateTime(1992, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "michael.chen@example.com", new DateTime(2025, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), true, new DateTime(2025, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Michael Chen", "+1 (555) 987-6543" },
                    { 3, new DateTime(1978, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "emma.rodriguez@example.com", new DateTime(2025, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), true, new DateTime(2025, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Emma Rodriguez", "+1 (555) 456-7890" },
                    { 4, new DateTime(1995, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "david.kim@example.com", new DateTime(2025, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), true, new DateTime(2025, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "David Kim", "+1 (555) 789-0123" },
                    { 5, new DateTime(1982, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "olivia.smith@example.com", new DateTime(2024, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), false, new DateTime(2024, 6, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Olivia Smith", "+1 (555) 234-5678" },
                    { 6, new DateTime(1990, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "james.wilson@example.com", new DateTime(2025, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), false, new DateTime(2024, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "James Wilson", "+1 (555) 876-5432" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "CategoryId", "ISBN", "IsAvailable", "PublishedYear", "Title" },
                values: new object[,]
                {
                    { 1, 1, 1, "9780747532743", true, 1997, "Harry Potter and the Philosopher's Stone" },
                    { 2, 2, 2, "9780307743657", true, 1977, "The Shining" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "CategoryId", "ISBN", "PublishedYear", "Title" },
                values: new object[] { 3, 3, 3, "9780451524935", 1949, "1984" });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "CategoryId", "ISBN", "IsAvailable", "PublishedYear", "Title" },
                values: new object[,]
                {
                    { 4, 4, 4, "9780062073501", true, 1934, "Murder on the Orient Express" },
                    { 5, 5, 1, "9780547928227", true, 1937, "The Hobbit" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "CategoryId", "ISBN", "PublishedYear", "Title" },
                values: new object[] { 6, 6, 6, "9781503290563", 1813, "Pride and Prejudice" });

            migrationBuilder.InsertData(
                table: "BorrowedBooks",
                columns: new[] { "Id", "BookId", "BorrowDate", "MemberId", "ReturnDate" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 2, 3, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 3, 6, new DateTime(2025, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null }
                });

            migrationBuilder.InsertData(
                table: "BorrowedBooks",
                columns: new[] { "Id", "BookId", "BorrowDate", "IsReturned", "MemberId", "ReturnDate" },
                values: new object[] { 4, 2, new DateTime(2025, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, new DateTime(2025, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "BorrowedBooks",
                columns: new[] { "Id", "BookId", "BorrowDate", "MemberId", "ReturnDate" },
                values: new object[] { 5, 4, new DateTime(2025, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null });

            migrationBuilder.InsertData(
                table: "BorrowedBooks",
                columns: new[] { "Id", "BookId", "BorrowDate", "IsReturned", "MemberId", "ReturnDate" },
                values: new object[] { 6, 5, new DateTime(2025, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 6, new DateTime(2025, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_CategoryId",
                table: "Books",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowedBooks_BookId",
                table: "BorrowedBooks",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowedBooks_MemberId",
                table: "BorrowedBooks",
                column: "MemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BorrowedBooks");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
