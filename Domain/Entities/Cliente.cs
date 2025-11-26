namespace Lab2a.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nombres { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public bool Activo { get; set; } = true;

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}