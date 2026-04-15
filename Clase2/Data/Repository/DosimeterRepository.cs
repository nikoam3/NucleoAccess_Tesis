using NucleoAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Repository
{
    public class DosimeterRepository
    {
        private readonly NucleoAccessContext context;

        public DosimeterRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public List<Dosimeters> GetAll()
        {
            try
            {
                return context.Dosimeters.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener dosímetros: " + ex.Message);
            }
        }

        public Dosimeters GetById(int dosimeterId)
        {
            try
            {
                return context.Dosimeters.Find(dosimeterId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener dosímetro por ID: " + ex.Message);
            }
        }

        public List<Dosimeters> GetByInUse()
        {
            try
            {
                return context.Dosimeters
                    .Where(d => !d.InUse)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener dosímetros por usuario: " + ex.Message);
            }
        }

        public void Add(Dosimeters dosimeter)
        {
            try
            {
                context.Dosimeters.Add(dosimeter);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar dosímetro: " + ex.Message);
            }
        }

        public void Update(Dosimeters dosimeter)
        {
            try
            {
                var existingDosimeter = context.Dosimeters.Find(dosimeter.DosimeterId) ?? throw new Exception("Dosímetro no encontrado.");

                existingDosimeter.RadiationLevel += dosimeter.RadiationLevel;
                existingDosimeter.InUse = dosimeter.InUse;
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar dosímetro: " + ex.Message);
            }
        }

        public void Delete(int dosimeterId)
        {
            try
            {
                var dosimeter = context.Dosimeters.Find(dosimeterId) ?? throw new Exception("Dosímetro no encontrado.");

                context.Dosimeters.Remove(dosimeter);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar dosímetro: " + ex.Message);
            }
        }
    }
}