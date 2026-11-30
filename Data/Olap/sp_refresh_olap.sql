DROP PROCEDURE IF EXISTS `sp_refresh_olap`;

DELIMITER $$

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

    -- Garantir qualquer data fora do intervalo acima que exista em Orders ou Trackings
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
END$$

DELIMITER ;
