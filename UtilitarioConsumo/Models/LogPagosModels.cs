using System;

public class Log
{
    public int id { get; set; }
    public int empresa { get; set; }
    public int servicio { get; set; }
    public DateTime fecha { get; set; }
    public TimeSpan hora { get; set; }
    public string operacion { get; set; } = string.Empty; // C, P, R
    public string codigoPetision { get; set; } = string.Empty;
    public string jsonDatos { get; set; } = string.Empty;
    public string codigoMensaje { get; set; } = string.Empty;
    public string mensajeError { get; set; } = string.Empty;
    public string usuario { get; set; } = string.Empty;
}

public class LogH : Log
{
    // Hereda todos los campos de Log
}

public class Pagos
{
    public int id { get; set; }
    public int empresa { get; set; }
    public int servicio { get; set; }
    public DateTime fecha { get; set; }
    public TimeSpan hora { get; set; }
    public string referenciaBanco { get; set; } = string.Empty;
    public string referenciaTercero { get; set; } = string.Empty;
    public string codigoPetision { get; set; } = string.Empty;
    public decimal montoTotal { get; set; }
    public string estado { get; set; } = string.Empty; // P o R
    public string usuario { get; set; } = string.Empty;
}

public class PagosH : Pagos
{
    // Hereda todos los campos de Pagos
}