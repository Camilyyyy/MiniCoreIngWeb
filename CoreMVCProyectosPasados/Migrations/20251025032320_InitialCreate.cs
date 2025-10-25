using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CoreMVCProyectosPasados.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reglas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MontoMinimo = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    PorcentajeComision = table.Column<decimal>(type: "numeric(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reglas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vendedores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vendedores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ventas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VendedorId = table.Column<int>(type: "integer", nullable: false),
                    MontoVenta = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    FechaVenta = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ventas_Vendedores_VendedorId",
                        column: x => x.VendedorId,
                        principalTable: "Vendedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Reglas",
                columns: new[] { "Id", "MontoMinimo", "Nombre", "PorcentajeComision" },
                values: new object[,]
                {
                    { 1, 1000m, "Bronze Commission", 5.0m },
                    { 2, 5000m, "Silver Commission", 7.5m },
                    { 3, 10000m, "Gold Commission", 10.0m },
                    { 4, 20000m, "Platinum Commission", 12.5m }
                });

            migrationBuilder.InsertData(
                table: "Vendedores",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "John Smith" },
                    { 2, "Jane Doe" },
                    { 3, "Peter Jones" },
                    { 4, "Mary Johnson" }
                });

            migrationBuilder.InsertData(
                table: "Ventas",
                columns: new[] { "Id", "FechaVenta", "MontoVenta", "VendedorId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 16, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4874), 987.39m, 4 },
                    { 2, new DateTime(2025, 9, 27, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4885), 1081.07m, 3 },
                    { 3, new DateTime(2025, 9, 7, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4886), 817.45m, 4 },
                    { 4, new DateTime(2025, 8, 10, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4888), 903.53m, 4 },
                    { 5, new DateTime(2025, 10, 8, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4890), 183.81m, 1 },
                    { 6, new DateTime(2025, 9, 23, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4891), 976.46m, 3 },
                    { 7, new DateTime(2025, 9, 12, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4892), 1351.33m, 1 },
                    { 8, new DateTime(2025, 8, 13, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4893), 938.90m, 3 },
                    { 9, new DateTime(2025, 8, 23, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4895), 653.67m, 2 },
                    { 10, new DateTime(2025, 8, 14, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4896), 1083.95m, 2 },
                    { 11, new DateTime(2025, 9, 9, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4897), 1106.56m, 1 },
                    { 12, new DateTime(2025, 8, 13, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4899), 321.48m, 1 },
                    { 13, new DateTime(2025, 10, 24, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4900), 259.11m, 3 },
                    { 14, new DateTime(2025, 8, 21, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4901), 1467.91m, 2 },
                    { 15, new DateTime(2025, 8, 3, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4902), 768.76m, 4 },
                    { 16, new DateTime(2025, 8, 15, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4904), 277.39m, 2 },
                    { 17, new DateTime(2025, 9, 27, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4905), 91.55m, 4 },
                    { 18, new DateTime(2025, 10, 5, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4906), 816.34m, 2 },
                    { 19, new DateTime(2025, 9, 9, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4907), 788.91m, 2 },
                    { 20, new DateTime(2025, 9, 23, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4908), 190.39m, 3 },
                    { 21, new DateTime(2025, 9, 27, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4909), 1362.39m, 1 },
                    { 22, new DateTime(2025, 8, 28, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4910), 1183.28m, 1 },
                    { 23, new DateTime(2025, 7, 30, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4912), 998.42m, 1 },
                    { 24, new DateTime(2025, 9, 2, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4913), 519.61m, 1 },
                    { 25, new DateTime(2025, 9, 18, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4914), 54.11m, 4 },
                    { 26, new DateTime(2025, 8, 31, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4915), 548.65m, 3 },
                    { 27, new DateTime(2025, 9, 5, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4916), 89.65m, 4 },
                    { 28, new DateTime(2025, 9, 27, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4917), 835.24m, 4 },
                    { 29, new DateTime(2025, 10, 7, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4918), 671.89m, 4 },
                    { 30, new DateTime(2025, 9, 25, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4919), 58.13m, 3 },
                    { 31, new DateTime(2025, 8, 2, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4920), 1489.56m, 4 },
                    { 32, new DateTime(2025, 8, 1, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4921), 1304.61m, 2 },
                    { 33, new DateTime(2025, 9, 20, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4922), 630.33m, 1 },
                    { 34, new DateTime(2025, 7, 29, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4923), 526.63m, 2 },
                    { 35, new DateTime(2025, 8, 22, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4924), 735.20m, 4 },
                    { 36, new DateTime(2025, 10, 15, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4925), 829.44m, 1 },
                    { 37, new DateTime(2025, 10, 3, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4927), 670.18m, 4 },
                    { 38, new DateTime(2025, 9, 25, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4928), 156.63m, 2 },
                    { 39, new DateTime(2025, 9, 29, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4929), 805.17m, 1 },
                    { 40, new DateTime(2025, 10, 16, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4930), 199.61m, 1 },
                    { 41, new DateTime(2025, 8, 21, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4931), 77.26m, 4 },
                    { 42, new DateTime(2025, 8, 9, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4932), 771.01m, 2 },
                    { 43, new DateTime(2025, 8, 22, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4933), 1358.53m, 4 },
                    { 44, new DateTime(2025, 10, 6, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4934), 1210.98m, 1 },
                    { 45, new DateTime(2025, 10, 19, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4935), 1388.91m, 3 },
                    { 46, new DateTime(2025, 8, 17, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4936), 523.72m, 3 },
                    { 47, new DateTime(2025, 10, 8, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4937), 629.34m, 2 },
                    { 48, new DateTime(2025, 8, 25, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4938), 1413.80m, 2 },
                    { 49, new DateTime(2025, 10, 20, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4939), 871.92m, 4 },
                    { 50, new DateTime(2025, 10, 20, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4940), 188.02m, 2 },
                    { 51, new DateTime(2025, 9, 24, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4941), 1103.42m, 3 },
                    { 52, new DateTime(2025, 8, 9, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4943), 318.17m, 4 },
                    { 53, new DateTime(2025, 9, 3, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4944), 94.13m, 1 },
                    { 54, new DateTime(2025, 9, 16, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4945), 1352.37m, 3 },
                    { 55, new DateTime(2025, 9, 25, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4946), 978.07m, 1 },
                    { 56, new DateTime(2025, 9, 18, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4947), 1035.00m, 2 },
                    { 57, new DateTime(2025, 10, 11, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4948), 816.21m, 3 },
                    { 58, new DateTime(2025, 8, 5, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4949), 923.90m, 2 },
                    { 59, new DateTime(2025, 8, 13, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4950), 595.53m, 2 },
                    { 60, new DateTime(2025, 8, 31, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4951), 1312.05m, 1 },
                    { 61, new DateTime(2025, 10, 17, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4952), 146.27m, 3 },
                    { 62, new DateTime(2025, 9, 5, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4954), 1457.16m, 2 },
                    { 63, new DateTime(2025, 8, 22, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4954), 1196.64m, 4 },
                    { 64, new DateTime(2025, 8, 31, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4955), 597.70m, 3 },
                    { 65, new DateTime(2025, 8, 3, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4956), 536.84m, 4 },
                    { 66, new DateTime(2025, 10, 13, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4958), 1477.59m, 4 },
                    { 67, new DateTime(2025, 8, 18, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4959), 160.05m, 3 },
                    { 68, new DateTime(2025, 9, 20, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4960), 329.25m, 4 },
                    { 69, new DateTime(2025, 8, 5, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4961), 768.43m, 4 },
                    { 70, new DateTime(2025, 9, 23, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4962), 249.17m, 1 },
                    { 71, new DateTime(2025, 10, 18, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4963), 593.84m, 2 },
                    { 72, new DateTime(2025, 9, 29, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4964), 986.42m, 4 },
                    { 73, new DateTime(2025, 10, 12, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4965), 127.34m, 1 },
                    { 74, new DateTime(2025, 8, 21, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4966), 1479.46m, 4 },
                    { 75, new DateTime(2025, 8, 14, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4967), 1477.65m, 3 },
                    { 76, new DateTime(2025, 8, 31, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4968), 743.96m, 1 },
                    { 77, new DateTime(2025, 8, 24, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4969), 168.47m, 4 },
                    { 78, new DateTime(2025, 8, 29, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4970), 1113.22m, 3 },
                    { 79, new DateTime(2025, 10, 24, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4971), 274.96m, 2 },
                    { 80, new DateTime(2025, 9, 9, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4972), 166.33m, 3 },
                    { 81, new DateTime(2025, 8, 1, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4973), 567.05m, 4 },
                    { 82, new DateTime(2025, 9, 3, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4974), 445.01m, 2 },
                    { 83, new DateTime(2025, 8, 24, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4975), 492.32m, 4 },
                    { 84, new DateTime(2025, 8, 30, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4976), 915.20m, 4 },
                    { 85, new DateTime(2025, 10, 3, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4977), 908.23m, 4 },
                    { 86, new DateTime(2025, 9, 24, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4979), 1383.63m, 2 },
                    { 87, new DateTime(2025, 9, 23, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4980), 991.48m, 3 },
                    { 88, new DateTime(2025, 10, 18, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4981), 856.54m, 4 },
                    { 89, new DateTime(2025, 10, 20, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4982), 757.08m, 2 },
                    { 90, new DateTime(2025, 9, 29, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4983), 1009.01m, 3 },
                    { 91, new DateTime(2025, 8, 11, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4984), 772.38m, 2 },
                    { 92, new DateTime(2025, 8, 14, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4985), 666.63m, 2 },
                    { 93, new DateTime(2025, 9, 16, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4986), 924.15m, 3 },
                    { 94, new DateTime(2025, 9, 2, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4987), 1338.11m, 3 },
                    { 95, new DateTime(2025, 10, 20, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4988), 512.50m, 4 },
                    { 96, new DateTime(2025, 8, 19, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4989), 1071.61m, 3 },
                    { 97, new DateTime(2025, 10, 22, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4990), 696.02m, 4 },
                    { 98, new DateTime(2025, 10, 15, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4991), 1050.62m, 1 },
                    { 99, new DateTime(2025, 8, 3, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4992), 643.69m, 4 },
                    { 100, new DateTime(2025, 9, 22, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4993), 1151.03m, 3 },
                    { 101, new DateTime(2025, 8, 24, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(4994), 1230.21m, 4 },
                    { 102, new DateTime(2025, 8, 30, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5020), 486.90m, 2 },
                    { 103, new DateTime(2025, 7, 28, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5021), 55.99m, 2 },
                    { 104, new DateTime(2025, 8, 13, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5022), 577.10m, 3 },
                    { 105, new DateTime(2025, 9, 5, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5024), 394.47m, 1 },
                    { 106, new DateTime(2025, 9, 1, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5025), 1021.55m, 1 },
                    { 107, new DateTime(2025, 9, 5, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5026), 801.66m, 4 },
                    { 108, new DateTime(2025, 7, 28, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5027), 193.83m, 4 },
                    { 109, new DateTime(2025, 10, 24, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5028), 1177.71m, 2 },
                    { 110, new DateTime(2025, 10, 20, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5030), 921.74m, 3 },
                    { 111, new DateTime(2025, 9, 11, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5031), 312.71m, 3 },
                    { 112, new DateTime(2025, 7, 30, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5032), 1444.38m, 4 },
                    { 113, new DateTime(2025, 9, 17, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5033), 429.54m, 3 },
                    { 114, new DateTime(2025, 9, 3, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5034), 107.84m, 2 },
                    { 115, new DateTime(2025, 10, 15, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5035), 1388.89m, 1 },
                    { 116, new DateTime(2025, 8, 23, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5036), 828.93m, 2 },
                    { 117, new DateTime(2025, 8, 19, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5037), 469.19m, 3 },
                    { 118, new DateTime(2025, 9, 1, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5038), 336.90m, 1 },
                    { 119, new DateTime(2025, 10, 12, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5039), 403.39m, 4 },
                    { 120, new DateTime(2025, 9, 14, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5040), 759.41m, 1 },
                    { 121, new DateTime(2025, 9, 25, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5041), 593.93m, 4 },
                    { 122, new DateTime(2025, 8, 31, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5042), 750.60m, 3 },
                    { 123, new DateTime(2025, 8, 21, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5042), 126.57m, 2 },
                    { 124, new DateTime(2025, 10, 4, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5043), 588.19m, 3 },
                    { 125, new DateTime(2025, 9, 11, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5044), 1128.32m, 1 },
                    { 126, new DateTime(2025, 10, 15, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5045), 140.52m, 3 },
                    { 127, new DateTime(2025, 8, 20, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5046), 902.78m, 2 },
                    { 128, new DateTime(2025, 10, 24, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5047), 1113.96m, 1 },
                    { 129, new DateTime(2025, 8, 12, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5048), 1237.92m, 2 },
                    { 130, new DateTime(2025, 10, 1, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5049), 689.65m, 2 },
                    { 131, new DateTime(2025, 9, 9, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5051), 1423.61m, 3 },
                    { 132, new DateTime(2025, 10, 10, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5051), 117.63m, 4 },
                    { 133, new DateTime(2025, 10, 9, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5052), 459.42m, 4 },
                    { 134, new DateTime(2025, 10, 6, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5054), 1271.89m, 4 },
                    { 135, new DateTime(2025, 9, 20, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5055), 366.44m, 4 },
                    { 136, new DateTime(2025, 8, 7, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5056), 205.99m, 4 },
                    { 137, new DateTime(2025, 8, 6, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5057), 1012.12m, 4 },
                    { 138, new DateTime(2025, 9, 17, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5058), 648.87m, 4 },
                    { 139, new DateTime(2025, 8, 23, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5059), 819.38m, 3 },
                    { 140, new DateTime(2025, 8, 28, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5060), 1184.35m, 2 },
                    { 141, new DateTime(2025, 8, 2, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5061), 1307.91m, 1 },
                    { 142, new DateTime(2025, 10, 19, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5062), 1476.65m, 4 },
                    { 143, new DateTime(2025, 10, 16, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5063), 838.83m, 3 },
                    { 144, new DateTime(2025, 10, 16, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5064), 803.53m, 2 },
                    { 145, new DateTime(2025, 8, 12, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5065), 1131.28m, 2 },
                    { 146, new DateTime(2025, 10, 18, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5066), 767.47m, 1 },
                    { 147, new DateTime(2025, 9, 19, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5067), 993.98m, 2 },
                    { 148, new DateTime(2025, 8, 8, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5068), 1017.13m, 3 },
                    { 149, new DateTime(2025, 10, 23, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5069), 930.26m, 3 },
                    { 150, new DateTime(2025, 8, 23, 3, 23, 19, 500, DateTimeKind.Utc).AddTicks(5070), 1295.72m, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_VendedorId",
                table: "Ventas",
                column: "VendedorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reglas");

            migrationBuilder.DropTable(
                name: "Ventas");

            migrationBuilder.DropTable(
                name: "Vendedores");
        }
    }
}
