USE Losar_dev
GO

CREATE OR ALTER FUNCTION dbo.fn_get_scheduled_transactions_by_credit_id
(
    @CreditId INT
)
RETURNS @Result TABLE
(
    id INT,
    amount DECIMAL(18,2),
    name NVARCHAR(255),
    notes NVARCHAR(500),
    active BIT,
    created_at DATETIME2,
    updated_at DATETIME2,
    credit_id INT,
    processed_by INT,
    processed BIT,
    processed_at DATETIME2,
    due_date DATE
)
AS
BEGIN

    INSERT INTO @Result
    SELECT *
    FROM
    (
        -- schedule transactions processed
        SELECT 
            st.id,
            st.amount,
            st.name,
            st.notes,
            st.active,
            st.created_at,
            st.updated_at,
            st.credit_id,
            st.processed_by,
            st.processed,
            st.processed_at,
            st.due_date
        FROM scheduled_transactions st
        WHERE st.credit_id = @CreditId
        AND st.processed = 1

        UNION ALL

        -- The next schedule transaction to process (the oldest)
        SELECT TOP 1
            st.id,
            st.amount,
            st.name,
            st.notes,
            st.active,
            st.created_at,
            st.updated_at,
            st.credit_id,
            st.processed_by,
            st.processed,
            st.processed_at,
            st.due_date
        FROM scheduled_transactions st
        WHERE st.credit_id = @CreditId
        AND st.processed = 0
        ORDER BY st.due_date ASC
    ) AS temp
    ORDER BY temp.due_date DESC;

    RETURN;

END
GO