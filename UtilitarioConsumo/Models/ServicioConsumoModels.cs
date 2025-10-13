using System.Collections.Generic;

public class Canal
{
    public string codigo { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
}

public class Respuesta
{
    public string codigo { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
}

public class Identificador
{
    public string codigo { get; set; } = string.Empty;
    public string valor { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
}

public class Concepto
{
    public string codigo { get; set; } = string.Empty;
    public string valor { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
}

public class RequestConsultaPagoServicio
{
    public HeaderConsulta header { get; set; } = new();
    public BodyConsulta body { get; set; } = new();
}

public class HeaderConsulta
{
    public string user { get; set; } = string.Empty;
    public Canal canal { get; set; } = new();
    public string codigoPetision { get; set; } = string.Empty;
}

public class BodyConsulta
{
    public string servicio { get; set; } = string.Empty;
    public List<Identificador> criterios { get; set; } = new();
    public string codigoEmpresa { get; set; } = string.Empty;
}

public class ResponseConsultaPagoServicio
{
    public HeaderConsultaResponse header { get; set; } = new();
    public BodyConsultaResponse body { get; set; } = new();
}

public class HeaderConsultaResponse
{
    public string user { get; set; } = string.Empty;
    public Respuesta respuesta { get; set; } = new();
    public string codigoPetision { get; set; } = string.Empty;
    public string mensajeTecnico { get; set; } = string.Empty;
}

public class BodyConsultaResponse
{
    public string codigoEmpresa { get; set; } = string.Empty;
    public string codigoServicio { get; set; } = string.Empty;
    public List<Identificador> identificadores { get; set; } = new();
    public List<Concepto> conceptos { get; set; } = new();
    public string total { get; set; } = string.Empty;
    public string moneda { get; set; } = string.Empty;
    public string referenciaTercero { get; set; } = string.Empty;
}

public class RequestPagoServicio
{
    public HeaderConsulta header { get; set; } = new();
    public BodyPago body { get; set; } = new();
}

public class BodyPago
{
    public string codigoEmpresa { get; set; } = string.Empty;
    public string codigoServicio { get; set; } = string.Empty;
    public List<Identificador> identificadores { get; set; } = new();
    public List<Concepto> conceptos { get; set; } = new();
    public string total { get; set; } = string.Empty;
    public string moneda { get; set; } = string.Empty;
    public string referenciaTercero { get; set; } = string.Empty;
}

public class ResponsePagoServicio
{
    public HeaderConsultaResponse header { get; set; } = new();
    public BodyPagoResponse body { get; set; } = new();
}

public class BodyPagoResponse
{
    public string codigoEmpresa { get; set; } = string.Empty;
    public string codigoServicio { get; set; } = string.Empty;
    public string fecha { get; set; } = string.Empty;
    public string hora { get; set; } = string.Empty;
    public string tiempoEjecucion { get; set; } = string.Empty;
    public string total { get; set; } = string.Empty;
    public string moneda { get; set; } = string.Empty;
    public string referenciaTercero { get; set; } = string.Empty;
}

public class RequestReversionServicio
{
    public HeaderConsulta header { get; set; } = new();
    public BodyPago body { get; set; } = new();
}

public class ResponseReversionServicio
{
    public HeaderConsultaResponse header { get; set; } = new();
    public BodyPagoResponse body { get; set; } = new();
}
