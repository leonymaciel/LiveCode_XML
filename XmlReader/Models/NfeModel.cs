using System.ComponentModel.DataAnnotations;

namespace XmlReader.Models
{
    public class NfeModel
    {
        [Key]
        public string Numero { get; set; } = "";
        public string CnpjPrestador { get; set; } = "";
        public string CnpjTomador { get; set; } = "";
        public DateTime DataEmissao { get; set; }
        public string Descricao { get; set; } = "";
        public decimal ValorTotal { get; set; }
    }
}
