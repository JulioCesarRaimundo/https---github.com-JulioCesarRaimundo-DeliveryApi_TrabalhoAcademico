namespace DeliveryApi.Dtos;

//criando pedido
public class CriarPedidoRequest
{
    public int ClienteId { get; set; }

    public int? EntregadorId { get; set; }

    public string? EnderecoEntrega { get; set; }

    public string? FormaPagamento { get; set; }

    public List<ItemPedidoRequest> Itens { get; set; } = new();
}

public class ItemPedidoRequest
{
    public int PratoId { get; set; }
    public int Quantidade { get; set; }

    // Ex.: 10 = 10% de desconto. O preço vem do cardápio, não do cliente.
    public decimal PercentualDesconto { get; set; }

    public string? Observacao { get; set; }
}

// atualizando pedido.
public class AtualizarPedidoRequest
{
    public string? EnderecoEntrega { get; set; }
    public string? FormaPagamento { get; set; }
}
