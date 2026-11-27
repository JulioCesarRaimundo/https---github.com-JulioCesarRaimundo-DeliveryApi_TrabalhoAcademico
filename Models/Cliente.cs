using System.Text.Json.Serialization;

namespace DeliveryApi.Models;

public class Cliente
{

    private const int PedidosParaSerFrequente = 10;

    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    
    public List<Endereco> Enderecos { get; set; } = new();

    
    
    [JsonIgnore]
    public List<Pedido> Pedidos { get; set; } = new();

    // Regra de negócio: calculada na hora, nunca fica desatualizada
    public bool EhClienteFrequente()
    {
        return Pedidos.Count > PedidosParaSerFrequente;
    }

    // Garante que só exista UM endereço principal por vez
    public bool DefinirEnderecoPrincipal(int enderecoId)
    {
        var escolhido = Enderecos.FirstOrDefault(e => e.Id == enderecoId);

        if (escolhido is null)
        {
            return false;
        }

        foreach (var endereco in Enderecos)
        {
            endereco.EhPrincipal = false;
        }

        escolhido.MarcarPrimario();
        return true;
    }
}
