namespace DeliveryApi.Models;

public class Prato
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public bool Disponivel { get; set; } = true;

    //regra de negocio liga e desliga, que torna indisponivel quando o gestor quiser.
    public void AlternarDisponibilidade()
    {
        Disponivel = !Disponivel;
    }
}
