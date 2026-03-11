-- ================================================================================
-- Funcion:         fn_Customers_GetPaged
-- Descripcion:     Retorna el listado de clientes con opción de búsqueda por Id
--                  y soporte de paginación.
-- Recibe:          @PageNumber  -> Número de página a consultar
--                  @PageSize    -> Cantidad de registros por página
--                  @Id          -> (Opcional) Id del cliente específico
-- Retorna:         Una tabla con los clientes filtrados y el total de registros
-- ================================================================================
CREATE OR ALTER FUNCTION dbo.fn_Customers_GetPaged
(
    @PageNumber INT = 1,
    @PageSize   INT = 10,
    @Id         INT = NULL
)
RETURNS @Customers TABLE
(
     id          INT
    ,name        NVARCHAR(255)
    ,phone       NVARCHAR(50)
    ,account_id  INT
    ,active      BIT
    ,created_at  DATETIME2(7)
    ,updated_at  DATETIME2(7)
    ,totalCount  INT
)
AS
BEGIN

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1   SET @PageSize = 10;

    INSERT INTO @Customers
    SELECT
        t.id,
        t.name,
        t.phone,
        t.account_id,
        t.active,
        t.created_at,
        t.updated_at,
        t.totalCount
    FROM
    (
        SELECT
            c.id,
            c.name,
            c.phone,
            c.account_id,
            c.active,
            c.created_at,
            c.updated_at,
            COUNT(*) OVER() AS TotalCount,
            ROW_NUMBER() OVER (ORDER BY c.id) AS RowNum
        FROM dbo.customers c
        WHERE (@Id IS NULL OR c.id = @Id)
    ) AS t
    WHERE t.RowNum BETWEEN ((@PageNumber - 1) * @PageSize + 1)
                       AND (@PageNumber * @PageSize);

    RETURN;
END
GO