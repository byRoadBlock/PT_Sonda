
using System.Collections.Generic;

namespace webapi.response;

public class ApiResponse<T>(T data)
{
    public T Data { get; set; } = data;
    public IEnumerable<string> Errores { get; set; } = [];
    public bool Estado { get; set; }
}