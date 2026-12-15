using System.Data.Entity;

namespace TraSuaDamTra.Models
{
    public class TraSuaDbContext : DbContext
    {
        public TraSuaDbContext() : base("name=TraSuaDbConnection")
        {
        }

        public DbSet<UserDB> UserDBs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    }
}
