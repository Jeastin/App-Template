USE Losar_dev
GO

CREATE OR ALTER FUNCTION dbo.fn_get_credits
(
    @PageNumber INT = 1,
    @PageSize   INT = 10,
    @Id         INT = NULL
)
RETURNS @Credits TABLE
(
    id INT,
    order_id INT,
    closed BIT,

    interest_rate DECIMAL(5,2),
    period_id INT,
    duration INT,

    notes NVARCHAR(500),
    expiration_date DATETIME2,

    created_at DATETIME2,
    created_by INT,
    updated_at DATETIME2,
    updated_by INT,

    TotalCount INT
)
AS
BEGIN

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1   SET @PageSize = 10;

    INSERT INTO @Credits
    SELECT
        temp.id,
        temp.order_id,
        temp.closed,
        temp.interest_rate,
        temp.period_id,
        temp.duration,

        temp.notes,
        temp.expiration_date,

        temp.created_at,
        temp.created_by,
        temp.updated_at,
        temp.updated_by,

        temp.TotalCount
    FROM
    (
        SELECT
            c.id,
            c.order_id,
            c.closed,

            c.interest_rate,
            c.period_id,
            c.duration,

            c.notes,
            c.expiration_date,

            c.created_at,
            c.created_by,
            c.updated_at,
            c.updated_by,

            COUNT(*) OVER() AS TotalCount,
            ROW_NUMBER() OVER (ORDER BY c.id) AS RowNumber

        FROM dbo.credits c
        INNER JOIN dbo.orders o ON o.id = c.order_id
        WHERE (@Id IS NULL OR c.id = @Id)

    ) AS temp
    WHERE temp.RowNumber BETWEEN ((@PageNumber - 1) * @PageSize + 1)
                            AND (@PageNumber * @PageSize);

    RETURN;
END
GO