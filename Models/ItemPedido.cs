using System.Text.Json.Serialization;

namespace DeliveryApi.Models;


public class ItemPedido
{
    public int Id { get; set; }

    // Chaves estrangeiras
    public int PedidoId { get; set; }
    public int PratoId { get; set; }

    [JsonIgnore]
    public Prato? Prato { get; set; }

    public int Quantidade { get; set; }

    // Preço do prato NO MOMENTO do pedido (pode diferir do cardápio atual)
    public decimal PrecoUnitario { get; set; }

    // Ex.: 10 significa 10% de desconto
    public decimal PercentualDesconto { get; set; }

    public string Observacao { get; set; } = string.Empty;

    public decimal Subtotal => CalcularSubtotal();

    // Regra de negócio: usa apenas os dados do próprio item
    public decimal CalcularSubtotal()
    {
        decimal subtotal = Quantidade * PrecoUnitario;
        decimal desconto = subtotal * (PercentualDesconto / 100);
        return subtotal - desconto;
    }
}
