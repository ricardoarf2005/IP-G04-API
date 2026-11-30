using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IP_G04_API.Migrations
{
    /// <inheritdoc />
    public partial class AddOlapStarSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dim_date",
                columns: table => new
                {
                    DateKey = table.Column<int>(type: "int", nullable: false),
                    FullDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Quarter = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    MonthName = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Day = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    DayName = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WeekOfYear = table.Column<int>(type: "int", nullable: false),
                    IsWeekend = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dim_date", x => x.DateKey);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "dim_department",
                columns: table => new
                {
                    DepartmentKey = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    DepartmentName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dim_department", x => x.DepartmentKey);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "dim_equipment",
                columns: table => new
                {
                    EquipmentKey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    EquipmentId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CategoryName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    MinStock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dim_equipment", x => x.EquipmentKey);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "dim_order_status",
                columns: table => new
                {
                    OrderStatusKey = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StatusName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dim_order_status", x => x.OrderStatusKey);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "dim_return_condition",
                columns: table => new
                {
                    ReturnConditionKey = table.Column<int>(type: "int", nullable: false),
                    ConditionCode = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConditionName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsReturned = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDamaged = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dim_return_condition", x => x.ReturnConditionKey);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "dim_user",
                columns: table => new
                {
                    UserKey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    RoleName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    DepartmentName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TypeOfContractId = table.Column<int>(type: "int", nullable: false),
                    TypeOfContractName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dim_user", x => x.UserKey);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "fact_order_items",
                columns: table => new
                {
                    FactOrderItemKey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderItemId = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    OrderDateKey = table.Column<int>(type: "int", nullable: false),
                    ReturnDateKey = table.Column<int>(type: "int", nullable: true),
                    EquipmentKey = table.Column<int>(type: "int", nullable: false),
                    RequesterUserKey = table.Column<int>(type: "int", nullable: false),
                    DepartmentKey = table.Column<int>(type: "int", nullable: false),
                    ApproverUserKey = table.Column<int>(type: "int", nullable: true),
                    OrderStatusKey = table.Column<int>(type: "int", nullable: false),
                    ReturnConditionKey = table.Column<int>(type: "int", nullable: false),
                    QuantityRequested = table.Column<int>(type: "int", nullable: false),
                    QuantityReturned = table.Column<int>(type: "int", nullable: false),
                    QuantityReturnedUndamaged = table.Column<int>(type: "int", nullable: false),
                    QuantityReturnedDamaged = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fact_order_items", x => x.FactOrderItemKey);
                    table.ForeignKey(
                        name: "FK_fact_order_items_dim_date_OrderDateKey",
                        column: x => x.OrderDateKey,
                        principalTable: "dim_date",
                        principalColumn: "DateKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_order_items_dim_date_ReturnDateKey",
                        column: x => x.ReturnDateKey,
                        principalTable: "dim_date",
                        principalColumn: "DateKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_order_items_dim_department_DepartmentKey",
                        column: x => x.DepartmentKey,
                        principalTable: "dim_department",
                        principalColumn: "DepartmentKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_order_items_dim_equipment_EquipmentKey",
                        column: x => x.EquipmentKey,
                        principalTable: "dim_equipment",
                        principalColumn: "EquipmentKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_order_items_dim_order_status_OrderStatusKey",
                        column: x => x.OrderStatusKey,
                        principalTable: "dim_order_status",
                        principalColumn: "OrderStatusKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_order_items_dim_return_condition_ReturnConditionKey",
                        column: x => x.ReturnConditionKey,
                        principalTable: "dim_return_condition",
                        principalColumn: "ReturnConditionKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_order_items_dim_user_ApproverUserKey",
                        column: x => x.ApproverUserKey,
                        principalTable: "dim_user",
                        principalColumn: "UserKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_order_items_dim_user_RequesterUserKey",
                        column: x => x.RequesterUserKey,
                        principalTable: "dim_user",
                        principalColumn: "UserKey",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "fact_orders",
                columns: table => new
                {
                    FactOrderKey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    OrderDateKey = table.Column<int>(type: "int", nullable: false),
                    ApprovalDateKey = table.Column<int>(type: "int", nullable: true),
                    ReturnDateKey = table.Column<int>(type: "int", nullable: true),
                    RequesterUserKey = table.Column<int>(type: "int", nullable: false),
                    DepartmentKey = table.Column<int>(type: "int", nullable: false),
                    ApproverUserKey = table.Column<int>(type: "int", nullable: true),
                    OrderStatusKey = table.Column<int>(type: "int", nullable: false),
                    ReturnConditionKey = table.Column<int>(type: "int", nullable: false),
                    TotalItemsRequested = table.Column<int>(type: "int", nullable: false),
                    TotalItemsReturned = table.Column<int>(type: "int", nullable: false),
                    IsApproved = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsReturned = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDamaged = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ApprovalTimeMinutes = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    ApprovalTimeHours = table.Column<decimal>(type: "decimal(12,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fact_orders", x => x.FactOrderKey);
                    table.ForeignKey(
                        name: "FK_fact_orders_dim_date_ApprovalDateKey",
                        column: x => x.ApprovalDateKey,
                        principalTable: "dim_date",
                        principalColumn: "DateKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_orders_dim_date_OrderDateKey",
                        column: x => x.OrderDateKey,
                        principalTable: "dim_date",
                        principalColumn: "DateKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_orders_dim_date_ReturnDateKey",
                        column: x => x.ReturnDateKey,
                        principalTable: "dim_date",
                        principalColumn: "DateKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_orders_dim_department_DepartmentKey",
                        column: x => x.DepartmentKey,
                        principalTable: "dim_department",
                        principalColumn: "DepartmentKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_orders_dim_order_status_OrderStatusKey",
                        column: x => x.OrderStatusKey,
                        principalTable: "dim_order_status",
                        principalColumn: "OrderStatusKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_orders_dim_return_condition_ReturnConditionKey",
                        column: x => x.ReturnConditionKey,
                        principalTable: "dim_return_condition",
                        principalColumn: "ReturnConditionKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_orders_dim_user_ApproverUserKey",
                        column: x => x.ApproverUserKey,
                        principalTable: "dim_user",
                        principalColumn: "UserKey",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_fact_orders_dim_user_RequesterUserKey",
                        column: x => x.RequesterUserKey,
                        principalTable: "dim_user",
                        principalColumn: "UserKey",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_dim_date_FullDate",
                table: "dim_date",
                column: "FullDate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dim_department_DepartmentId",
                table: "dim_department",
                column: "DepartmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dim_equipment_EquipmentId",
                table: "dim_equipment",
                column: "EquipmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dim_order_status_StatusId",
                table: "dim_order_status",
                column: "StatusId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dim_return_condition_ConditionCode",
                table: "dim_return_condition",
                column: "ConditionCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dim_user_UserId",
                table: "dim_user",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_ApproverUserKey",
                table: "fact_order_items",
                column: "ApproverUserKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_DepartmentKey",
                table: "fact_order_items",
                column: "DepartmentKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_EquipmentKey",
                table: "fact_order_items",
                column: "EquipmentKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_OrderDateKey",
                table: "fact_order_items",
                column: "OrderDateKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_OrderId",
                table: "fact_order_items",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_OrderItemId",
                table: "fact_order_items",
                column: "OrderItemId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_OrderStatusKey",
                table: "fact_order_items",
                column: "OrderStatusKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_RequesterUserKey",
                table: "fact_order_items",
                column: "RequesterUserKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_ReturnConditionKey",
                table: "fact_order_items",
                column: "ReturnConditionKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_order_items_ReturnDateKey",
                table: "fact_order_items",
                column: "ReturnDateKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_orders_ApprovalDateKey",
                table: "fact_orders",
                column: "ApprovalDateKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_orders_ApproverUserKey",
                table: "fact_orders",
                column: "ApproverUserKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_orders_DepartmentKey",
                table: "fact_orders",
                column: "DepartmentKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_orders_OrderDateKey",
                table: "fact_orders",
                column: "OrderDateKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_orders_OrderId",
                table: "fact_orders",
                column: "OrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_fact_orders_OrderStatusKey",
                table: "fact_orders",
                column: "OrderStatusKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_orders_RequesterUserKey",
                table: "fact_orders",
                column: "RequesterUserKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_orders_ReturnConditionKey",
                table: "fact_orders",
                column: "ReturnConditionKey");

            migrationBuilder.CreateIndex(
                name: "IX_fact_orders_ReturnDateKey",
                table: "fact_orders",
                column: "ReturnDateKey");

            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS `sp_refresh_olap`;");

            migrationBuilder.Sql("""
                CREATE PROCEDURE `sp_refresh_olap`()
                BEGIN
                    DECLARE v_start_date DATE;
                    DECLARE v_end_date DATE;
                    DECLARE v_curr_date DATE;

                    DECLARE EXIT HANDLER FOR SQLEXCEPTION
                    BEGIN
                        ROLLBACK;
                        RESIGNAL;
                    END;

                    -- 1. Dimensões estáticas (Enums -> Texto legível para Power BI)
                    INSERT INTO `dim_department` (`DepartmentKey`, `DepartmentId`, `DepartmentName`) VALUES
                        (1, 0, 'IT'),
                        (2, 1, 'DEV'),
                        (3, 2, 'HR'),
                        (4, 3, 'Accounting'),
                        (5, 4, 'Sales'),
                        (6, 5, 'Marketing')
                    ON DUPLICATE KEY UPDATE
                        `DepartmentName` = VALUES(`DepartmentName`);

                    INSERT INTO `dim_order_status` (`OrderStatusKey`, `StatusId`, `StatusName`) VALUES
                        (1, 0, 'Opened'),
                        (2, 1, 'Pending'),
                        (3, 2, 'Approved'),
                        (4, 3, 'Ongoing'),
                        (5, 4, 'Rejected'),
                        (6, 5, 'Blocked'),
                        (7, 6, 'Returned'),
                        (8, 7, 'Return Rejected'),
                        (9, 8, 'Closed')
                    ON DUPLICATE KEY UPDATE
                        `StatusName` = VALUES(`StatusName`);

                    INSERT INTO `dim_return_condition` (`ReturnConditionKey`, `ConditionCode`, `ConditionName`, `IsReturned`, `IsDamaged`) VALUES
                        (1, 'NOT_RETURNED', 'Não Devolvido', 0, 0),
                        (2, 'UNDAMAGED', 'Bom Estado', 1, 0),
                        (3, 'DAMAGED', 'Danificado', 1, 1)
                    ON DUPLICATE KEY UPDATE
                        `ConditionName` = VALUES(`ConditionName`),
                        `IsReturned` = VALUES(`IsReturned`),
                        `IsDamaged` = VALUES(`IsDamaged`);

                    -- 2. DimDate (granularidade diária contínua + todas as datas existentes no OLTP)
                    SELECT
                        LEAST(
                            COALESCE((SELECT MIN(DATE(`CreationDate`)) FROM `Orders` WHERE `CreationDate` >= '2020-01-01'), CURDATE()),
                            COALESCE((SELECT MIN(DATE(`Date`)) FROM `Trackings` WHERE `Date` >= '2020-01-01'), CURDATE()),
                            DATE_SUB(CURDATE(), INTERVAL 30 DAY)
                        ),
                        GREATEST(
                            COALESCE((SELECT MAX(DATE(`CreationDate`)) FROM `Orders` WHERE `CreationDate` >= '2020-01-01'), CURDATE()),
                            COALESCE((SELECT MAX(DATE(`Date`)) FROM `Trackings` WHERE `Date` >= '2020-01-01'), CURDATE()),
                            DATE_ADD(CURDATE(), INTERVAL 30 DAY)
                        )
                    INTO v_start_date, v_end_date;

                    SET v_curr_date = v_start_date;
                    WHILE v_curr_date <= v_end_date DO
                        INSERT IGNORE INTO `dim_date` (
                            `DateKey`, `FullDate`, `Year`, `Quarter`, `Month`, `MonthName`,
                            `Day`, `DayOfWeek`, `DayName`, `WeekOfYear`, `IsWeekend`
                        )
                        VALUES (
                            CAST(DATE_FORMAT(v_curr_date, '%Y%m%d') AS UNSIGNED),
                            v_curr_date,
                            YEAR(v_curr_date),
                            QUARTER(v_curr_date),
                            MONTH(v_curr_date),
                            MONTHNAME(v_curr_date),
                            DAY(v_curr_date),
                            DAYOFWEEK(v_curr_date),
                            DAYNAME(v_curr_date),
                            WEEKOFYEAR(v_curr_date),
                            CASE WHEN DAYOFWEEK(v_curr_date) IN (1, 7) THEN 1 ELSE 0 END
                        );
                        SET v_curr_date = DATE_ADD(v_curr_date, INTERVAL 1 DAY);
                    END WHILE;

                    INSERT IGNORE INTO `dim_date` (
                        `DateKey`, `FullDate`, `Year`, `Quarter`, `Month`, `MonthName`,
                        `Day`, `DayOfWeek`, `DayName`, `WeekOfYear`, `IsWeekend`
                    )
                    SELECT
                        CAST(DATE_FORMAT(d.`Dt`, '%Y%m%d') AS UNSIGNED),
                        d.`Dt`,
                        YEAR(d.`Dt`),
                        QUARTER(d.`Dt`),
                        MONTH(d.`Dt`),
                        MONTHNAME(d.`Dt`),
                        DAY(d.`Dt`),
                        DAYOFWEEK(d.`Dt`),
                        DAYNAME(d.`Dt`),
                        WEEKOFYEAR(d.`Dt`),
                        CASE WHEN DAYOFWEEK(d.`Dt`) IN (1, 7) THEN 1 ELSE 0 END
                    FROM (
                        SELECT DISTINCT DATE(`CreationDate`) AS `Dt` FROM `Orders`
                        UNION
                        SELECT DISTINCT DATE(`Date`) AS `Dt` FROM `Trackings`
                    ) d
                    WHERE d.`Dt` IS NOT NULL;

                    -- 3. DimEquipment
                    INSERT INTO `dim_equipment` (`EquipmentId`, `Name`, `CategoryId`, `CategoryName`, `IsActive`, `MinStock`)
                    SELECT
                        e.`Id`,
                        e.`Name`,
                        e.`Category`,
                        CASE e.`Category`
                            WHEN 0 THEN 'Peripherals'
                            WHEN 1 THEN 'Monitors'
                            WHEN 2 THEN 'Audio'
                            WHEN 3 THEN 'Laptop'
                            WHEN 4 THEN 'Smartphones'
                            WHEN 5 THEN 'Connectivity'
                            WHEN 6 THEN 'Others'
                            ELSE 'Unknown'
                        END,
                        e.`IsActive`,
                        e.`MinStock`
                    FROM `Equipments` e
                    ON DUPLICATE KEY UPDATE
                        `Name` = VALUES(`Name`),
                        `CategoryId` = VALUES(`CategoryId`),
                        `CategoryName` = VALUES(`CategoryName`),
                        `IsActive` = VALUES(`IsActive`),
                        `MinStock` = VALUES(`MinStock`);

                    -- 4. DimUser
                    INSERT INTO `dim_user` (
                        `UserId`, `Name`, `Email`, `RoleId`, `RoleName`,
                        `DepartmentId`, `DepartmentName`, `TypeOfContractId`, `TypeOfContractName`, `IsActive`
                    )
                    SELECT
                        u.`Id`,
                        u.`Name`,
                        u.`Email`,
                        u.`Role`,
                        CASE u.`Role`
                            WHEN 0 THEN 'Trainee'
                            WHEN 1 THEN 'Employee'
                            WHEN 2 THEN 'Manager'
                            ELSE 'Unknown'
                        END,
                        u.`Department`,
                        CASE u.`Department`
                            WHEN 0 THEN 'IT'
                            WHEN 1 THEN 'DEV'
                            WHEN 2 THEN 'HR'
                            WHEN 3 THEN 'Accounting'
                            WHEN 4 THEN 'Sales'
                            WHEN 5 THEN 'Marketing'
                            ELSE 'Unknown'
                        END,
                        u.`TypeOfContract`,
                        CASE u.`TypeOfContract`
                            WHEN 0 THEN 'Temporary'
                            WHEN 1 THEN 'Permanent'
                            ELSE 'Unknown'
                        END,
                        u.`IsActive`
                    FROM `Users` u
                    ON DUPLICATE KEY UPDATE
                        `Name` = VALUES(`Name`),
                        `Email` = VALUES(`Email`),
                        `RoleId` = VALUES(`RoleId`),
                        `RoleName` = VALUES(`RoleName`),
                        `DepartmentId` = VALUES(`DepartmentId`),
                        `DepartmentName` = VALUES(`DepartmentName`),
                        `TypeOfContractId` = VALUES(`TypeOfContractId`),
                        `TypeOfContractName` = VALUES(`TypeOfContractName`),
                        `IsActive` = VALUES(`IsActive`);

                    -- 5. Recarregar Fact Tables dentro de transação
                    START TRANSACTION;

                    DELETE FROM `fact_order_items`;
                    DELETE FROM `fact_orders`;

                    INSERT INTO `fact_orders` (
                        `OrderId`,
                        `OrderDateKey`,
                        `ApprovalDateKey`,
                        `ReturnDateKey`,
                        `RequesterUserKey`,
                        `DepartmentKey`,
                        `ApproverUserKey`,
                        `OrderStatusKey`,
                        `ReturnConditionKey`,
                        `TotalItemsRequested`,
                        `TotalItemsReturned`,
                        `IsApproved`,
                        `IsReturned`,
                        `IsDamaged`,
                        `ApprovalTimeMinutes`,
                        `ApprovalTimeHours`
                    )
                    SELECT
                        o.`Id` AS `OrderId`,
                        CAST(DATE_FORMAT(o.`CreationDate`, '%Y%m%d') AS UNSIGNED) AS `OrderDateKey`,
                        CASE
                            WHEN app.`ApprovedAt` IS NOT NULL
                            THEN CAST(DATE_FORMAT(app.`ApprovedAt`, '%Y%m%d') AS UNSIGNED)
                            ELSE NULL
                        END AS `ApprovalDateKey`,
                        CASE
                            WHEN ret.`ReturnedAt` IS NOT NULL
                            THEN CAST(DATE_FORMAT(ret.`ReturnedAt`, '%Y%m%d') AS UNSIGNED)
                            WHEN o.`Status` IN (6, 7)
                            THEN CAST(DATE_FORMAT(o.`CreationDate`, '%Y%m%d') AS UNSIGNED)
                            ELSE NULL
                        END AS `ReturnDateKey`,
                        du_req.`UserKey` AS `RequesterUserKey`,
                        dd.`DepartmentKey` AS `DepartmentKey`,
                        du_app.`UserKey` AS `ApproverUserKey`,
                        dos.`OrderStatusKey` AS `OrderStatusKey`,
                        CASE
                            WHEN COALESCE(ret.`LatestReturnStatus`, CASE WHEN o.`Status` IN (6, 7) THEN o.`Status` ELSE NULL END) = 7 THEN 3
                            WHEN COALESCE(ret.`LatestReturnStatus`, CASE WHEN o.`Status` IN (6, 7) THEN o.`Status` ELSE NULL END) = 6 THEN 2
                            ELSE 1
                        END AS `ReturnConditionKey`,
                        COALESCE(oi_sum.`TotalQty`, 0) AS `TotalItemsRequested`,
                        CASE
                            WHEN COALESCE(ret.`LatestReturnStatus`, CASE WHEN o.`Status` IN (6, 7) THEN o.`Status` ELSE NULL END) IN (6, 7)
                            THEN COALESCE(oi_sum.`TotalQty`, 0)
                            ELSE 0
                        END AS `TotalItemsReturned`,
                        CASE
                            WHEN app.`ApprovedAt` IS NOT NULL OR o.`Status` IN (2, 3, 6, 7, 8)
                            THEN 1
                            ELSE 0
                        END AS `IsApproved`,
                        CASE
                            WHEN COALESCE(ret.`LatestReturnStatus`, CASE WHEN o.`Status` IN (6, 7) THEN o.`Status` ELSE NULL END) IN (6, 7)
                            THEN 1
                            ELSE 0
                        END AS `IsReturned`,
                        CASE
                            WHEN COALESCE(ret.`LatestReturnStatus`, CASE WHEN o.`Status` IN (6, 7) THEN o.`Status` ELSE NULL END) = 7
                            THEN 1
                            ELSE 0
                        END AS `IsDamaged`,
                        CASE
                            WHEN app.`ApprovedAt` IS NOT NULL AND app.`ApprovedAt` >= o.`CreationDate`
                            THEN ROUND(TIMESTAMPDIFF(SECOND, o.`CreationDate`, app.`ApprovedAt`) / 60.0, 2)
                            ELSE NULL
                        END AS `ApprovalTimeMinutes`,
                        CASE
                            WHEN app.`ApprovedAt` IS NOT NULL AND app.`ApprovedAt` >= o.`CreationDate`
                            THEN ROUND(TIMESTAMPDIFF(SECOND, o.`CreationDate`, app.`ApprovedAt`) / 3600.0, 2)
                            ELSE NULL
                        END AS `ApprovalTimeHours`
                    FROM `Orders` o
                    INNER JOIN `Users` u_req ON u_req.`Id` = o.`UserId`
                    INNER JOIN `dim_user` du_req ON du_req.`UserId` = u_req.`Id`
                    INNER JOIN `dim_department` dd ON dd.`DepartmentId` = u_req.`Department`
                    INNER JOIN `dim_order_status` dos ON dos.`StatusId` = o.`Status`
                    LEFT JOIN (
                        SELECT
                            t.`OrderId`,
                            MIN(t.`Date`) AS `ApprovedAt`,
                            CAST(SUBSTRING_INDEX(GROUP_CONCAT(t.`ApproverId` ORDER BY t.`Date` ASC, t.`Id` ASC), ',', 1) AS SIGNED) AS `TrackingApproverId`
                        FROM `Trackings` t
                        WHERE t.`Status` = 2
                        GROUP BY t.`OrderId`
                    ) app ON app.`OrderId` = o.`Id`
                    LEFT JOIN (
                        SELECT
                            t.`OrderId`,
                            MAX(t.`Date`) AS `ReturnedAt`,
                            CAST(SUBSTRING_INDEX(GROUP_CONCAT(t.`Status` ORDER BY t.`Date` DESC, t.`Id` DESC), ',', 1) AS SIGNED) AS `LatestReturnStatus`
                        FROM `Trackings` t
                        WHERE t.`Status` IN (6, 7)
                        GROUP BY t.`OrderId`
                    ) ret ON ret.`OrderId` = o.`Id`
                    LEFT JOIN `dim_user` du_app ON du_app.`UserId` = COALESCE(o.`ApproverId`, app.`TrackingApproverId`)
                    LEFT JOIN (
                        SELECT
                            oi.`OrderId`,
                            SUM(oi.`Quantity`) AS `TotalQty`
                        FROM `OrderItems` oi
                        GROUP BY oi.`OrderId`
                    ) oi_sum ON oi_sum.`OrderId` = o.`Id`;

                    INSERT INTO `fact_order_items` (
                        `OrderItemId`,
                        `OrderId`,
                        `OrderDateKey`,
                        `ReturnDateKey`,
                        `EquipmentKey`,
                        `RequesterUserKey`,
                        `DepartmentKey`,
                        `ApproverUserKey`,
                        `OrderStatusKey`,
                        `ReturnConditionKey`,
                        `QuantityRequested`,
                        `QuantityReturned`,
                        `QuantityReturnedUndamaged`,
                        `QuantityReturnedDamaged`
                    )
                    SELECT
                        oi.`Id` AS `OrderItemId`,
                        oi.`OrderId` AS `OrderId`,
                        fo.`OrderDateKey` AS `OrderDateKey`,
                        fo.`ReturnDateKey` AS `ReturnDateKey`,
                        de.`EquipmentKey` AS `EquipmentKey`,
                        fo.`RequesterUserKey` AS `RequesterUserKey`,
                        fo.`DepartmentKey` AS `DepartmentKey`,
                        fo.`ApproverUserKey` AS `ApproverUserKey`,
                        fo.`OrderStatusKey` AS `OrderStatusKey`,
                        fo.`ReturnConditionKey` AS `ReturnConditionKey`,
                        oi.`Quantity` AS `QuantityRequested`,
                        CASE WHEN fo.`IsReturned` = 1 THEN oi.`Quantity` ELSE 0 END AS `QuantityReturned`,
                        CASE WHEN fo.`ReturnConditionKey` = 2 THEN oi.`Quantity` ELSE 0 END AS `QuantityReturnedUndamaged`,
                        CASE WHEN fo.`ReturnConditionKey` = 3 THEN oi.`Quantity` ELSE 0 END AS `QuantityReturnedDamaged`
                    FROM `OrderItems` oi
                    INNER JOIN `fact_orders` fo ON fo.`OrderId` = oi.`OrderId`
                    INNER JOIN `dim_equipment` de ON de.`EquipmentId` = oi.`EquipmentId`;

                    COMMIT;
                END
                """);

            migrationBuilder.Sql("CALL `sp_refresh_olap`();", suppressTransaction: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS `sp_refresh_olap`;");

            migrationBuilder.DropTable(
                name: "fact_order_items");

            migrationBuilder.DropTable(
                name: "fact_orders");

            migrationBuilder.DropTable(
                name: "dim_equipment");

            migrationBuilder.DropTable(
                name: "dim_date");

            migrationBuilder.DropTable(
                name: "dim_department");

            migrationBuilder.DropTable(
                name: "dim_order_status");

            migrationBuilder.DropTable(
                name: "dim_return_condition");

            migrationBuilder.DropTable(
                name: "dim_user");
        }
    }
}
