using Microsoft.EntityFrameworkCore;
using XmlReader.Models;

namespace XmlReader.Data
{
    public class NfeContext(DbContextOptions<NfeContext> options) : DbContext(options)
    {
        public DbSet<NfeModel> NotasFiscais { get; set; }
    }
}
