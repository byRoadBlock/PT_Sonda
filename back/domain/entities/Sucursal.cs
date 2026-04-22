namespace domain.entities;

/// <summary>
/// Representa las sucursales de una empresa.
/// </summary>
public class Sucursal
{
    /// <summary>
    /// Obtiene o establece el identificador de la sucursal.
    /// </summary>
    public int IdSucursal { get; set; }

    /// <summary>
    /// Obtiene o establece el identificador de la empresa.
    /// </summary>
    public int IdEmpresa { get; set; }

    /// <summary>
    /// Obtiene o establece el nombre de la sucursal.
    /// </summary>
    public string NombreSucursal { get; set; } = null!;

    /// <summary>
    /// Obtiene o establece la ciudad de la sucursal.
    /// </summary>
    public string Ciudad { get; set; } = null!;

    /// <summary>
    /// Obtiene o establece la información adicional de la sucursal.
    /// </summary>
    public string? InformacionAdicional { get; set; }
}
