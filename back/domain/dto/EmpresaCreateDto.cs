namespace domain.dto;

/// <summary>
/// Representa una empresa.
/// </summary>
public class EmpresaDto { 

    /// <summary>
    /// Obtiene o establece el identificador de la empresa.
    /// </summary>
    public int IdEmpresa { get; set; } 

    /// <summary>
    /// Obtiene o establece el nombre de la empresa.
    /// </summary>
    public string NombreEmpresa { get; set; } = null!; 

    /// <summary>
    /// Obtiene o establece el RUT de la empresa.
    /// </summary>
    public string RutEmpresa { get; set; } = null!; 

    /// <summary>
    /// Obtiene o establece el estado de la empresa.
    /// </summary>
    public string Estado { get; set; } = null!;
}