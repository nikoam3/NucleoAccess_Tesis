using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Service
{
    public class ZoneService
    {
        private readonly ZoneRepository zoneRepository;

        public ZoneService(ZoneRepository zonesRepository)
        {
            zoneRepository = zonesRepository;
        }

        public void CreateZone(Zones zone)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(zone.ZoneName))
                    throw new Exception("El nombre de la zona es obligatorio.");
                if (zoneRepository.GetAll().Any(z => z.ZoneName == zone.ZoneName))
                    throw new Exception("El nombre de la zona ya está en uso.");
                if (zone.ZoneName.Length > 100)
                    throw new Exception("El nombre de la zona no puede exceder los 100 caracteres.");
                if (string.IsNullOrWhiteSpace(zone.Description))
                    throw new ArgumentException("El nombre de la zona es obligatorio.");
                if (zone.Description.Length > 250)
                    throw new Exception("La descripción no puede exceder los 250 caracteres.");
                if (zone.IsControlled != true && zone.IsControlled != false)
                    throw new Exception("El campo 'IsControlled' debe ser verdadero o falso.");

                zoneRepository.Add(zone);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear zona: " + ex.Message);
            }
        }

        public void UpdateZone(Zones zone)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(zone.ZoneName))
                    throw new Exception("El nombre de la zona es obligatorio.");
                var existingZone = zoneRepository.GetAll().FirstOrDefault(z => z.ZoneName == zone.ZoneName);
                if (existingZone != null && existingZone.ZoneId != zone.ZoneId)
                    throw new Exception("El nombre de la zona ya está en uso.");

                zoneRepository.Update(zone);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar zona: " + ex.Message);
            }
        }

        public void DeleteZone(int zoneId)
        {
            try
            {
                if (zoneRepository.GetById(zoneId) == null)
                    throw new Exception("Zona no encontrada.");

                zoneRepository.Delete(zoneId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar zona: " + ex.Message);
            }
        }

        public List<Zones> GetAllZones()
        {
            try
            {
                return zoneRepository.GetAll();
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
                return zoneRepository.GetById(zoneId) ?? throw new Exception("Zona no encontrada."); ;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener zonas por ID: " + ex.Message);
            }
        }
        public List<KeyValuePair<int, string>> GetAllZonesForComboBox()
        {
            try
            {
                // Materializar los datos primero
                var zones = zoneRepository.GetAll()
                    .Select(z => new { z.ZoneId, z.ZoneName })
                    .OrderBy(z => z.ZoneId)
                    .ToList();

                // Convertir a KeyValuePair en memoria
                return zones.Select(z => new KeyValuePair<int, string>(
                    z.ZoneId, $"{z.ZoneId} - {z.ZoneName}"))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener zonas para ComboBox: " + ex.Message);
            }
        }

        public List<KeyValuePair<int, string>> GetZonesControlForComboBox()
        {
            try
            {
                // Materializar los datos primero
                var zones = zoneRepository.GetAll()
                    .Where(z => z.IsControlled)
                    .Select(z => new { z.ZoneId, z.ZoneName })
                    .OrderBy(z => z.ZoneName)
                    .ToList();

                // Convertir a KeyValuePair en memoria
                return zones.Select(z => new KeyValuePair<int, string>(
                    z.ZoneId, $"{z.ZoneId} - {z.ZoneName}"))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener zonas para ComboBox: " + ex.Message);
            }
        }
    }
}