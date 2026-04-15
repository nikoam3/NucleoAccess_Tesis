using NucleoAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Repository
{
    public class ZoneRepository
    {
        private readonly NucleoAccessContext context;

        public ZoneRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public List<Zones> GetAll()
        {
            try
            {
                return context.Zones
                    .OrderBy(z => z.ZoneId)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener zonas: " + ex.Message);
            }
        }

        public Zones GetById(int zoneId)
        {
            try
            {
                return context.Zones.Find(zoneId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener zona por ID: " + ex.Message);
            }
        }

        public void Add(Zones zone)
        {
            try
            {
                context.Zones.Add(zone);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar zona: " + ex.Message);
            }
        }

        public void Update(Zones zone)
        {
            try
            {
                var existingZone = context.Zones.Find(zone.ZoneId) ?? throw new Exception("Zona no encontrada.");

                existingZone.ZoneName = zone.ZoneName;
                existingZone.Description = zone.Description;
                existingZone.IsControlled = zone.IsControlled;

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar zona: " + ex.Message);
            }
        }

        public void Delete(int zoneId)
        {
            try
            {
                var zone = context.Zones.Find(zoneId) ?? throw new Exception("Zona no encontrada.");

                context.Zones.Remove(zone);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar zona: " + ex.Message);
            }
        }
    }
}