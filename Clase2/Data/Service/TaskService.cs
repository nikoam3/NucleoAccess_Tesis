using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NucleoAccess.Data.Service
{
    public class TaskService
    {
        private readonly TaskRepository taskRepository;
        private readonly ZoneRepository zoneRepository;

        public TaskService(TaskRepository tasksRepository, ZoneRepository zonesRepository)
        {
            taskRepository = tasksRepository;
            zoneRepository = zonesRepository;
        }

        public void CreateTask(Tasks task)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(task.Description))
                    throw new Exception("La descripción de la tarea es obligatoria.");
                if (zoneRepository.GetById(task.ZoneId) == null)
                    throw new Exception("La zona no existe.");
                if (string.IsNullOrWhiteSpace(task.Name))
                    throw new Exception("El nombre de la tarea es obligatorio.");
                if (task.Limit <= 0)
                    throw new Exception("El límite de la tarea es obligatorio y mayor a 0.");

                taskRepository.Add(task);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear tarea: " + ex.Message);
            }
        }

        public void UpdateTask(Tasks task)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(task.Description))
                    throw new Exception("La descripción de la tarea es obligatoria.");
                if (zoneRepository.GetById(task.ZoneId) == null)
                    throw new Exception("La zona no existe.");
                 if (string.IsNullOrWhiteSpace(task.Name))
                    throw new Exception("El nombre de la tarea es obligatorio.");
                if (task.Limit <= 0)
                    throw new Exception("El límite de la tarea es obligatorio y mayor a 0.");

                taskRepository.Update(task);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar tarea: " + ex.Message);
            }
        }

        public void DeleteTask(int taskId)
        {
            try
            {
                if (taskRepository.GetById(taskId) == null)
                    throw new Exception("Tarea no encontrada.");

                taskRepository.Delete(taskId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar tarea: " + ex.Message);
            }
        }

        public List<Tasks> GetAllTasks()
        {
            try
            {
                return taskRepository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tareas: " + ex.Message);
            }
        }

        public Tasks GetById(int taskId)
        {
            try
            {
                var task = taskRepository.GetById(taskId);
                return task ?? throw new Exception("Tarea no encontrada.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarea: " + ex.Message);
            }
        }

        public List<KeyValuePair<int, string>> GetAllTasksForComboBox()
        {
            try
            {
                // Materializar los datos primero
                var tasks = taskRepository.GetAll()
                    .Select(t => new { t.TaskId, t.Name })
                    .OrderBy(t => t.TaskId)
                    .ToList();

                // Convertir a KeyValuePair en memoria
                return tasks.Select(t => new KeyValuePair<int, string>(
                   t.TaskId, $"{t.TaskId} - {t.Name}"))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tareas para ComboBox: " + ex.Message);
            }
        }
    }
}