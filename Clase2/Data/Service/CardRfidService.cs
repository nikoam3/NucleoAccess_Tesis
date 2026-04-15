using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Service
{
    public class CardRfidService
    {
        private readonly CardRfidRepository CardRfidRepository;

        public CardRfidService(CardRfidRepository CardRfidsRepository)
        {
            CardRfidRepository = CardRfidsRepository;
        }

        public string GenerateUserId(string userType)
        {
            try
            {
                var prefix = "";
                switch (userType)
                {
                    case "Empleado":
                        prefix = "E";
                        break;
                    case "Visita":
                        prefix = "V";
                        break;
                    case "Contratista":
                        prefix = "C";
                        break;
                }

                var lastUser = CardRfidRepository.GetAll()
                    .Where(u => u.CardRfidId.StartsWith(prefix))
                    .OrderByDescending(u => u.CardRfidId)
                    .FirstOrDefault();

                int nextNumber = 1;
                if (lastUser != null)
                {
                    string numberPart = lastUser.CardRfidId.Substring(prefix.Length);
                    if (int.TryParse(numberPart, out int number))
                        nextNumber = number + 1;
                }

                return $"{prefix}{nextNumber:D3}"; // Ej: E001, V001, C001
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar UserId: " + ex.Message);
            }
        }

        public void UpdateCardRfid(CardRfids CardRfid)
        {
            try
            {
                // Validaciones
                if (CardRfid.CertificationExpiration.HasValue && CardRfid.CertificationExpiration.Value.Date < DateTime.Today)
                    throw new ArgumentException("La fecha de expiración no puede ser anterior a hoy.");
                CardRfidRepository.Update(CardRfid);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar dosímetro: " + ex.Message);
            }
        }

        public List<CardRfids> GetAllCardRfids()
        {
            try
            {
                return CardRfidRepository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarjeta RFID: " + ex.Message);
            }
        }

        public List<CardRfids> GetCardRfidsByUnused()
        {
            try
            {
                return CardRfidRepository.GetByUnused();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarjeta RFID por usuario: " + ex.Message);
            }
        }

        public List<CardRfids> GetCardRfidsByUse()
        {
            try
            {
                return CardRfidRepository.GetByUsed();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarjeta RFID por usuario: " + ex.Message);
            }
        }

        public CardRfids GetById(string CardRfidId)
        {
            try
            {
                return CardRfidRepository.GetById(CardRfidId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarjeta RFID por usuario: " + ex.Message);
            }
        }
    }
}
