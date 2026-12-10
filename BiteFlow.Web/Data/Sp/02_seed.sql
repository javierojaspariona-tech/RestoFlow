USE BiteFlowDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Rol)
BEGIN
    INSERT dbo.Rol(Nombre) VALUES (N'Administrador'), (N'Cajero'), (N'Cliente');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categoria)
BEGIN
    INSERT dbo.Categoria(Nombre, Descripcion, Activo) VALUES
    (N'Platos', N'Platos principales', 1),
    (N'Bebidas', N'Bebidas frías y calientes', 1),
    (N'Postres', N'Postres y dulces', 1);
END;
GO

INSERT dbo.Categoria(Nombre, Descripcion, Activo)
SELECT v.Nombre, v.Descripcion, 1
FROM (VALUES
    (N'Entradas', N'Para empezar')
) v(Nombre, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categoria c WHERE c.Nombre = v.Nombre);
GO

/* ===== PRODUCTO ===== */
;WITH ProductosSeed AS (
    SELECT * FROM (VALUES
        (N'Entradas', N'Papa a la Huancaína',          N'Papa sancochada con crema de ají amarillo y huevo',        CAST(14.00 AS DECIMAL(10,2)), N'/image/Papa a la Huancaína Tradicional-1.png'),
        (N'Entradas', N'Anticuchos',                   N'Brochetas de corazón con papa y ají',                      CAST(18.00 AS DECIMAL(10,2)), N'/image/Anticuchos peruanos con ají y papa-2.png'),
        (N'Entradas', N'Tequeños',                     N'Ocho piezas con guacamole',                                CAST(15.00 AS DECIMAL(10,2)), N'/image/Tequeños Dorados con Guacamole-3.png'),
        (N'Platos',   N'Pollo a la plancha',           N'Plato de demostración',                                    CAST(22.00 AS DECIMAL(10,2)), N'/image/Pollo a la parrilla con guarnición variada.png'),
        (N'Platos',   N'Lomo Saltado',                 N'Lomo fino salteado con cebolla, tomate, papas y arroz',    CAST(28.00 AS DECIMAL(10,2)), N'/image/Lomo saltado peruano con arroz y papas fritas-4.png'),
        (N'Platos',   N'Ají de Gallina',               N'Gallina deshilachada en crema de ají amarillo con arroz',  CAST(24.00 AS DECIMAL(10,2)), N'/image/Ají de gallina con arroz blanco-5.png'),
        (N'Platos',   N'Tallarines Verdes con Bistec', N'Tallarines al pesto peruano con bistec a la plancha',      CAST(25.00 AS DECIMAL(10,2)), N'/image/Tallarines al pesto con bistec a la parrilla-6.png'),
        (N'Platos',   N'Arroz con Mariscos',           N'Arroz meloso con mariscos frescos',                        CAST(32.00 AS DECIMAL(10,2)), N'/image/Arroz peruano con mariscos y lima.png'),
        (N'Bebidas',  N'Limonada',                     N'Bebida de demostración',                                   CAST(7.00  AS DECIMAL(10,2)), N'/image/Limonada de lima con menta y hielo.png'),
        (N'Bebidas',  N'Chicha Morada',                N'Jarra personal de chicha morada',                          CAST(8.00  AS DECIMAL(10,2)), N'/image/Chicha morada con lima y maíz morado.png'),
        (N'Bebidas',  N'Maracuyá',                     N'Jugo natural de maracuyá',                                 CAST(8.00  AS DECIMAL(10,2)), N'/image/Zumo de maracuyá con menta y hielo.png'),
        (N'Bebidas',  N'Inca Kola 500ml',              N'Gaseosa personal',                                         CAST(6.00  AS DECIMAL(10,2)), N'/image/Refrescante Inca Kola con hielo.png'),
        (N'Bebidas',  N'Café Americano',               N'Café recién preparado',                                    CAST(6.00  AS DECIMAL(10,2)), N'/image/Café americano humeante con granos de café.png'),
        (N'Postres',  N'Cheesecake',                   N'Postre de demostración',                                   CAST(10.00 AS DECIMAL(10,2)), N'/image/Tarta de queso con frutos rojos y menta.png'),
        (N'Postres',  N'Suspiro a la Limeña',          N'Manjar blanco con merengue al oporto',                     CAST(12.00 AS DECIMAL(10,2)), N'/image/Suspiro a la limeña con merengue y canela.png'),
        (N'Postres',  N'Tres Leches',                  N'Bizcocho bañado en tres leches',                           CAST(11.00 AS DECIMAL(10,2)), N'/image/Tarta tres leches con fresa y canela.png'),
        (N'Postres',  N'Helado (2 bolas)',             N'Vainilla, chocolate o fresa',                              CAST(9.00  AS DECIMAL(10,2)), N'/image/Helado de Chocolate y Vainilla con Fresas.png')
    ) v(Categoria, Nombre, Descripcion, Precio, ImagenURL)
)
-- 1) Actualiza ImagenURL si el producto ya existía
UPDATE p
SET p.ImagenURL = s.ImagenURL
FROM dbo.Producto p
JOIN ProductosSeed s ON s.Nombre = p.Nombre
WHERE ISNULL(p.ImagenURL, N'') <> s.ImagenURL;

