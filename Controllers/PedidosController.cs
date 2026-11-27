using DeliveryApi.Data;
using DeliveryApi.Dtos;
using DeliveryApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly BancoEmMemoria _banco;

    public PedidosController(BancoEmMemoria banco)
    {
        _banco = banco;
    }

    // GET api/pedidos
    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(_banco.Pedidos);
    }

    // GET api/pedidos/1
    [HttpGet("{id}")]
    public IActionResult Obter(int id)
    {
        var pedido = _banco.Pedidos.FirstOrDefault(p => p.Id == id);

        if (pedido is null)
        {
            return NotFound(new { erro = "Pedido não encontrado." });
        }

        return Ok(pedido);
    }

    // POST api/pedidos
    [HttpPost]
    public IActionResult Criar(CriarPedidoRequest pedidoRequest)
    {
        var cliente = _banco.Clientes.FirstOrDefault(c => c.Id == pedidoRequest.ClienteId);

        if (cliente is null)
        {
            return BadRequest(new { erro = "Cliente não encontrado." });
        }

        if (pedidoRequest.Itens.Count == 0)
        {
            return BadRequest(new { erro = "O pedido precisa ter pelo menos um item." });
        }

        // Entregador (opcional): só aceita se ele ainda tem espaço na bolsa
        Entregador? entregador = null;

        if (pedidoRequest.EntregadorId is not null)
        {
            entregador = _banco.Entregadores.FirstOrDefault(e => e.Id == pedidoRequest.EntregadorId);

            if (entregador is null)
            {
                return BadRequest(new { erro = "Entregador não encontrado." });
            }

            if (!entregador.PodeReceberPedido())
            {
                return BadRequest(new { erro = "Este entregador já está no limite de pedidos em andamento." });
            }
        }

        // Endereço de entrega: o informado ou, se vazio, o principal do cliente
        var enderecoEntrega = pedidoRequest.EnderecoEntrega;

        if (string.IsNullOrWhiteSpace(enderecoEntrega))
        {
            var principal = cliente.Enderecos.FirstOrDefault(e => e.EhPrincipal);

            if (principal is null)
            {
                return BadRequest(new { erro = "Informe o endereço de entrega ou cadastre um endereço principal." });
            }

            enderecoEntrega = $"{principal.Logradouro}, {principal.Numero} - {principal.Cidade} ({principal.CEP})";
        }

        // Valida cada item e monta os ItemPedido
        var itens = new List<ItemPedido>();

        foreach (var itemRequest in pedidoRequest.Itens)
        {
            var prato = _banco.Pratos.FirstOrDefault(p => p.Id == itemRequest.PratoId);

            if (prato is null)
            {
                return BadRequest(new { erro = $"Prato {itemRequest.PratoId} não encontrado." });
            }

            if (!prato.Disponivel)
            {
                return BadRequest(new { erro = $"O prato '{prato.Nome}' está indisponível." });
            }

            if (itemRequest.Quantidade <= 0)
            {
                return BadRequest(new { erro = "A quantidade de cada item deve ser maior que zero." });
            }

            if (itemRequest.PercentualDesconto < 0 || itemRequest.PercentualDesconto > 100)
            {
                return BadRequest(new { erro = "O desconto deve estar entre 0 e 100." });
            }

            itens.Add(new ItemPedido
            {
                Id = _banco.NovoIdItem(),
                PratoId = prato.Id,
                Prato = prato,
                Quantidade = itemRequest.Quantidade,
                PrecoUnitario = prato.Preco, // preço do cardápio NESTE momento
                PercentualDesconto = itemRequest.PercentualDesconto,
                Observacao = itemRequest.Observacao ?? string.Empty
            });
        }

        var agora = DateTime.Now;

        var pedido = new Pedido
        {
            Id = _banco.NovoIdPedido(),
            NumeroPedido = _banco.NovoNumeroPedido(),
            HoraPedido = agora,
            EstimativaEntrega = agora.AddMinutes(45),
            EnderecoEntrega = enderecoEntrega,
            FormaPagamento = pedidoRequest.FormaPagamento ?? string.Empty,
            Status = StatusPedido.Recebido,
            ClienteId = cliente.Id,
            Cliente = cliente,
            EntregadorId = entregador?.Id,
            Entregador = entregador
        };

        foreach (var item in itens)
        {
            item.PedidoId = pedido.Id;
            pedido.Itens.Add(item);
        }

        _banco.Pedidos.Add(pedido);
        cliente.Pedidos.Add(pedido);
        entregador?.Pedidos.Add(pedido);

        return CreatedAtAction(nameof(Obter), new { id = pedido.Id }, pedido);
    }

    // PUT api/pedidos/1  (só endereço de entrega e forma de pagamento)
    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, AtualizarPedidoRequest dados)
    {
        var pedido = _banco.Pedidos.FirstOrDefault(p => p.Id == id);

        if (pedido is null)
        {
            return NotFound(new { erro = "Pedido não encontrado." });
        }

        if (pedido.Status == StatusPedido.Entregue)
        {
            return BadRequest(new { erro = "Pedido já entregue não pode ser alterado." });
        }

        if (!string.IsNullOrWhiteSpace(dados.EnderecoEntrega))
        {
            pedido.EnderecoEntrega = dados.EnderecoEntrega;
        }

        if (!string.IsNullOrWhiteSpace(dados.FormaPagamento))
        {
            pedido.FormaPagamento = dados.FormaPagamento;
        }

        return Ok(pedido);
    }

    // DELETE api/pedidos/1
    [HttpDelete("{id}")]
    public IActionResult Remover(int id)
    {
        var pedido = _banco.Pedidos.FirstOrDefault(p => p.Id == id);

        if (pedido is null)
        {
            return NotFound(new { erro = "Pedido não encontrado." });
        }

        _banco.Pedidos.Remove(pedido);
        pedido.Cliente?.Pedidos.Remove(pedido);
        pedido.Entregador?.Pedidos.Remove(pedido);

        return NoContent();
    }

    // GET api/pedidos/1/total  (regra de negócio)
    [HttpGet("{id}/total")]
    public IActionResult Total(int id)
    {
        var pedido = _banco.Pedidos.FirstOrDefault(p => p.Id == id);

        if (pedido is null)
        {
            return NotFound(new { erro = "Pedido não encontrado." });
        }

        return Ok(new { pedidoId = pedido.Id, total = pedido.CalcularTotal() });
    }

    // PATCH api/pedidos/1/avancar-status  (regra de negócio)
    [HttpPatch("{id}/avancar-status")]
    public IActionResult AvancarStatus(int id)
    {
        var pedido = _banco.Pedidos.FirstOrDefault(p => p.Id == id);

        if (pedido is null)
        {
            return NotFound(new { erro = "Pedido não encontrado." });
        }

        try
        {
            pedido.AvancarStatus();
        }
        catch (InvalidOperationException ex)
        {
            // Ex.: "Pedido já entregue"
            return BadRequest(new { erro = ex.Message });
        }

        return Ok(pedido);
    }

    // PATCH api/pedidos/1/entregador/2  (regra de negócio)
    [HttpPatch("{id}/entregador/{entregadorId}")]
    public IActionResult AtribuirEntregador(int id, int entregadorId)
    {
        var pedido = _banco.Pedidos.FirstOrDefault(p => p.Id == id);

        if (pedido is null)
        {
            return NotFound(new { erro = "Pedido não encontrado." });
        }

        var entregador = _banco.Entregadores.FirstOrDefault(e => e.Id == entregadorId);

        if (entregador is null)
        {
            return NotFound(new { erro = "Entregador não encontrado." });
        }

        if (pedido.EntregadorId == entregador.Id)
        {
            return Ok(pedido);
        }

        if (!entregador.PodeReceberPedido())
        {
            return BadRequest(new { erro = "Este entregador já está no limite de pedidos em andamento." });
        }

        pedido.Entregador?.Pedidos.Remove(pedido);
        pedido.Entregador = entregador;
        pedido.EntregadorId = entregador.Id;
        entregador.Pedidos.Add(pedido);

        return Ok(pedido);
    }
}
