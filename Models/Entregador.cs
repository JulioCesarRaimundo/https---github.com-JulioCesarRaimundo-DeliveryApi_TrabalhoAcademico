using System.Text.Json.Serialization;

namespace DeliveryApi.Models;

public class Entregador
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Contato { get; set; } = string.Empty;
    public int CapacidadeMaxima { get; set; }

    [JsonIgnore]
    public List<Pedido> Pedidos { get; set; } = new();

    // Pedidos que ele ainda está carregando (não entregues)
    public int PedidosEmAndamento()
    {
        return Pedidos.Count(p => p.Status != StatusPedido.Entregue);
    }

    // Regra de negócio: compara a capacidade com o que ele já carrega agora
    public bool PodeReceberPedido()
    {
        return PedidosEmAndamento() < CapacidadeMaxima;
    }
}
