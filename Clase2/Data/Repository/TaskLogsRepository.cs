using NucleoAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace NucleoAccess.Data
{
    public class TaskLogsRepository
    {
        private readonly NucleoAccessContext context;

        public TaskLogsRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public List<TasksLogs> GetAll()
        {
            try
            {
                return context.TasksLogs.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener ejecuciones de tareas: " + ex.Message, ex);
            }
        }

        public List<TasksLogs> GetAllOpen()
        {
            try
            {
                return context.TasksLogs
                    .Where(t => t.Status == "Abierta")
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener ejecuciones de tareas: " + ex.Message, ex);
            }
        }

        public TasksLogs GetById(int id)
        {
            try
            {
                return context.TasksLogs.Find(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener ejecución de tarea por ID: " + ex.Message, ex);
            }
        }

        public List<TasksLogs> GetAllUserById(string userId)
        {
            try
            {
                return context.TasksLogs
                    .Where(u => u.UserId == userId)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener usuario por ID: " + ex.Message);
            }
        }

        public void Add(TasksLogs tasksLogs)
        {
            try
            {
                context.TasksLogs.Add(tasksLogs);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar tarea: " + ex.Message, ex);
            }
        }

        public void Update(TasksLogs execution)
        {
            try
            {
                var existingExecution = context.TasksLogs.Find(execution.TaskLogsId) ?? throw new ArgumentException("Ejecución de tarea no encontrada.");
                existingExecution.EndTime = execution.EndTime;
                existingExecution.AbsorbedDose = execution.AbsorbedDose;
                existingExecution.Notes = execution.Notes;
                existingExecution.DosimeterId = execution.DosimeterId;
                existingExecution.Status = execution.Status;
                
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar tarea: " + ex.Message, ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var execution = context.TasksLogs.Find(id) ?? throw new ArgumentException("Ejecución de tarea no encontrada.");
                context.TasksLogs.Remove(execution);
                context.SaveChanges();
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception("Error al eliminar ejecución de tarea: " + dbEx.InnerException?.Message ?? dbEx.Message, dbEx);
            }
        }

        public bool HasActiveExecutions(int taskId)
        {
            return context.TasksLogs.Any(e => e.TaskId == taskId);
        }
    }
}