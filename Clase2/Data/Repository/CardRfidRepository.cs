using NucleoAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Repository
{
    public class CardRfidRepository
    {
        private readonly NucleoAccessContext context;

        public CardRfidRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public List<CardRfids> GetAll()
        {
            try
            {
                return context.CardRfids.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarjeta RFID: " + ex.Message);
            }
        }

        public CardRfids GetById(string CardRfidId)
        {
            try
            {
                return context.CardRfids.Find(CardRfidId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarjeta RFID por ID: " + ex.Message);
            }
        }

        public List<CardRfids> GetByUnused()
        {
            try
            {
                return context.CardRfids
                    .Where(c => !c.InUse)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarjeta RFID en uso: " + ex.Message);
            }
        }

        public List<CardRfids> GetByUsed()
        {
            try
            {
                return context.CardRfids
                    .Where(c => c.InUse)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarjeta RFID en uso: " + ex.Message);
            }
        }

        public void Update(CardRfids CardRfid)
        {
            try
            {
                var existingCardRfid = context.CardRfids.Find(CardRfid.CardRfidId) ?? throw new Exception("Tarjeta RFID no encontrada.");

                existingCardRfid.CertificationExpiration = CardRfid.CertificationExpiration;
                existingCardRfid.InUse = CardRfid.InUse;
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar tarjeta RFID: " + ex.Message);
            }
        }
    }
}
