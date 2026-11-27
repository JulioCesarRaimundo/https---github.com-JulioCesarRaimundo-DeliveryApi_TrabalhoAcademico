namespace DeliveryApi.Models;

public class Endereco
{
    public int Id { get; set; }
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string CEP { get; set; } = string.Empty;
    public bool EhPrincipal { get; set; }

    // Regra de negócio: este endereço passa a ser o principal.
    // Desmarcar os outros endereços é responsabilidade do Cliente
    
    public void MarcarPrimario()
    {
        EhPrincipal = true;
    }
}
