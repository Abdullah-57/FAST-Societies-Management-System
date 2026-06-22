using System;
using System.Data;
using FastSocietiesManagement.DataAccess;

namespace FastSocietiesManagement.Services
{
    public class TaskService
    {
        private readonly TaskRepository _taskRepository;

        public TaskService()
        {
            _taskRepository = new TaskRepository();
        }

        public DataTable GetTasksBySociety(int societyId)
        {
            return _taskRepository.GetTasksBySociety(societyId);
        }

        public bool AssignTask(int societyId, int assignedToStudentId, string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Task description cannot be empty.");

            return _taskRepository.InsertTask(societyId, assignedToStudentId, description);
        }
    }
}