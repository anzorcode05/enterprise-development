using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TransportCompany.Infrastructure.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clients",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phone = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clients", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "drivers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    license_number = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    experience = table.Column<int>(type: "integer", nullable: false),
                    license_category = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_drivers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_models",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    body_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    body_volume = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vehicle_models", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "vehicles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    license_plate = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    brand = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    load_capacity = table.Column<double>(type: "double precision", nullable: false),
                    vehicle_model_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vehicles", x => x.id);
                    table.ForeignKey(
                        name: "FK_vehicles_vehicle_models_vehicle_model_id",
                        column: x => x.vehicle_model_id,
                        principalTable: "vehicle_models",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "trips",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    driver_id = table.Column<int>(type: "integer", nullable: false),
                    vehicle_id = table.Column<int>(type: "integer", nullable: false),
                    client_id = table.Column<int>(type: "integer", nullable: false),
                    origin = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    destination = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    departure_date = table.Column<DateOnly>(type: "date", nullable: false),
                    cargo_weight = table.Column<double>(type: "double precision", nullable: false),
                    cost = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trips", x => x.id);
                    table.ForeignKey(
                        name: "FK_trips_clients_client_id",
                        column: x => x.client_id,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_trips_drivers_driver_id",
                        column: x => x.driver_id,
                        principalTable: "drivers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_trips_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalTable: "vehicles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql(
                """
                INSERT INTO clients (name, phone) VALUES
                    ('Ivanov Ivan Ivanovich', '+7 (900) 111-11-11'),
                    ('Petrova Anna Sergeevna', '+7 (900) 222-22-22'),
                    ('OOO Romashka', '+7 (900) 333-33-33'),
                    ('Sidorov Alexey Petrovich', '+7 (900) 444-44-44'),
                    ('AO Zvezda', '+7 (900) 555-55-55'),
                    ('Kuznetsova Maria Ivanovna', '+7 (900) 666-66-66'),
                    ('OOO Vektor', '+7 (900) 777-77-77'),
                    ('Smirnov Nikolay Pavlovich', '+7 (900) 888-88-88'),
                    ('Popova Elena Vladimirovna', '+7 (900) 999-99-99'),
                    ('PAO Sever', '+7 (900) 000-00-00');

                INSERT INTO drivers (license_number, full_name, experience, license_category) VALUES
                    ('4501111111', 'Ivanov Ivan Ivanovich', 15, 'CE'),
                    ('4502222222', 'Petrov Petr Petrovich', 8, 'C'),
                    ('4503333333', 'Sidorov Alexey Sergeevich', 20, 'CE'),
                    ('4504444444', 'Kuznetsov Dmitry Andreevich', 5, 'C'),
                    ('4505555555', 'Smirnov Nikolay Pavlovich', 12, 'CE'),
                    ('4506666666', 'Popov Sergey Vladimirovich', 3, 'C'),
                    ('4507777777', 'Fedorov Andrey Olegovich', 18, 'CE'),
                    ('4508888888', 'Morozov Pavel Igorevich', 7, 'C'),
                    ('4509999999', 'Volkov Oleg Viktorovich', 25, 'CE'),
                    ('4510101010', 'Orlov Maxim Yurievich', 10, 'C');

                INSERT INTO vehicle_models (body_type, body_volume) VALUES
                    ('Tent', 60.0),
                    ('Refrigerator', 40.0),
                    ('Tank', 30.0),
                    ('Flatbed', 80.0),
                    ('Container', 70.0),
                    ('Isothermal', 50.0),
                    ('Tent', 90.0),
                    ('Refrigerator', 35.0),
                    ('Container', 100.0),
                    ('Flatbed', 75.0);

                INSERT INTO vehicles (license_plate, brand, load_capacity, vehicle_model_id) VALUES
                    ('AA1234A', 'Volvo', 20.0, 1),
                    ('BB2345B', 'Scania', 25.0, 2),
                    ('CC3456C', 'MAN', 15.0, 3),
                    ('DD4567D', 'KAMAZ', 30.0, 4),
                    ('EE5678E', 'GAZ', 10.0, 5),
                    ('FF6789F', 'DAF', 22.0, 6),
                    ('GG7890G', 'Volvo', 18.0, 7),
                    ('HH8901H', 'Scania', 27.0, 8),
                    ('II9012I', 'MAN', 35.0, 9),
                    ('JJ0123J', 'KAMAZ', 12.0, 10);

                INSERT INTO trips (
                    driver_id, vehicle_id, client_id, origin, destination,
                    departure_date, cargo_weight, cost) VALUES
                    (1, 1, 1, 'Moscow', 'SPb', '2026-01-10', 15.0, 80000.00),
                    (1, 1, 3, 'Moscow', 'Kazan', '2026-02-05', 12.0, 60000.00),
                    (1, 2, 5, 'SPb', 'Novgorod', '2026-03-12', 18.0, 90000.00),
                    (2, 3, 2, 'Kazan', 'Moscow', '2026-01-20', 10.0, 50000.00),
                    (2, 4, 4, 'Moscow', 'Sochi', '2026-04-01', 25.0, 120000.00),
                    (3, 5, 1, 'Moscow', 'Rostov', '2026-01-15', 8.0, 45000.00),
                    (3, 6, 7, 'Rostov', 'Moscow', '2026-02-20', 20.0, 100000.00),
                    (3, 1, 9, 'Moscow', 'Tver', '2026-03-05', 14.0, 70000.00),
                    (3, 7, 1, 'Tver', 'Moscow', '2026-04-10', 16.0, 85000.00),
                    (4, 8, 6, 'Moscow', 'Omsk', '2026-02-01', 22.0, 110000.00),
                    (5, 9, 10, 'Omsk', 'Moscow', '2026-01-25', 30.0, 150000.00),
                    (5, 9, 8, 'Moscow', 'Ufa', '2026-03-18', 28.0, 140000.00),
                    (5, 10, 3, 'Ufa', 'Moscow', '2026-04-22', 11.0, 55000.00),
                    (6, 2, 2, 'Moscow', 'Kursk', '2026-02-14', 9.0, 48000.00),
                    (7, 3, 5, 'Kursk', 'Moscow', '2026-03-01', 13.0, 65000.00),
                    (7, 4, 1, 'Moscow', 'Voronezh', '2026-04-05', 17.0, 90000.00),
                    (8, 5, 7, 'Voronezh', 'Moscow', '2026-01-30', 7.0, 40000.00),
                    (9, 6, 4, 'Moscow', 'Murmansk', '2026-02-25', 21.0, 105000.00),
                    (9, 7, 9, 'Murmansk', 'Moscow', '2026-04-15', 17.0, 98000.00),
                    (10, 8, 6, 'Moscow', 'Yaroslavl', '2026-03-22', 24.0, 115000.00);
                """);

            migrationBuilder.CreateIndex(
                name: "IX_drivers_license_number",
                table: "drivers",
                column: "license_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_trips_client_id",
                table: "trips",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "IX_trips_driver_id",
                table: "trips",
                column: "driver_id");

            migrationBuilder.CreateIndex(
                name: "IX_trips_vehicle_id",
                table: "trips",
                column: "vehicle_id");

            migrationBuilder.CreateIndex(
                name: "IX_vehicles_license_plate",
                table: "vehicles",
                column: "license_plate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_vehicles_vehicle_model_id",
                table: "vehicles",
                column: "vehicle_model_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "trips");

            migrationBuilder.DropTable(
                name: "clients");

            migrationBuilder.DropTable(
                name: "drivers");

            migrationBuilder.DropTable(
                name: "vehicles");

            migrationBuilder.DropTable(
                name: "vehicle_models");
        }
    }
}