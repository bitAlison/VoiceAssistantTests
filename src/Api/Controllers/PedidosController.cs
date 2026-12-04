using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("pedidos")]
public sealed class PedidosController : ControllerBase
{
    [HttpGet]
    public IActionResult Listar() => Ok(Array.Empty<string>());
}