-- 2) Inserta los productos que faltan
INSERT dbo.Producto(IdCategoria, Nombre, Descripcion, Precio, ImagenURL, Disponible, Activo, FechaCreacion)
SELECT c.IdCategoria, s.Nombre, s.Descripcion, s.Precio, s.ImagenURL, 1, 1, SYSDATETIME()
FROM ProductosSeed s
JOIN dbo.Categoria c ON c.Nombre = s.Categoria
WHERE NOT EXISTS (SELECT 1 FROM dbo.Producto p WHERE p.Nombre = s.Nombre);
GO

/* ===== PEDIDO + DETALLEPEDIDO + PAGO (requiere 03_usuarios_prueba.sql) ===== */
DECLARE @cli INT = (SELECT c.IdCliente FROM dbo.Cliente c JOIN dbo.Usuario u ON u.IdUsuario = c.IdUsuario WHERE u.Correo = N'cliente@biteflow.local');
DECLARE @caj INT = (SELECT IdUsuario FROM dbo.Usuario WHERE Correo = N'cajero@biteflow.local');
IF @cli IS NULL OR @caj IS NULL
    THROW 50001, 'Ejecuta primero 03_usuarios_prueba.sql (faltan el cliente o el cajero de prueba).', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Pedido WHERE Codigo LIKE N'DEMO-%')
BEGIN
    INSERT dbo.Pedido(IdCliente, Codigo, Modalidad, NumeroMesa, Estado, Subtotal, Igv, Total, FechaPedido, Observacion) VALUES
    (@cli, N'DEMO-001', N'ParaLlevar', NULL, N'Pendiente', 0, 0, 0, DATEADD(DAY, -3, SYSDATETIME()), NULL),
    (@cli, N'DEMO-002', N'Mesa',       4,    N'Pendiente', 0, 0, 0, DATEADD(DAY, -2, SYSDATETIME()), N'Sin ají, por favor'),
    (@cli, N'DEMO-003', N'ParaLlevar', NULL, N'Pendiente', 0, 0, 0, DATEADD(DAY, -1, SYSDATETIME()), NULL),
    (@cli, N'DEMO-004', N'Mesa',       5,    N'Pendiente', 0, 0, 0, SYSDATETIME(),                   NULL),
    (@cli, N'DEMO-005', N'ParaLlevar', NULL, N'Pendiente', 0, 0, 0, SYSDATETIME(),                   N'Para recoger en 15 min'),
    (@cli, N'DEMO-006', N'ParaLlevar', NULL, N'Anulado',   0, 0, 0, DATEADD(DAY, -1, SYSDATETIME()), N'Cliente canceló');

    INSERT dbo.DetallePedido(IdPedido, IdProducto, NombreProducto, Cantidad, PrecioUnitario)
    SELECT pe.IdPedido, pr.IdProducto, pr.Nombre, v.Cantidad, pr.Precio
    FROM (VALUES
        (N'DEMO-001', N'Lomo Saltado', 2),
        (N'DEMO-001', N'Chicha Morada', 2),
        (N'DEMO-002', N'Ají de Gallina', 1),
        (N'DEMO-002', N'Limonada', 1),
        (N'DEMO-002', N'Suspiro a la Limeña', 1),
        (N'DEMO-003', N'Arroz con Mariscos', 1),
        (N'DEMO-003', N'Maracuyá', 1),
        (N'DEMO-004', N'Tallarines Verdes con Bistec', 2),
        (N'DEMO-004', N'Inca Kola 500ml', 2),
        (N'DEMO-004', N'Tres Leches', 1),
        (N'DEMO-005', N'Anticuchos', 1),
        (N'DEMO-005', N'Café Americano', 1),
        (N'DEMO-006', N'Tequeños', 1),
        (N'DEMO-006', N'Helado (2 bolas)', 1)
    ) v(Codigo, Producto, Cantidad)
    JOIN dbo.Pedido pe   ON pe.Codigo = v.Codigo
    JOIN dbo.Producto pr ON pr.Nombre = v.Producto;

    UPDATE pe
    SET Total    = t.Total,
        Igv      = ROUND(t.Total * 18 / 118, 2),
        Subtotal = t.Total - ROUND(t.Total * 18 / 118, 2)
    FROM dbo.Pedido pe
    JOIN (SELECT IdPedido, SUM(Importe) AS Total FROM dbo.DetallePedido GROUP BY IdPedido) t ON t.IdPedido = pe.IdPedido
    WHERE pe.Codigo LIKE N'DEMO-%';

    DECLARE @id BIGINT, @total DECIMAL(12,2);

    SELECT @id = IdPedido, @total = Total FROM dbo.Pedido WHERE Codigo = N'DEMO-001';
    EXEC dbo.sp_registrar_pago @id, @caj, N'Efectivo', @total;
    SELECT @id = IdPedido, @total = Total FROM dbo.Pedido WHERE Codigo = N'DEMO-002';
    EXEC dbo.sp_registrar_pago @id, @caj, N'YapePlin', @total;
    SELECT @id = IdPedido, @total = Total FROM dbo.Pedido WHERE Codigo = N'DEMO-003';
    EXEC dbo.sp_registrar_pago @id, @caj, N'Tarjeta', @total;

    UPDATE pg SET FechaPago = DATEADD(MINUTE, 20, pe.FechaPedido)
    FROM dbo.Pago pg JOIN dbo.Pedido pe ON pe.IdPedido = pg.IdPedido
    WHERE pe.Codigo LIKE N'DEMO-%';
END;
GO

SELECT Codigo, Modalidad, NumeroMesa, Estado, Subtotal, Igv, Total FROM dbo.Pedido WHERE Codigo LIKE N'DEMO-%' ORDER BY Codigo;
GO
