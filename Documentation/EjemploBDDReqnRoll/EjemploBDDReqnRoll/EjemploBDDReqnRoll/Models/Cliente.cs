namespace EjemploBDDReqnRoll.Models
{
    public class Cliente
    {
        public short Id { get; set; }
        public string CiNit { get; set; }
        public string RazonSocial { get; set; }
        public sbyte Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime UltimaActualizacion { get; set; }
    }
}
