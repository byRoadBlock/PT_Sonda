
using Microsoft.AspNetCore.Mvc;
using application.interfaces.repositories;
using application.interfaces.helpers;
using domain.dto;
using domain.entities;
using webapi.response;
using infrastructure.helpers;
using Newtonsoft.Json;
using System;
using System.IO;

namespace webapi.controllers;

/// <summary>
/// Este controlador asumira la resp de generar el reporte
/// </summary>
/// <param name="empresarepo"></param>
/// <param name="sucurepo"></param>
//[Authorize]
[Produces("application/json")]
[ApiController]
[Route("api/[controller]")]
public class ReporteController(IEmpresaRepository empresarepo, ISucursalRepository sucurepo) : ControllerBase
{

    private readonly IHelperBase<EmpresaDto> HelperEmpresa = new HelperEmpresa(empresarepo);
    private readonly IHelperBase<SucursalDto> HelperSucursal = new HelperSucursal(sucurepo);

    /// <summary>   
    /// Obtiene todas las empresas.
    /// </summary>
    /// <returns></returns>
    [HttpGet("IdEmpresa")]
    public async Task<IActionResult> GetInformacionreporte(int IdEmpresa)
    {
        try
        {

            var resultEmpresa = await HelperEmpresa.GetById(IdEmpresa);
            if (resultEmpresa == null) return NotFound(new ApiResponse<string>("Empresa no encontrada") { Estado = false, Errores = [] });

            var result = await HelperSucursal.GetAll(resultEmpresa.IdEmpresa);
            if (result == null) return NotFound(new ApiResponse<string>("Sucursales no encontradas") { Estado = false, Errores = [] });

            var listValues = new List<InformacionAdicional>();
            result.ToList().ForEach(x =>
            {
                InformacionAdicional? infor = JsonConvert.DeserializeObject<InformacionAdicional>(x.InformacionAdicional);
                listValues.Add(infor);
            });

            var cantEmpleadosEmpresa = listValues.Sum(x => x.CantidadEmpleados);
            var metrosCuadradosEmpresa = listValues.Sum(x => x.MetrosCuadrados);
            var horarioAtencionEmpresa = listValues.Max(x => x.HorarioAtencion);


            var fila = "<tr><td>" + resultEmpresa.NombreEmpresa + "</td>";
            fila += "<td>" + cantEmpleadosEmpresa + "</td>";
            fila += "<td>" + metrosCuadradosEmpresa + "</td>";
            fila += "<td>" + horarioAtencionEmpresa + "</td></tr>";


            var reporteHtml = "templates/report.html";

            if (!System.IO.File.Exists(reporteHtml))
                throw new Exception($"No existe: {reporteHtml}");

            string html;
            using (var stream = new FileStream(reporteHtml, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var reader = new StreamReader(stream, System.Text.Encoding.UTF8))
            {
                html = await reader.ReadToEndAsync();
            }

            var reporteFinal = html.Replace("*Empresa*", resultEmpresa.NombreEmpresa).Replace("datos", fila);

            var bytes = System.Text.Encoding.UTF8.GetBytes(reporteFinal);
            var base64 = Convert.ToBase64String(bytes);

            return Ok(new { FileName = "report.html", ContentType = "text/html", Base64 = base64 });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>("Error al obtener todas las empresas") { Estado = false, Errores = [ex.Message] });
        }
    }

}

