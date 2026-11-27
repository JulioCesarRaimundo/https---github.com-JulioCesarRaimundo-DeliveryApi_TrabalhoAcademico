using DeliveryApi.Data;
using DeliveryApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EntregadoresController : ControllerBase
{
    private readonly BancoEmMemoria _banco;

    public EntregadoresController(BancoEmMemoria banco)
    {
        _banco = banco;
    }

    // GET api/entregadores
    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(_banco.Entregadores);
    }

    // GET api/entregadores/1
    [HttpGet("{id}")]
    public IActionResult Obter(int id)
    {
        var entregador = _banco.Entregadores.FirstOrDefault(e => e.Id == id);

        if (entregador is null)
        {
            return NotFound(new { erro = "Entregador não encontrado." });
        }

        return Ok(entregador);
    }

    // POST api/entregadores
    [HttpPost]
    public IActionResult Criar(Entregador novo)
    {
        novo.Id = _banco.NovoIdEntregador();
        novo.Pedidos = new List<Pedido>();
        _banco.Entregadores.Add(novo);

        return CreatedAtAction(nameof(Obter), new { id = novo.Id }, novo);
    }

    // PUT api/entregadores/1
    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Entregador dados)
    {
        var entregador = _banco.Entregadores.FirstOrDefault(e => e.Id == id);

        if (entregador is null)
        {
            return NotFound(new { erro = "Entregador não encontrado." });
        }

        entregador.Nome = dados.Nome;
        entregador.Contato = dados.Contato;
        entregador.CapacidadeMaxima = dados.CapacidadeMaxima;

        return Ok(entregador);
    }

    // DELETE api/entregadores/1
    [HttpDelete("{id}")]
    public IActionResult Remover(int id)
    {
        var entregador = _banco.Entregadores.FirstOrDefault(e => e.Id == id);

        if (entregador is null)
        {
            return NotFound(new { erro = "Entregador não encontrado." });
        }

        if (entregador.Pedidos.Count > 0)
        {
            return Conflict(new { erro = "Este entregador possui pedidos e não pode ser removido." });
        }

        _banco.Entregadores.Remove(entregador);
        return NoContent();
    }

    // GET api/entregadores/1/pode-receber  (regra de negócio)
    [HttpGet("{id}/pode-receber")]
    public IActionResult PodeReceber(int id)
    {
        var entregador = _banco.Entregadores.FirstOrDefault(e => e.Id == id);

        if (entregador is null)
        {
            return NotFound(new { erro = "Entregador não encontrado." });
        }

        return Ok(new
        {
            entregadorId = entregador.Id,
            capacidadeMaxima = entregador.CapacidadeMaxima,
            pedidosEmAndamento = entregador.PedidosEmAndamento(),
            podeReceberPedido = entregador.PodeReceberPedido()
        });
    }
}
