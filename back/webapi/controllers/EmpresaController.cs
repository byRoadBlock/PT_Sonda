
using Microsoft.AspNetCore.Mvc;
using application.interfaces.repositories;
using application.interfaces.helpers;
using domain.dto;
using webapi.response;
using infrastructure.helpers;
using Newtonsoft.Json;


namespace webapi.controllers;

/// <summary>
/// Controlador para gestionar las operaciones de empresa.
/// Pasamos por DI(repositorio, logger)
/// </summary>
/// <param name="repo">Repositorio de empresas</param>
/// <param name="log">Logger para registrar eventos</param>
//[Authorize]
[Produces("application/json")]
[ApiController]
[Route("api/[controller]")]
public class EmpresaController(IEmpresaRepository repo) : ControllerBase
{

    private readonly IHelperBase<EmpresaDto> Helper = new HelperEmpresa(repo);

    /// <summary>   
    /// Obtiene todas las empresas.
    /// </summary>
    /// <returns></returns>
    [HttpGet()]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var result = await Helper.GetAll(-1);
            if (result == null) return NotFound(new ApiResponse<string>("Empresa no encontrada") { Estado = false, Errores = new List<string>() });
            return Ok(new ApiResponse<string>(JsonConvert.SerializeObject(result)) { Estado = true, Errores = new List<string>() });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al obtener todas las empresas") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }

    /// <summary>
    /// Obtiene una empresa por su ID.
    /// </summary>
    /// <param name="idEmpresa">Identificador de la empresa a obtener</param>
    /// <returns></returns>
    [HttpGet("{idEmpresa:int}")]
    public async Task<IActionResult> GetById(int idEmpresa)
    {
        try
        {
            var result = await Helper.GetById(idEmpresa);
            if (result == null) return NotFound(new ApiResponse<string>("Empresa no encontrada") { Estado = false, Errores = new List<string>() });
            return Ok(new ApiResponse<string>(JsonConvert.SerializeObject(result)) { Estado = true, Errores = new List<string>() });

        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al obtener todas las empresas") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }

    // /// <summary>
    // /// Obtiene el número total de empresas.
    // /// </summary>
    // /// <returns></returns>
    // [HttpGet("count")]
    // public async Task<IActionResult> GetCount()
    // {
    //     try
    //     {
    //         var count = await _repo.GetCountEmpresasAsync();
    //         return Ok(new { Count = count });
    //     }
    //     catch (Exception ex)
    //     {
    //         return StatusCode(500, "Error interno del servidor");
    //     }
    // }

    /// <summary>
    /// Crea una nueva empresa.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EmpresaDto dto)
    {
        try
        {
            var IdEmpresa = await Helper.Create(dto);
            return CreatedAtAction(nameof(GetById), new { IdEmpresa }, new { IdEmpresa = IdEmpresa });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al crear la empresa") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }

    /// <summary>
    /// Actualiza una empresa existente.
    /// </summary>
    /// <param name="idEmpresa">Identificador de la empresa a actualizar</param>
    /// <param name="empresa">Objeto que contiene los datos actualizados de la empresa</param>
    /// <returns></returns>
    [HttpPut("{idEmpresa:int}")]
    public async Task<IActionResult> Update(int idEmpresa, [FromBody] EmpresaDto empresa)
    {
        try
        {
            var updated = await Helper.Update(idEmpresa, empresa);
            if (updated == null) return NotFound(new ApiResponse<string>("Empresa no encontrada") { Estado = false, Errores = new List<string>() });
            return Ok(new ApiResponse<string>(JsonConvert.SerializeObject(updated)) { Estado = true, Errores = new List<string>() });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al actualizar la empresa") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }

    /// <summary>
    /// Elimina una empresa existente.
    /// </summary>
    /// <param name="idEmpresa">Identificador de la empresa a eliminar</param>
    /// <returns></returns>
    [HttpDelete("{idEmpresa:int}")]
    public async Task<IActionResult> Delete(int idEmpresa)
    {
        try
        {
            var deleted = await Helper.Delete(idEmpresa);
            if (!deleted) return NotFound(new ApiResponse<string>("Empresa no encontrada") { Estado = false, Errores = new List<string>() });
            return Ok(new ApiResponse<string>(JsonConvert.SerializeObject(deleted)) { Estado = true, Errores = new List<string>() });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al eliminar la empresa") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }
}

