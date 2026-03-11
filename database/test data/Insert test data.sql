BEGIN TRY
    BEGIN TRAN;

    -- 1️ Crear account con id = 1 si no existe
    IF NOT EXISTS (SELECT 1 FROM dbo.accounts WHERE id = 1)
    BEGIN
        SET IDENTITY_INSERT dbo.accounts ON;

        INSERT INTO dbo.accounts
        (
            id,
            name,
            active,
            created_at,
            updated_at
        )
        VALUES
        (
            1,
            'Account Principal',
            1,
            SYSDATETIME(),
            SYSDATETIME()
        );

        SET IDENTITY_INSERT dbo.accounts OFF;
    END

    -- 2️ Insertar 100 customers ligados al account 1
    DECLARE @i INT = 1;

    WHILE @i <= 100
    BEGIN
        INSERT INTO dbo.customers
        (
            name,
            phone,
            active,
            created_at,
            updated_at
        )
        VALUES
        (
            CONCAT('Cliente ', @i),
            CONCAT('555-000-', RIGHT('000' + CAST(@i AS VARCHAR(3)), 3)),
            1,  -- 🔗 Todos ligados al account 1
            SYSDATETIME(),
            SYSDATETIME()
        );

        INSERT INTO dbo.customer_accounts
        (
            customer_id,
            account_id,
            active
        )
        VALUES
        (
            @i,
            1,  
            1
        );

        SET @i += 1;
    END

    -- 3 Insertar Status owners enums

    INSERT INTO owner_status_enum
    (
        name
    )
    VALUES
    ('Order'),
    ('Customer'),
    ('ScheduleTransaction');


    -- 4 Insertar Statuses 

    --Order Statuses
    INSERT INTO statuses
    (
        name, owner_status_id, active
    )
    VALUES
    ('Crédito Abierto', 1, 1),
    ('Mora', 1, 1),
    ('Cobro Próximo', 1, 1),
    ('Al día', 1, 1),
    ('Cerrada', 1, 1),
    ('Al Cobro', 1, 1);

    --Customer Statuses
    INSERT INTO statuses
    (
        name, owner_status_id, active
    )
    VALUES
    ('Mora', 2, 1),
    ('Cobro Próximo', 2, 1),
    ('Al día', 2, 1),
    ('Al Cobro', 2, 1);
    

    --ScheduleTransaction statuses
    INSERT INTO statuses 
    (
        name, owner_status_id, active
    )
    VALUES
    ('Mora', 3, 1),
    ('Cobro Próximo', 3, 1),
    ('Al día', 3, 1),
    ('Al Cobro', 3, 1);


    -- 5 Insertar Order Payment Types

    INSERT INTO order_payment_types (name, description)
    VALUES 
    ('cash', 'Contado'),
    ('credit', 'Pago a crédito');

    -- 6 Insertar Ordenes

    INSERT INTO orders
    (name, investment, profit, customer_id, account_id, active, payment_type_id, created_at, updated_at)
    VALUES
    ('Order 1', 20000, 15000, 1, 1, 1, 1, GETUTCDATE(), GETUTCDATE()),
    ('Order 2', 18000, 12000, 1, 1, 1, 2, GETUTCDATE(), GETUTCDATE()),
    ('Order 3', 15000, 10000, 1, 1, 1, 1, GETUTCDATE(), GETUTCDATE()),
    ('Order 4', 22000, 16000, 1, 1, 1, 2, GETUTCDATE(), GETUTCDATE()),
    ('Order 5', 17000, 11000, 1, 1, 1, 1, GETUTCDATE(), GETUTCDATE()),

    ('Order 6', 21000, 14000, 2, 1, 1, 2, GETUTCDATE(), GETUTCDATE()),
    ('Order 7', 20000, 15000, 3, 1, 1, 1, GETUTCDATE(), GETUTCDATE()),
    ('Order 8', 16000, 9000, 4, 1, 1, 2, GETUTCDATE(), GETUTCDATE()),
    ('Order 9', 14000, 8000, 5, 1, 1, 1, GETUTCDATE(), GETUTCDATE()),
    ('Order 10', 23000, 17000, 6, 1, 1, 2, GETUTCDATE(), GETUTCDATE()),

    ('Order 11', 19500, 13000, 7, 1, 1, 1, GETUTCDATE(), GETUTCDATE()),
    ('Order 12', 20500, 14500, 8, 1, 1, 2, GETUTCDATE(), GETUTCDATE()),
    ('Order 13', 17500, 11500, 9, 1, 1, 1, GETUTCDATE(), GETUTCDATE()),
    ('Order 14', 18500, 12500, 10, 1, 1, 2,  GETUTCDATE(), GETUTCDATE()),
    ('Order 15', 21000, 15000, 2, 1, 1, 1,  GETUTCDATE(), GETUTCDATE()),

    ('Order 16', 22000, 15500, 3, 1, 1, 2,  GETUTCDATE(), GETUTCDATE()),
    ('Order 17', 20000, 14000, 4, 1, 1, 1,  GETUTCDATE(), GETUTCDATE()),
    ('Order 18', 16500, 10500, 5, 1, 1, 2,  GETUTCDATE(), GETUTCDATE()),
    ('Order 19', 19000, 13500, 6, 1, 1, 1,  GETUTCDATE(), GETUTCDATE()),
    ('Order 20', 21000, 14500, 7, 1, 1, 2,  GETUTCDATE(), GETUTCDATE()),

    ('Order 21', 17500, 12000, 8, 1, 1, 1,  GETUTCDATE(), GETUTCDATE()),
    ('Order 22', 18500, 13000, 9, 1, 1, 2,  GETUTCDATE(), GETUTCDATE()),

    ('Order 23', 20000, 15000, 10, 1, 0, 1,  GETUTCDATE(), GETUTCDATE()),
    ('Order 24', 21000, 15500, 3, 1, 0, 2,  GETUTCDATE(), GETUTCDATE()),
    ('Order 25', 19500, 14000, 4, 1, 0, 1,  GETUTCDATE(), GETUTCDATE());

    -- 7 Credit Periods
    INSERT INTO credit_periods (name, days)
    VALUES
    ('daily', 1),
    ('weekly', 7),
    ('biweekly', 15),
    ('monthly', 30);

    -- 8 Credits

    INSERT INTO credits
    (
        order_id,
        closed,
        interest_rate,
        period_id,
        duration,
        notes,
        expiration_date,
        created_at,
        created_by,
        updated_at,
        updated_by
    )
    SELECT
        o.id,
        0,
        (o.profit * 100.0 / o.investment) AS interest_rate,
        4, -- monthly
        1, -- 1 periodo
        'Credito generado automaticamente',
        DATEADD(DAY,30,GETUTCDATE()),
        GETUTCDATE(),
        1,
        GETUTCDATE(),
        1
    FROM orders o
    WHERE o.payment_type_id = (SELECT id FROM order_payment_types where [name] = 'credit'); --credits

    -- 9 Schedule Transactions

    INSERT INTO scheduled_transactions
    (
        amount,
        name,
        notes,
        active,
        created_at,
        updated_at,
        credit_id,
        processed_by,
        processed,
        processed_at,
        due_date
    )
    SELECT
        (o.investment + o.profit) / c.duration,
        CONCAT('Installment ', n.number),
        'Generated installment',
        1,
        GETUTCDATE(),
        GETUTCDATE(),
        c.id,
        NULL,
        0,
        NULL,
        DATEADD(DAY, cp.days * n.number, GETUTCDATE())
    FROM credits c
    JOIN orders o ON o.id = c.order_id
    JOIN credit_periods cp ON cp.id = c.period_id
    JOIN (
        SELECT 1 AS number
        UNION SELECT 2
        UNION SELECT 3
        UNION SELECT 4
        UNION SELECT 5
        UNION SELECT 6
        UNION SELECT 7
        UNION SELECT 8
    ) n ON n.number <= c.duration;


    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
