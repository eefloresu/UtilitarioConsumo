# UtilitarioConsumo

## Estructura de Modelos

El proyecto organiza los modelos en tres archivos principales dentro de la carpeta `Models`:

1. **Modelos de Consumo de Servicio**

   - Clases para los objetos JSON de consulta, pago y reversión de servicios.
   - Ejemplo: `RequestConsultaPagoServicio`, `ResponsePagoServicio`, `RequestReversionServicio`, etc.

2. **Modelos de Catálogo y Auditoría**

   - Entidades de catálogo como `Empresa`, `Servicio`, `CanalCatalogo`, `ConceptoCatalogo`, etc.
   - Incluyen campos de auditoría requeridos por el negocio.

3. **Modelos de Log y Pagos**
   - Clases para el registro de operaciones y pagos: `Log`, `LogH`, `Pagos`, `PagosH`.
   - Permiten trazabilidad y control de las transacciones.
