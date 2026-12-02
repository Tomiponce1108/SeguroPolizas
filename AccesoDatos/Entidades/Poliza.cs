namespace AccesoDatos.Entidades
{
    public class Poliza
    {
        public int Id { get; set; }
        public int NumeroPoliza { get; set; }
        public decimal MontoAsegurado { get; set; }

        // Cada póliza pertenece a un único cliente
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
    }
}
