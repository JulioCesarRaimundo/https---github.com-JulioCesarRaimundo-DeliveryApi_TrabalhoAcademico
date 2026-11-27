using System.Text.Json.Serialization;

namespace DeliveryApi.Models;

// status do pedido
public static class StatusPedido
{
    public const string Recebido = "Recebido";
    public const string EmPreparo = "Em preparo";
    public const string ACaminho = "A caminho";
    public const string Entregue = "Entregue";

    public static readonly string[] Fluxo = { Recebido, EmPreparo, ACaminho, Entregue };
}

public class Pedido
{
    public int Id { get; set; }
    public int NumeroPedido { get; set; }
    public DateTime HoraPedido { get; set; }
    public DateTime EstimativaEntrega { get; set; }
    public string EnderecoEntrega { get; set; } = string.Empty;
    public string FormaPagamento { get; set; } = string.Empty;
    public string Status { get; set; } = StatusPedido.Recebido;

   
    public int ClienteId { get; set; }

    [JsonIgnore]
    public Cliente? Cliente { get; set; }

   
    public int? EntregadorId { get; set; }

    [JsonIgnore]
    public Entregador? Entregador { get; set; }

    
    public List<ItemPedido> Itens { get; set; } = new();

    
    public decimal Total => CalcularTotal();

    // Regra de negócio: soma o subtotal de cada item, sempre atualizado
    public decimal CalcularTotal()
    {
        return Itens.Sum(item => item.CalcularSubtotal());
    }

    // Regra de negócio: avança para a próxima etapa do fluxo
    public void AvancarStatus()
    {
        var posicao = Array.IndexOf(StatusPedido.Fluxo, Status);

        if (posicao < 0)
        {
            throw new InvalidOperationException($"Status inválido: {Status}");
        }

        if (posicao == StatusPedido.Fluxo.Length - 1)
        {
            throw new InvalidOperationException("Pedido já entregue");
        }

        Status = StatusPedido.Fluxo[posicao + 1];
    }
}
