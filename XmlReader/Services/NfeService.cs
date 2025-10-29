using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.Xml.Linq;
using XmlReader.Data;
using XmlReader.Models;

namespace XmlReader.Services
{
    public class NfeService
    {
        private readonly NfeContext _context;

        public NfeService(NfeContext context)
        {
            _context = context;
        }

        public async Task<List<NfeModel>> ProcessarArquivos(string pasta)
        {
            var arquivos = Directory.GetFiles(pasta);
            var notas = new List<NfeModel>();

            foreach (var arquivo in arquivos)
            {
                try
                {
                    var xml = XDocument.Load(arquivo);

                    var dadosNota = xml.Descendants().FirstOrDefault(x => x.Name.LocalName == "NotaFiscal");

                    foreach (var e in xml.Descendants("NotaFiscal"))
                    {
                        var nota = new NfeModel
                        {
                            Numero = e.Element("Numero")?.Value?.Trim() ?? string.Empty,
                            CnpjPrestador = e.Element("Prestador")?.Element("CNPJ")?.Value.Trim() ?? string.Empty,
                            CnpjTomador = e.Element("Tomador")?.Element("CNPJ")?.Value.Trim() ?? string.Empty,
                            DataEmissao = DateTime.TryParse(e.Element("DataEmissao")?.Value, out var data) ? data : DateTime.Now,
                            Descricao = e.Element("Servico")?.Element("Descricao")?.Value.Trim() ?? string.Empty,
                            ValorTotal = decimal.TryParse(e.Element("Servico")?.Element("Valor")?.Value, new CultureInfo("en-US"), out decimal valor) ? valor : 0
                        };

                        var notaExistente = _context.NotasFiscais.Where(n => n.Numero == nota.Numero).FirstOrDefault();

                        if (notaExistente != null)
                            continue;

                        if (nota.Numero.IsNullOrEmpty())
                            throw new Exception("Número inválido");
                        if (nota.ValorTotal < 1)
                            throw new Exception("Valor não pode ser zero");
                        if (nota.CnpjPrestador.Length != 14)
                            throw new Exception("CNPJ Prestador inválido");
                        if (nota.CnpjTomador.Length != 14)
                            throw new Exception("CNPJ Prestador inválido");

                        notas.Add(nota);
                        _context.NotasFiscais.Add(nota);
                    }

                }
                catch (Exception)
                {

                    throw;
                }
            }
            await _context.SaveChangesAsync();
            return notas;
        }
    }
}
 