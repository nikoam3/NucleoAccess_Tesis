using NucleoAccess.Data;
using NucleoAccess.Data.Models;
using NucleoAccess.Data.Repository;
using System;
using System.Collections.Generic;

namespace NucleoAccess.Services
{
    public class TaskLogsService
    {
        private readonly TaskLogsRepository taskLogsRepository;
        private readonly TaskRepository taskRepository;
        private readonly UserRepository userRepository;
        private readonly DosimeterRepository dosimeterRepository;

        public TaskLogsService(TaskLogsRepository tasksLogsRepository, TaskRepository taskRepository, ZoneRepository zoneRepository, UserRepository userRepository, DosimeterRepository dosimeterRepository)
        {
            this.taskLogsRepository = tasksLogsRepository;
            this.taskRepository = taskRepository;
            this.userRepository = userRepository;
            this.dosimeterRepository = dosimeterRepository;
        }

        public void AddTasksLogs(TasksLogs tasksLogs)
        {
            try
            {
                if (taskRepository.GetById(tasksLogs.TaskId) == null)
                    throw new InvalidOperationException("La tarea asociada no existe.");
                if (userRepository.GetById(tasksLogs.UserId) == null)
                    throw new InvalidOperationException("El usuario asociado no existe.");
                if (string.IsNullOrWhiteSpace(tasksLogs.UserId))
                    throw new ArgumentException("El ID del usuario es obligatorio.");
                if (tasksLogs.StartTime == default(DateTime))
                    throw new ArgumentException("La fecha de inicio es obligatoria.");
                if (dosimeterRepository.GetById(tasksLogs.DosimeterId) == null)
                    throw new Exception("El dosímetro no existe.");
                if (string.IsNullOrWhiteSpace(tasksLogs.Status))
                    throw new Exception("El estado de la tarea es obligatorio.");

                taskLogsRepository.Add(tasksLogs);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear tarea logs: " + ex.Message);
            }
        }

        public void UpdateTasksLogs(TasksLogs tasksLogs)
        {
            try
            {
                if (tasksLogs == null || taskLogsRepository.GetById(tasksLogs.TaskLogsId) == null)
                    throw new ArgumentException("Ejecución no encontrada.");
                if (taskRepository.GetById(tasksLogs.TaskId) == null)
                    throw new InvalidOperationException("La tarea asociada no existe.");
                if (userRepository.GetById(tasksLogs.UserId) == null)
                    throw new InvalidOperationException("El usuario asociado no existe.");
                if (tasksLogs.EndTime.HasValue && tasksLogs.EndTime <= tasksLogs.StartTime)
                    throw new ArgumentException("La fecha de fin debe ser posterior a la de inicio.");
                if (tasksLogs.AbsorbedDose <= 0)
                    throw new ArgumentException("La dosis absorbida no puede ser negativa o igual a 0.");
                if (dosimeterRepository.GetById(tasksLogs.DosimeterId) == null)
                    throw new Exception("El dosímetro no existe.");
                if (string.IsNullOrWhiteSpace(tasksLogs.Status))
                    throw new Exception("El estado de la tarea es obligatorio.");
                if (string.IsNullOrWhiteSpace(tasksLogs.Notes))
                    throw new Exception("La nota es obligatoria.");

                taskLogsRepository.Update(tasksLogs);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al actualizar ejecución de tarea: " + ex.Message, ex);
            }
        }

        public void UpdateDosesTasksLogs(TasksLogs tasksLogs)
        {
            try
            {
                if (tasksLogs == null || taskLogsRepository.GetById(tasksLogs.TaskLogsId) == null)
                    throw new ArgumentException("Ejecución no encontrada.");
                if (taskRepository.GetById(tasksLogs.TaskId) == null)
                    throw new InvalidOperationException("La tarea asociada no existe.");
                if (userRepository.GetById(tasksLogs.UserId) == null)
                    throw new InvalidOperationException("El usuario asociado no existe.");
                if (tasksLogs.EndTime.HasValue && tasksLogs.EndTime <= tasksLogs.StartTime)
                    throw new ArgumentException("La fecha de fin debe ser posterior a la de inicio.");
                if (tasksLogs.AbsorbedDose < 0)
                    throw new ArgumentException("La dosis absorbida no puede ser negativa.");
                if (dosimeterRepository.GetById(tasksLogs.DosimeterId) == null)
                    throw new Exception("El dosímetro no existe.");

                taskLogsRepository.Update(tasksLogs);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al actualizar ejecución de tarea: " + ex.Message, ex);
            }
        }

        public void DeleteTasksLogs(int id)
        {
            try
            {
                var tasksLogs = taskLogsRepository.GetById(id) ?? throw new ArgumentException("Ejecución no encontrada.");
                taskLogsRepository.Delete(id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al eliminar ejecución de tarea: " + ex.Message, ex);
            }
        }

        public List<TasksLogs> GetAllTasksLogss()
        {
            try
            {
                return taskLogsRepository.GetAll();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener ejecuciones de tareas: " + ex.Message, ex);
            }
        }

        public List<TasksLogs> GetAllOpen()
        {
            try
            {
                return taskLogsRepository.GetAllOpen();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al obtener ejecuciones de tareas: " + ex.Message, ex);
            }
        }

        public TaskLogsRepository GetTaskLogsRepository()
        {
            return taskLogsRepository;
        }

        public List<TasksLogs> GetTasksByUserId(string userId)
        {
            try
            {
                if (userRepository.GetById(userId) == null)
                    throw new Exception("El usuario no existe.");

                return taskLogsRepository.GetAllUserById(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tareas por usuario: " + ex.Message);
            }
        }

        public TasksLogs GetById(int taskLogId)
        {
            try
            {
                if (taskLogsRepository.GetById(taskLogId) == null)
                    throw new Exception("La tarea no existe.");

                return taskLogsRepository.GetById(taskLogId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tareas por usuario: " + ex.Message);
            }
        }
    }
}