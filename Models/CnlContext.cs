namespace CaoNgocLong_231220827_de01.Models
{
    public class CnlContext
    {
        public CnlContext(DbContextOptions<CnlContext> options): base(options)
        {
        }
        public DbSet<CnlComputer> CnlComputers { get; set; }
    }
}
