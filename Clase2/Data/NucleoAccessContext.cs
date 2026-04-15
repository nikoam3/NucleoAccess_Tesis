using NucleoAccess.Data.Models;
using System.Data.Entity;

namespace NucleoAccess.Data  // Ajustá "NucleoAccess" si el namespace de tu proyecto es diferente
{

    // DbContext (conexión a la base de datos)
    public class NucleoAccessContext : DbContext
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<CardRfids> CardRfids { get; set; }
        public DbSet<Zones> Zones { get; set; }
        public DbSet<ZoneSequences> ZoneSequences { get; set; }
        public DbSet<UsersZonesAccess> UsersZonesAccess { get; set; }
        public DbSet<AccessLogs> AccessLogs { get; set; }
        public DbSet<Tasks> Tasks { get; set; }
        public DbSet<Dosimeters> Dosimeters { get; set; }
        public DbSet<TasksLogs> TasksLogs { get; set; }
        public DbSet<UsersLogin> UsersLogin { get; set; }

        //El constructor del DbContext usa una cadena de conexión por nombre (name=NucleoAccess)
        //que se lee desde app.config (o appsettings.json con configuración adicional).
        public NucleoAccessContext() : base("name=NucleoAccess")
        {
            // Configurar para evitar problemas de inicialización
            Database.SetInitializer<NucleoAccessContext>(null); // Deshabilitar inicialización automática
            this.Configuration.LazyLoadingEnabled = false; // Deshabilitar carga perezosa
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>().ToTable("Users").HasKey(u => u.UserId);
            modelBuilder.Entity<CardRfids>().ToTable("CardRfid").HasKey(c => c.CardRfidId);
            modelBuilder.Entity<Zones>().ToTable("Zones").HasKey(z => z.ZoneId);
            modelBuilder.Entity<ZoneSequences>().ToTable("ZoneSequences").HasKey(z => z.SequenceId);
            modelBuilder.Entity<UsersZonesAccess>().ToTable("UserZoneAccess").HasKey(uza => new { uza.UserId, uza.ZoneId });
            modelBuilder.Entity<AccessLogs>().ToTable("AccessLogs").HasKey(l => l.LogId);
            modelBuilder.Entity<Tasks>().ToTable("Tasks").HasKey(t => t.TaskId);
            modelBuilder.Entity<Dosimeters>().ToTable("Dosimeters").HasKey(d => d.DosimeterId);
            modelBuilder.Entity<TasksLogs>().ToTable("TasksLogs").HasKey(c => c.TaskLogsId);
            modelBuilder.Entity<UsersLogin>().ToTable("UsersLogin").HasKey(ul => ul.UserLoginId);
        }
    }
}