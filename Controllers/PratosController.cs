using DeliveryApi.Data;
using DeliveryApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PratosController : ControllerBase
{
    private readonly BancoEmMemoria _banco;

    public PratosController(BancoEmMemoria banco)
    {
        _banco = banco;
    }

    // GET api/pratos
    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(_banco.Pratos);
    }

    // GET api/pratos/1
    [HttpGet("{id}")]
    public IActionResult Obter(int id)
    {
        var prato = _banco.Pratos.FirstOrDefault(p => p.Id == id);

        if (prato is null)
        {
            return NotFound(new { erro = "Prato não encontrado." });
        }

        return Ok(prato);
    }

    // POST api/pratos
    [HttpPost]
    public IActionResult Criar(Prato novo)
    {
        novo.Id = _banco.NovoIdPrato();
        _banco.Pratos.Add(novo);

        return CreatedAtAction(nameof(Obter), new { id = novo.Id }, novo);
    }

    // PUT api/pratos/1
    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Prato dados)
    {
        var prato = _banco.Pratos.FirstOrDefault(p => p.Id == id);

        if (prato is null)
        {
            return NotFound(new { erro = "Prato não encontrado." });
        }

        prato.Nome = dados.Nome;
        prato.Preco = dados.Preco;
        prato.Categoria = dados.Categoria;
        prato.Disponivel = dados.Disponivel;

        return Ok(prato);
    }

    // DELETE api/pratos/1
    [HttpDelete("{id}")]
    public IActionResult Remover(int id)
    {
        var prato = _banco.Pratos.FirstOrDefault(p => p.Id == id);

        if (prato is null)
        {
            return NotFound(new { erro = "Prato não encontrado." });
        }

        // Não apaga um prato que já foi usado em algum pedido
        var jaFoiPedido = _banco.Pedidos.Any(p => p.Itens.Any(i => i.PratoId == id));

        if (jaFoiPedido)
        {
            return Conflict(new { erro = "Este prato já foi pedido. Deixe-o indisponível em vez de apagar." });
        }

        _banco.Pratos.Remove(prato);
        return NoContent();
    }

    // PATCH api/pratos/1/alternar-disponibilidade  (regra de negócio)
    [HttpPatch("{id}/alternar-disponibilidade")]
    public IActionResult AlternarDisponibilidade(int id)
    {
        var prato = _banco.Pratos.FirstOrDefault(p => p.Id == id);

        if (prato is null)
        {
            return NotFound(new { erro = "Prato não encontrado." });
        }

        prato.AlternarDisponibilidade();
        return Ok(prato);
    }
}
