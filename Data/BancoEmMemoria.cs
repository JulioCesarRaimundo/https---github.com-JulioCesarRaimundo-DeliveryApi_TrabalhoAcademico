using DeliveryApi.Models;

namespace DeliveryApi.Data;

public class BancoEmMemoria
{
    private int _idPrato = 1;
    private int _idCliente = 1;
    private int _idEndereco = 1;
    private int _idEntregador = 1;
    private int _idPedido = 1;
    private int _idItem = 1;
    private int _numeroPedido = 1001;

    public List<Prato> Pratos { get; } = new();
    public List<Cliente> Clientes { get; } = new();
    public List<Entregador> Entregadores { get; } = new();
    public List<Pedido> Pedidos { get; } = new();

    public int NovoIdPrato() => _idPrato++;
    public int NovoIdCliente() => _idCliente++;
    public int NovoIdEndereco() => _idEndereco++;
    public int NovoIdEntregador() => _idEntregador++;
    public int NovoIdPedido() => _idPedido++;
    public int NovoIdItem() => _idItem++;
    public int NovoNumeroPedido() => _numeroPedido++;
}
