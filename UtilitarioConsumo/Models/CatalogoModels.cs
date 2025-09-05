using System;

public class Auditoria
{
    public string usuarioCreacion { get; set; } = string.Empty;
    public string usuarioUltimaModificacion { get; set; } = string.Empty;
    public DateTime fechaCreacion { get; set; }
    public DateTime fechaUltimaModificacion { get; set; }
}

public class Empresa : Auditoria
{
    public int id { get; set; }
    public string descripcion { get; set; } = string.Empty;
    public string estadoRegistro { get; set; } = string.Empty;
}

public class Servicio : Auditoria
{
    public int id { get; set; }
    public string descripcion { get; set; } = string.Empty;
    public string estadoRegistro { get; set; } = string.Empty;
    public int idEmpresa { get; set; }
}

public class CanalCatalogo : Auditoria
{
    public string codigo { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
    public string estadoRegistro { get; set; } = string.Empty;
}

public class CriterioCatalogo : Auditoria
{
    public string codigo { get; set; } = string.Empty;
    public string valor { get; set; } = string.Empty;
    public string estadoRegistro { get; set; } = string.Empty;
}

public class IdentificadorCatalogo : Auditoria
{
    public string codigo { get; set; } = string.Empty;
    public string valor { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
    public string estadoRegistro { get; set; } = string.Empty;
}

public class ConceptoCatalogo : Auditoria
{
    public string codigo { get; set; } = string.Empty;
    public string valor { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
    public string estadoRegistro { get; set; } = string.Empty;
}

public class Moneda : Auditoria
{
    public string codigo { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
    public string estadoRegistro { get; set; } = string.Empty;
}