using NucleoAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace NucleoAccess.Data
{
    public class TaskRepository
    {
        private readonly NucleoAccessContext context;

        public TaskRepository(NucleoAccessContext _context)
        {
            context = _context;
        }

        public List<Tasks> GetAll()
        {
            try
            {
                return context.Tasks.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tareas: " + ex.Message, ex);
            }
        }

        public Tasks GetById(int id)
        {
            try
            {
                return context.Tasks.Find(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener tarea por ID: " + ex.Message, ex);
            }
        }

        public void Add(Tasks task)
        {
            try
            {
                context.Tasks.Add(task);
                context.SaveChanges();
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception("Error al agregar tarea: " + dbEx.InnerException?.Message ?? dbEx.Message, dbEx);
            }
        }

        public void Update(Tasks task)
        {
            try
            {
                var existingTask = context.Tasks.Find(task.TaskId) ?? throw new ArgumentException("Tarea no encontrada.");
                existingTask.Description = task.Description;
                existingTask.Name = task.Name;
                existingTask.ZoneId = task.ZoneId;
                existingTask.Limit = task.Limit;

                context.SaveChanges();
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception("Error al actualizar tarea: " + dbEx.InnerException?.Message ?? dbEx.Message, dbEx);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var task = context.Tasks.Find(id) ?? throw new ArgumentException("Tarea no encontrada.");
                context.Tasks.Remove(task);
                context.SaveChanges();
            }
            catch (DbUpdateException dbEx)
            {
                throw new Exception("Error al eliminar tarea: " + dbEx.InnerException?.Message ?? dbEx.Message, dbEx);
            }
        }
    }
}