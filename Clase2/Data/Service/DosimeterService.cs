using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Service
{
    public class DosimeterService
    {
        private readonly DosimeterRepository dosimeterRepository;

        public DosimeterService(DosimeterRepository dosimetersRepository)
        {
            dosimeterRepository = dosimetersRepository;
        }

        public void CreateDosimeter(Dosimeters dosimeter)
        {
            try
            {
                // Validaciones
                if (dosimeter.RadiationLevel < 0)
                    throw new Exception("El nivel de radiación no puede ser negativo.");
                if (dosimeter.InUse == true)
                    throw new Exception("El dosímetro ya está en uso.");
                dosimeterRepository.Add(dosimeter);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear dosímetro: " + ex.Message);
            }
        }

        public void UpdateDosimeter(Dosimeters dosimeter)
        {
            try
            {
                // Validaciones
                if (dosimeterRepository.GetById(dosimeter.DosimeterId) == null)
                    throw new Exception("Dosímetro no encontrado.");
                if (dosimeter.RadiationLevel < 0)
                    throw new Exception("El nivel de radiación no puede ser negativo.");
                dosimeterRepository.Update(dosimeter);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar dosímetro: " + ex.Message);
            }
        }

        public void DeleteDosimeter(int dosimeterId)
        {
            try
            {
                if (dosimeterRepository.GetById(dosimeterId) == null)
                    throw new Exception("Dosímetro no encontrado.");

                dosimeterRepository.Delete(dosimeterId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar dosímetro: " + ex.Message);
            }
        }

        public List<Dosimeters> GetAllDosimeters()
        {
            try
            {
                return dosimeterRepository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener dosímetros: " + ex.Message);
            }
        }

        public List<Dosimeters> GetDosimetersByUse()
        {
            try
            {
                return dosimeterRepository.GetByInUse();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener dosímetros por usuario: " + ex.Message);
            }
        }

        public Dosimeters GetById(int dosimeterId)
        {
            try
            {
                return dosimeterRepository.GetById(dosimeterId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener dosímetros por usuario: " + ex.Message);
            }
        }

        public List<KeyValuePair<int, string>> GetAllDosimetersForComboBox()
        {
            try
            {
                // Materializar los datos primero
                var dosimeters = GetAllDosimeters().ToList();

                // Convertir a KeyValuePair en memoria
                return dosimeters.Select(d => new KeyValuePair<int, string>(
                   d.DosimeterId, $"{d.DosimeterId}"))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tareas para ComboBox: " + ex.Message);
            }
        }

        public List<KeyValuePair<int, string>> GetAllDosimetersInUseForComboBox()
        {
            try
            {
                // Materializar los datos primero
                var dosimeters = GetDosimetersByUse().ToList();

                // Convertir a KeyValuePair en memoria
                return dosimeters.Select(d => new KeyValuePair<int, string>(
                   d.DosimeterId, $"{d.DosimeterId}"))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tareas para ComboBox: " + ex.Message);
            }
        }
    }
}