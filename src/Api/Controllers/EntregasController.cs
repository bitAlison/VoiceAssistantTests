using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("entregas")]
public sealed class EntregasController : ControllerBase
{
    [HttpGet("{pedido}")]
    public IActionResult Consultar(string pedido) => Ok(new { pedido, situacao = "em rota" });
}
