using System;
using System.Data;
using FastSocietiesManagement.DataAccess;
using FastSocietiesManagement.Models;

namespace FastSocietiesManagement.Services
{
    public class AdminService
    {
        private UserRepository _userRepository;
        private SocietyRepository _societyRepository;
        private EventRepository _eventRepository;
        private MembershipRepository _membershipRepository;
        private TaskRepository _taskRepository;

        public AdminService()
        {
            _userRepository = new UserRepository();
            _societyRepository = new SocietyRepository();
            _eventRepository = new EventRepository();
            _membershipRepository = new MembershipRepository();
            _taskRepository = new TaskRepository();
        }

        public DataTable GetAllStudents()
        {
            return _userRepository.GetAllStudents();
        }

        public bool UpdateStudentAccount(int userId, string fullName, string email)
        {
            return _userRepository.UpdateStudent(userId, fullName, email);
        }

        public bool DeleteStudentAccount(int userId)
        {
            return _userRepository.DeleteStudent(userId);
        }

        public DataTable GetAllSocieties()
        {
            return _societyRepository.GetAllSocieties();
        }

        public bool CreateSociety(string name, string description)
        {
            Society society = new Society
            {
                Name = name,
                Description = description
            };
            return _societyRepository.InsertSociety(society);
        }

        public bool ChangeSocietyStatus(int societyId, string status)
        {
            return _societyRepository.UpdateSocietyStatus(societyId, status);
        }

        public bool DeleteSociety(int societyId)
        {
            return _societyRepository.DeleteSociety(societyId);
        }

        public DataTable GetAllGlobalEvents()
        {
            return _eventRepository.GetAllGlobalEvents();
        }

        public DataTable GetAllGlobalMemberships()
        {
            return _membershipRepository.GetAllGlobalMemberships();
        }

        public DataTable GetAllGlobalTasks()
        {
            return _taskRepository.GetAllGlobalTasks();
        }

        public DataTable GetPendingGlobalEvents()
        {
            return _eventRepository.GetPendingGlobalEvents();
        }

        public bool ProcessEventRequest(int eventId, string status)
        {
            return _eventRepository.UpdateEventStatus(eventId, status);
        }
    }
}
