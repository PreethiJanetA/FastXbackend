using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FastxWebApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Buses",
                columns: new[] { "BusId", "Amenities", "BusName", "BusNumber", "BusOperatorId", "BusType", "IsAvailable", "TotalSeats" },
                values: new object[,]
                {
                    { 1, "Wi-Fi, TV, Charger", "Volvo", "TN-01-AB-1234", 8, "AC Sleeper", false, 15 },
                    { 2, "Wi-Fi", "Benz", "TN-02-CD-5678", 8, "Non-AC", false, 20 },
                    { 3, "Wi-Fi, Water Bottle", "Scania", "TN-03-EF-9101", 8, "AC", false, 10 },
                    { 4, "TV", "Ashok Leyland", "TN-04-GH-1213", 8, "Non-AC", false, 20 },
                    { 5, "Wi-Fi, Water Bottle, TV, Charger", "Tata", "TN-05-IJ-1415", 9, "AC Sleeper", false, 30 },
                    { 6, "Wi-Fi", "Eicher", "TN-06-KL-1617", 9, "Non-AC", false, 18 },
                    { 7, "Wi-Fi, TV", "Mahindra", "TN-07-MN-1819", 9, "AC", false, 15 },
                    { 8, "Wi-Fi, TV, Recliner", "Volvo B7RLE", "KA-08-OP-2022", 10, "AC Seater", false, 20 },
                    { 9, "Charging Port, Water Bottle", "Tata Marcopolo", "MH-09-QR-2324", 10, "Non-AC", false, 30 },
                    { 10, "Wi-Fi, Blanket, Charger", "Isuzu", "GJ-10-ST-2526", 10, "AC Sleeper", false, 36 },
                    { 11, "TV, Water Bottle", "Force Motors", "AP-11-UV-2728", 8, "Non-AC", false, 32 },
                    { 12, "Wi-Fi, Charging Port, TV", "Volvo 9400XL", "DL-12-WX-2930", 9, "AC Sleeper", false, 38 },
                    { 13, "Water Bottle, TV", "Leyland Eagle", "RJ-13-ZA-3132", 10, "Non-AC", false, 25 },
                    { 14, "Wi-Fi, Water Bottle, Charger", "Tata Ultra", "WB-14-BC-3334", 8, "AC", false, 34 },
                    { 15, "Wi-Fi, Recliner, Blanket", "Benz 1624", "KL-15-DE-3536", 10, "AC Seater", false, 41 }
                });

            migrationBuilder.InsertData(
                table: "Routes",
                columns: new[] { "RouteId", "ArrivalTime", "BusId", "DepartureTime", "Destination", "Fare", "Origin" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 28, 6, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2025, 9, 27, 22, 0, 0, 0, DateTimeKind.Unspecified), "Chidambaram", 1500.00m, "Bangalore" },
                    { 2, new DateTime(2025, 9, 16, 7, 30, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2025, 9, 15, 23, 30, 0, 0, DateTimeKind.Unspecified), "Cuddalore", 800.00m, "Chennai" },
                    { 3, new DateTime(2025, 10, 6, 5, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2025, 10, 5, 20, 0, 0, 0, DateTimeKind.Unspecified), "CDM", 600.00m, "Chennai" },
                    { 4, new DateTime(2025, 10, 21, 6, 30, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2025, 10, 20, 21, 45, 0, 0, DateTimeKind.Unspecified), "Cuddalore", 800.00m, "Chennai" },
                    { 5, new DateTime(2025, 11, 11, 5, 30, 0, 0, DateTimeKind.Unspecified), 5, new DateTime(2025, 11, 10, 19, 0, 0, 0, DateTimeKind.Unspecified), "CDM", 1800.00m, "Rameshwaram" },
                    { 6, new DateTime(2025, 11, 26, 8, 0, 0, 0, DateTimeKind.Unspecified), 6, new DateTime(2025, 11, 25, 23, 0, 0, 0, DateTimeKind.Unspecified), "CDM", 2800.00m, "Kovai" },
                    { 7, new DateTime(2025, 11, 16, 6, 0, 0, 0, DateTimeKind.Unspecified), 7, new DateTime(2025, 11, 15, 22, 0, 0, 0, DateTimeKind.Unspecified), "Chennai", 1200.00m, "Bangalore" },
                    { 8, new DateTime(2025, 9, 13, 3, 45, 0, 0, DateTimeKind.Unspecified), 8, new DateTime(2025, 9, 12, 21, 0, 0, 0, DateTimeKind.Unspecified), "Vijayawada", 600.00m, "Hyderabad" },
                    { 9, new DateTime(2025, 12, 25, 7, 45, 0, 0, DateTimeKind.Unspecified), 9, new DateTime(2025, 12, 24, 17, 30, 0, 0, DateTimeKind.Unspecified), "Manali", 2200.00m, "Delhi" },
                    { 10, new DateTime(2025, 10, 11, 20, 0, 0, 0, DateTimeKind.Unspecified), 10, new DateTime(2025, 10, 11, 15, 0, 0, 0, DateTimeKind.Unspecified), "Pune", 700.00m, "Mumbai" },
                    { 11, new DateTime(2025, 11, 2, 12, 30, 0, 0, DateTimeKind.Unspecified), 11, new DateTime(2025, 11, 2, 7, 0, 0, 0, DateTimeKind.Unspecified), "Madurai", 650.00m, "Coimbatore" },
                    { 12, new DateTime(2025, 9, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), 12, new DateTime(2025, 9, 18, 20, 0, 0, 0, DateTimeKind.Unspecified), "Bangalore", 1800.00m, "Goa" },
                    { 13, new DateTime(2025, 10, 13, 13, 0, 0, 0, DateTimeKind.Unspecified), 13, new DateTime(2025, 10, 13, 6, 0, 0, 0, DateTimeKind.Unspecified), "Nashik", 550.00m, "Pune" },
                    { 14, new DateTime(2025, 12, 6, 6, 0, 0, 0, DateTimeKind.Unspecified), 14, new DateTime(2025, 12, 5, 21, 30, 0, 0, DateTimeKind.Unspecified), "Madurai", 900.00m, "Chennai" },
                    { 15, new DateTime(2025, 11, 29, 7, 30, 0, 0, DateTimeKind.Unspecified), 15, new DateTime(2025, 11, 28, 20, 45, 0, 0, DateTimeKind.Unspecified), "Kochi", 1400.00m, "Bangalore" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "BookingId", "BookingDate", "IsDeleted", "NoOfSeats", "RouteId", "Status", "TotalFare", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 1, "Cancelled", 1500.00m, 3 },
                    { 2, new DateTime(2025, 8, 26, 11, 30, 0, 0, DateTimeKind.Unspecified), false, 2, 2, "Booked", 1600.00m, 3 },
                    { 3, new DateTime(2025, 8, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), false, 2, 2, "Booked", 1600.00m, 3 },
                    { 4, new DateTime(2025, 8, 23, 13, 0, 0, 0, DateTimeKind.Unspecified), true, 3, 3, "Cancelled", 1800.00m, 4 },
                    { 5, new DateTime(2025, 8, 22, 14, 0, 0, 0, DateTimeKind.Unspecified), false, 1, 4, "Booked", 800.00m, 4 },
                    { 6, new DateTime(2025, 8, 22, 15, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 5, "Cancelled", 3600.00m, 5 },
                    { 7, new DateTime(2025, 8, 26, 16, 0, 0, 0, DateTimeKind.Unspecified), false, 1, 6, "Booked", 2800.00m, 5 },
                    { 8, new DateTime(2025, 8, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), false, 3, 7, "Booked", 3700.00m, 1 },
                    { 9, new DateTime(2025, 8, 21, 11, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 8, "Cancelled", 2200.00m, 2 },
                    { 10, new DateTime(2025, 8, 22, 12, 30, 0, 0, DateTimeKind.Unspecified), false, 1, 9, "Booked", 700.00m, 3 }
                });

            migrationBuilder.InsertData(
                table: "Seats",
                columns: new[] { "SeatId", "BusId", "IsBooked", "RouteId", "SeatNumber", "Status" },
                values: new object[,]
                {
                    { 1, 1, false, 1, "A1", "Active" },
                    { 2, 1, false, 1, "A2", "Active" },
                    { 3, 1, false, 1, "A3", "Active" },
                    { 4, 1, false, 1, "A4", "Active" },
                    { 5, 1, false, 1, "A5", "Active" },
                    { 6, 1, false, 1, "B1", "Active" },
                    { 7, 1, false, 1, "B2", "Active" },
                    { 8, 1, false, 1, "B3", "Active" },
                    { 9, 1, false, 1, "B4", "Active" },
                    { 10, 1, false, 1, "B5", "Active" },
                    { 11, 1, false, 1, "C1", "Active" },
                    { 12, 1, false, 1, "C2", "Active" },
                    { 13, 1, false, 1, "C3", "Active" },
                    { 14, 1, false, 1, "C4", "Active" },
                    { 15, 1, false, 1, "C5", "Active" },
                    { 16, 1, false, 1, "D1", "Active" },
                    { 17, 1, false, 1, "D2", "Active" },
                    { 18, 1, false, 1, "D3", "Active" },
                    { 19, 1, false, 1, "D4", "Active" },
                    { 20, 1, false, 1, "D5", "Active" },
                    { 21, 2, false, 2, "A1", "Active" },
                    { 22, 2, false, 2, "A2", "Active" },
                    { 23, 2, false, 2, "A3", "Active" },
                    { 24, 2, false, 2, "A4", "Active" },
                    { 25, 2, false, 2, "A5", "Active" },
                    { 26, 2, false, 2, "B1", "Active" },
                    { 27, 2, false, 2, "B2", "Active" },
                    { 28, 2, false, 2, "B3", "Active" },
                    { 29, 2, false, 2, "B4", "Active" },
                    { 30, 2, false, 2, "B5", "Active" },
                    { 31, 2, false, 2, "C1", "Active" },
                    { 32, 2, false, 2, "C2", "Active" },
                    { 33, 2, false, 2, "C3", "Active" },
                    { 34, 2, false, 2, "C4", "Active" },
                    { 35, 2, false, 2, "C5", "Active" },
                    { 36, 2, false, 2, "D1", "Active" },
                    { 37, 2, false, 2, "D2", "Active" },
                    { 38, 2, false, 2, "D3", "Active" },
                    { 39, 2, false, 2, "D4", "Active" },
                    { 40, 2, false, 2, "D5", "Active" },
                    { 41, 3, false, 3, "A1", "Active" },
                    { 42, 3, false, 3, "A2", "Active" },
                    { 43, 3, false, 3, "A3", "Active" },
                    { 44, 3, false, 3, "A4", "Active" },
                    { 45, 3, false, 3, "A5", "Active" },
                    { 46, 3, false, 3, "B1", "Active" },
                    { 47, 3, false, 3, "B2", "Active" },
                    { 48, 3, false, 3, "B3", "Active" },
                    { 49, 3, false, 3, "B4", "Active" },
                    { 50, 3, false, 3, "B5", "Active" },
                    { 51, 3, false, 3, "C1", "Active" },
                    { 52, 3, false, 3, "C2", "Active" },
                    { 53, 3, false, 3, "C3", "Active" },
                    { 54, 3, false, 3, "C4", "Active" },
                    { 55, 3, false, 3, "C5", "Active" },
                    { 56, 3, false, 3, "D1", "Active" },
                    { 57, 3, false, 3, "D2", "Active" },
                    { 58, 3, false, 3, "D3", "Active" },
                    { 59, 3, false, 3, "D4", "Active" },
                    { 60, 3, false, 3, "D5", "Active" },
                    { 61, 4, false, 4, "A1", "Active" },
                    { 62, 4, false, 4, "A2", "Active" },
                    { 63, 4, false, 4, "A3", "Active" },
                    { 64, 4, false, 4, "A4", "Active" },
                    { 65, 4, false, 4, "A5", "Active" },
                    { 66, 4, false, 4, "B1", "Active" },
                    { 67, 4, false, 4, "B2", "Active" },
                    { 68, 4, false, 4, "B3", "Active" },
                    { 69, 4, false, 4, "B4", "Active" },
                    { 70, 4, false, 4, "B5", "Active" },
                    { 71, 4, false, 4, "C1", "Active" },
                    { 72, 4, false, 4, "C2", "Active" },
                    { 73, 4, false, 4, "C3", "Active" },
                    { 74, 4, false, 4, "C4", "Active" },
                    { 75, 4, false, 4, "C5", "Active" },
                    { 76, 4, false, 4, "D1", "Active" },
                    { 77, 4, false, 4, "D2", "Active" },
                    { 78, 4, false, 4, "D3", "Active" },
                    { 79, 4, false, 4, "D4", "Active" },
                    { 80, 4, false, 4, "D5", "Active" },
                    { 81, 5, false, 5, "A1", "Active" },
                    { 82, 5, false, 5, "A2", "Active" },
                    { 83, 5, false, 5, "A3", "Active" },
                    { 84, 5, false, 5, "A4", "Active" },
                    { 85, 5, false, 5, "A5", "Active" },
                    { 86, 5, false, 5, "B1", "Active" },
                    { 87, 5, false, 5, "B2", "Active" },
                    { 88, 5, false, 5, "B3", "Active" },
                    { 89, 5, false, 5, "B4", "Active" },
                    { 90, 5, false, 5, "B5", "Active" },
                    { 91, 5, false, 5, "C1", "Active" },
                    { 92, 5, false, 5, "C2", "Active" },
                    { 93, 5, false, 5, "C3", "Active" },
                    { 94, 5, false, 5, "C4", "Active" },
                    { 95, 5, false, 5, "C5", "Active" },
                    { 96, 5, false, 5, "D1", "Active" },
                    { 97, 5, false, 5, "D2", "Active" },
                    { 98, 5, false, 5, "D3", "Active" },
                    { 99, 5, false, 5, "D4", "Active" },
                    { 100, 5, false, 5, "D5", "Active" },
                    { 101, 6, false, 6, "A1", "Active" },
                    { 102, 6, false, 6, "A2", "Active" },
                    { 103, 6, false, 6, "A3", "Active" },
                    { 104, 6, false, 6, "A4", "Active" },
                    { 105, 6, false, 6, "A5", "Active" },
                    { 106, 6, false, 6, "B1", "Active" },
                    { 107, 6, false, 6, "B2", "Active" },
                    { 108, 6, false, 6, "B3", "Active" },
                    { 109, 6, false, 6, "B4", "Active" },
                    { 110, 6, false, 6, "B5", "Active" },
                    { 111, 6, false, 6, "C1", "Active" },
                    { 112, 6, false, 6, "C2", "Active" },
                    { 113, 6, false, 6, "C3", "Active" },
                    { 114, 6, false, 6, "C4", "Active" },
                    { 115, 6, false, 6, "C5", "Active" },
                    { 116, 6, false, 6, "D1", "Active" },
                    { 117, 6, false, 6, "D2", "Active" },
                    { 118, 6, false, 6, "D3", "Active" },
                    { 119, 6, false, 6, "D4", "Active" },
                    { 120, 6, false, 6, "D5", "Active" },
                    { 121, 7, false, 7, "A1", "Active" },
                    { 122, 7, false, 7, "A2", "Active" },
                    { 123, 7, false, 7, "A3", "Active" },
                    { 124, 7, false, 7, "A4", "Active" },
                    { 125, 7, false, 7, "A5", "Active" },
                    { 126, 7, false, 7, "B1", "Active" },
                    { 127, 7, false, 7, "B2", "Active" },
                    { 128, 7, false, 7, "B3", "Active" },
                    { 129, 7, false, 7, "B4", "Active" },
                    { 130, 7, false, 7, "B5", "Active" },
                    { 131, 7, false, 7, "C1", "Active" },
                    { 132, 7, false, 7, "C2", "Active" },
                    { 133, 7, false, 7, "C3", "Active" },
                    { 134, 7, false, 7, "C4", "Active" },
                    { 135, 7, false, 7, "C5", "Active" },
                    { 136, 7, false, 7, "D1", "Active" },
                    { 137, 7, false, 7, "D2", "Active" },
                    { 138, 7, false, 7, "D3", "Active" },
                    { 139, 7, false, 7, "D4", "Active" },
                    { 140, 7, false, 7, "D5", "Active" },
                    { 141, 8, false, 8, "A1", "Active" },
                    { 142, 8, false, 8, "A2", "Active" },
                    { 143, 8, false, 8, "A3", "Active" },
                    { 144, 8, false, 8, "A4", "Active" },
                    { 145, 8, false, 8, "A5", "Active" },
                    { 146, 8, false, 8, "B1", "Active" },
                    { 147, 8, false, 8, "B2", "Active" },
                    { 148, 8, false, 8, "B3", "Active" },
                    { 149, 8, false, 8, "B4", "Active" },
                    { 150, 8, false, 8, "B5", "Active" },
                    { 151, 8, false, 8, "C1", "Active" },
                    { 152, 8, false, 8, "C2", "Active" },
                    { 153, 8, false, 8, "C3", "Active" },
                    { 154, 8, false, 8, "C4", "Active" },
                    { 155, 8, false, 8, "C5", "Active" },
                    { 156, 8, false, 8, "D1", "Active" },
                    { 157, 8, false, 8, "D2", "Active" },
                    { 158, 8, false, 8, "D3", "Active" },
                    { 159, 8, false, 8, "D4", "Active" },
                    { 160, 8, false, 8, "D5", "Active" },
                    { 161, 9, false, 9, "A1", "Active" },
                    { 162, 9, false, 9, "A2", "Active" },
                    { 163, 9, false, 9, "A3", "Active" },
                    { 164, 9, false, 9, "A4", "Active" },
                    { 165, 9, false, 9, "A5", "Active" },
                    { 166, 9, false, 9, "B1", "Active" },
                    { 167, 9, false, 9, "B2", "Active" },
                    { 168, 9, false, 9, "B3", "Active" },
                    { 169, 9, false, 9, "B4", "Active" },
                    { 170, 9, false, 9, "B5", "Active" },
                    { 171, 9, false, 9, "C1", "Active" },
                    { 172, 9, false, 9, "C2", "Active" },
                    { 173, 9, false, 9, "C3", "Active" },
                    { 174, 9, false, 9, "C4", "Active" },
                    { 175, 9, false, 9, "C5", "Active" },
                    { 176, 9, false, 9, "D1", "Active" },
                    { 177, 9, false, 9, "D2", "Active" },
                    { 178, 9, false, 9, "D3", "Active" },
                    { 179, 9, false, 9, "D4", "Active" },
                    { 180, 9, false, 9, "D5", "Active" }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "PaymentId", "Amount", "BookingId", "PaymentDate", "PaymentMethod", "PaymentStatus", "UserId" },
                values: new object[,]
                {
                    { 1, 1500.00m, 1, new DateTime(2025, 8, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), "Credit Card", "Completed", 3 },
                    { 2, 1600.00m, 2, new DateTime(2025, 8, 9, 11, 30, 0, 0, DateTimeKind.Unspecified), "UPI", "Completed", 3 },
                    { 3, 1600.00m, 3, new DateTime(2025, 9, 26, 12, 0, 0, 0, DateTimeKind.Unspecified), "Credit Card", "Completed", 3 },
                    { 4, 1800.00m, 4, new DateTime(2025, 8, 23, 13, 0, 0, 0, DateTimeKind.Unspecified), "UPI", "Completed", 4 },
                    { 5, 800.00m, 5, new DateTime(2025, 8, 26, 14, 0, 0, 0, DateTimeKind.Unspecified), "Credit Card", "Completed", 4 },
                    { 6, 3600.00m, 6, new DateTime(2025, 9, 26, 15, 0, 0, 0, DateTimeKind.Unspecified), "Debit Card", "Completed", 5 },
                    { 7, 2800.00m, 7, new DateTime(2025, 9, 26, 16, 0, 0, 0, DateTimeKind.Unspecified), "UPI", "Completed", 5 },
                    { 8, 800.00m, 8, new DateTime(2025, 8, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), "Net Banking", "Completed", 1 },
                    { 9, 1200.00m, 9, new DateTime(2025, 8, 11, 11, 0, 0, 0, DateTimeKind.Unspecified), "Credit Card", "Completed", 2 },
                    { 10, 1600.00m, 10, new DateTime(2025, 8, 12, 12, 0, 0, 0, DateTimeKind.Unspecified), "Debit Card", "Completed", 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Seats",
                keyColumn: "SeatId",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "BookingId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Routes",
                keyColumn: "RouteId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Buses",
                keyColumn: "BusId",
                keyValue: 9);
        }
    }
}
