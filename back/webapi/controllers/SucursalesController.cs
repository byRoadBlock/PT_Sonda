
using Microsoft.AspNetCore.Mvc;
using application.interfaces.repositories;
using application.interfaces.helpers;
using domain.dto;
using webapi.response;
using infrastructure.helpers;
using Newtonsoft.Json;


namespace webapi.controllers;

/// <summary>
/// Controlador para gestionar las operaciones de sucursal.
/// Pasamos por DI(repositorio, logger)
/// </summary>
/// <param name="repo">Repositorio de sucursales</param>
/// <param name="log">Logger para registrar eventos</param>
//[Authorize]
[Produces("application/json")]
[ApiController]
[Route("api/[controller]")]
// [Autorize] // podriamos implementar un filteratributte e invocar llamadas onexecuting y hacer validacioness
public class SucursalesController(ISucursalRepository repo) : ControllerBase
{

    private readonly IHelperBase<SucursalDto> Helper = new HelperSucursal(repo);

    /// <summary>   
    /// Obtiene todas las empresas.
    /// </summary>
    /// <returns></returns>
    [HttpGet("{idEmpresa:int}/sucursales")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GetAll(int idEmpresa)
    {
        try
        {
            var result = await Helper.GetAll(idEmpresa);
            if (result == null) return NotFound(new ApiResponse<string>("No se encontraron sucursales") { Estado = false, Errores = [] });
            return Ok(new ApiResponse<string>(JsonConvert.SerializeObject(result)) { Estado = true, Errores = [] });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al obtener todas las sucursales de la empresa") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }

    /// <summary>
    /// Obtiene una sucursal por su ID.
    /// </summary>
    /// <param name="idSucursal">Identificador de la sucursal a obtener</param>
    /// <returns></returns>
    [HttpGet("{idSucursal:int}")]
    public async Task<IActionResult> GetById(int idSucursal)
    {
        try
        {
            var result = await Helper.GetById(idSucursal);
            if (result == null) return NotFound(new ApiResponse<string>("Sucursal no encontrada") { Estado = false, Errores = new List<string>() });
            return Ok(new ApiResponse<string>(JsonConvert.SerializeObject(result)) { Estado = true, Errores = new List<string>() });

        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al obtener todas las sucursales") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }

    /// <summary>
    /// Crea una nueva sucursal.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SucursalDto dto)
    {
        try
        {
            var IdSucursal = await Helper.Create(dto);
            return CreatedAtAction(nameof(GetById), new { IdSucursal }, new { IdSucursal = IdSucursal });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al crear la sucursal") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }

    /// <summary>
    /// Actualiza una sucursal existente.
    /// </summary>
    /// <param name="idSucursal">Identificador de la sucursal a actualizar</param>
    /// <param name="sucursal">Objeto que contiene los datos actualizados de la sucursal</param>
    /// <returns></returns>
    [HttpPut("{idSucursal:int}")]
    public async Task<IActionResult> Update(int idSucursal, [FromBody] SucursalDto sucursal)
    {
        try
        {
            var updated = await Helper.Update(idSucursal, sucursal  );
            if (updated == null) return NotFound(new ApiResponse<string>("Sucursal no encontrada") { Estado = false, Errores = new List<string>() });
            return Ok(new ApiResponse<string>(JsonConvert.SerializeObject(updated)) { Estado = true, Errores = new List<string>() });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al actualizar la sucursal") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }

    /// <summary>
    /// Elimina una sucursal existente.
    /// </summary>
    /// <param name="idSucursal">Identificador de la sucursal a eliminar</param>
    /// <returns></returns>
    [HttpDelete("{idSucursal:int}")]
    public async Task<IActionResult> Delete(int idSucursal)
    {
        try
        {
            var deleted = await Helper.Delete(idSucursal);
            if (!deleted) return NotFound(new ApiResponse<string>("Sucursal no encontrada") { Estado = false, Errores = new List<string>() });
            return Ok(new ApiResponse<string>(JsonConvert.SerializeObject(deleted)) { Estado = true, Errores = new List<string>() });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al eliminar la sucursal") { Estado = false, Errores = new List<string>() { ex.Message } });
        }
    }
}

