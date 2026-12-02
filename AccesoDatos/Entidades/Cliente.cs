namespace AccesoDatos.Entidades
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;

        // Un cliente puede tener varias pólizas
        public List<Poliza> Polizas { get; set; } = new();
    }
}
