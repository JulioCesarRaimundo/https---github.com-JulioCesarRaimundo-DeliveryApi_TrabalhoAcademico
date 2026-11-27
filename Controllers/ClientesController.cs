using DeliveryApi.Data;
using DeliveryApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly BancoEmMemoria _banco;

    public ClientesController(BancoEmMemoria banco)
    {
        _banco = banco;
    }

    // GET api/clientes
    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(_banco.Clientes);
    }

    // GET api/clientes/1
    [HttpGet("{id}")]
    public IActionResult Obter(int id)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound(new { erro = "Cliente não encontrado." });
        }

        return Ok(cliente);
    }

    // POST api/clientes  (pode já enviar a lista de endereços)
    [HttpPost]
    public IActionResult Criar(Cliente novo)
    {
        novo.Id = _banco.NovoIdCliente();
        novo.Pedidos = new List<Pedido>();

        foreach (var endereco in novo.Enderecos)
        {
            endereco.Id = _banco.NovoIdEndereco();
        }

        GarantirUmEnderecoPrincipal(novo);
        _banco.Clientes.Add(novo);

        return CreatedAtAction(nameof(Obter), new { id = novo.Id }, novo);
    }

    // PUT api/clientes/1  (atualiza nome e telefone; endereços têm rotas próprias)
    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Cliente dados)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound(new { erro = "Cliente não encontrado." });
        }

        cliente.Nome = dados.Nome;
        cliente.Telefone = dados.Telefone;

        return Ok(cliente);
    }

    // DELETE api/clientes/1
    [HttpDelete("{id}")]
    public IActionResult Remover(int id)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound(new { erro = "Cliente não encontrado." });
        }

        if (cliente.Pedidos.Count > 0)
        {
            return Conflict(new { erro = "Este cliente possui pedidos e não pode ser removido." });
        }

        _banco.Clientes.Remove(cliente);
        return NoContent();
    }

    // GET api/clientes/1/pedidos  (histórico de pedidos)
    [HttpGet("{id}/pedidos")]
    public IActionResult Historico(int id)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound(new { erro = "Cliente não encontrado." });
        }

        return Ok(cliente.Pedidos);
    }

    // GET api/clientes/1/frequente  (regra de negócio)
    [HttpGet("{id}/frequente")]
    public IActionResult Frequente(int id)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound(new { erro = "Cliente não encontrado." });
        }

        return Ok(new
        {
            clienteId = cliente.Id,
            totalPedidos = cliente.Pedidos.Count,
            frequente = cliente.EhClienteFrequente()
        });
    }

    // ---------- Endereços (composição: só existem dentro de um cliente) ----------

    // POST api/clientes/1/enderecos
    [HttpPost("{id}/enderecos")]
    public IActionResult AdicionarEndereco(int id, Endereco novo)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound(new { erro = "Cliente não encontrado." });
        }

        novo.Id = _banco.NovoIdEndereco();
        cliente.Enderecos.Add(novo);
        GarantirUmEnderecoPrincipal(cliente);

        return Ok(cliente);
    }

    // PUT api/clientes/1/enderecos/3
    [HttpPut("{id}/enderecos/{enderecoId}")]
    public IActionResult AtualizarEndereco(int id, int enderecoId, Endereco dados)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound(new { erro = "Cliente não encontrado." });
        }

        var endereco = cliente.Enderecos.FirstOrDefault(e => e.Id == enderecoId);

        if (endereco is null)
        {
            return NotFound(new { erro = "Endereço não encontrado." });
        }

        endereco.Logradouro = dados.Logradouro;
        endereco.Numero = dados.Numero;
        endereco.Cidade = dados.Cidade;
        endereco.CEP = dados.CEP;

        if (dados.EhPrincipal)
        {
            cliente.DefinirEnderecoPrincipal(enderecoId);
        }

        return Ok(cliente);
    }

    // DELETE api/clientes/1/enderecos/3
    [HttpDelete("{id}/enderecos/{enderecoId}")]
    public IActionResult RemoverEndereco(int id, int enderecoId)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound(new { erro = "Cliente não encontrado." });
        }

        var endereco = cliente.Enderecos.FirstOrDefault(e => e.Id == enderecoId);

        if (endereco is null)
        {
            return NotFound(new { erro = "Endereço não encontrado." });
        }

        cliente.Enderecos.Remove(endereco);
        GarantirUmEnderecoPrincipal(cliente);

        return Ok(cliente);
    }

    // PATCH api/clientes/1/enderecos/3/principal  (regra de negócio)
    [HttpPatch("{id}/enderecos/{enderecoId}/principal")]
    public IActionResult MarcarEnderecoPrincipal(int id, int enderecoId)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound(new { erro = "Cliente não encontrado." });
        }

        if (!cliente.DefinirEnderecoPrincipal(enderecoId))
        {
            return NotFound(new { erro = "Endereço não encontrado." });
        }

        return Ok(cliente);
    }

    // Se houver endereços, garante exatamente um principal:
    // fica o último marcado como principal; se nenhum estiver, o primeiro da lista.
    private static void GarantirUmEnderecoPrincipal(Cliente cliente)
    {
        if (cliente.Enderecos.Count == 0)
        {
            return;
        }

        var principal = cliente.Enderecos.LastOrDefault(e => e.EhPrincipal) ?? cliente.Enderecos[0];
        cliente.DefinirEnderecoPrincipal(principal.Id);
    }
}
