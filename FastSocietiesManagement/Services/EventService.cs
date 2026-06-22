using System;
using System.Data;
using System.Linq;
using FastSocietiesManagement.DataAccess;
using FastSocietiesManagement.Models;

namespace FastSocietiesManagement.Services
{
    public class EventService
    {
        private readonly EventRepository _eventRepository;

        public EventService()
        {
            _eventRepository = new EventRepository();
        }

        public DataTable GetUpcomingEvents()
        {
            return _eventRepository.GetUpcomingEvents();
        }

        public DataTable GetMyTickets(int studentId)
        {
            return _eventRepository.GetMyTickets(studentId);
        }

        public string RegisterForEvent(int studentId, int eventId)
        {
            if (_eventRepository.HasExistingRegistration(studentId, eventId))
            {
                throw new InvalidOperationException("You are already registered for this event.");
            }

            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            string passCode = new string(Enumerable.Repeat(chars, 6)
              .Select(s => s[random.Next(s.Length)]).ToArray());

            bool isRegistered = _eventRepository.InsertEventRegistration(studentId, eventId, passCode);

            if (isRegistered)
            {
                return passCode;
            }

            throw new Exception("Failed to register for the event. Please try again.");
        }

        public DataTable GetEventsBySociety(int societyId)
        {
            return _eventRepository.GetEventsBySociety(societyId);
        }

        public bool CreateEvent(Event newEvent)
        {
            if (string.IsNullOrWhiteSpace(newEvent.Title))
                throw new ArgumentException("Event Title is required.");
            if (newEvent.EventDate == null || newEvent.EventDate <= DateTime.Now)
                throw new ArgumentException("Event Date must be in the future.");

            return _eventRepository.InsertEvent(newEvent);
        }

        public bool UpdateEvent(Event existingEvent)
        {
            if (existingEvent.EventID <= 0)
                throw new ArgumentException("Valid Event ID is required.");
            if (string.IsNullOrWhiteSpace(existingEvent.Title))
                throw new ArgumentException("Event Title is required.");

            return _eventRepository.UpdateEvent(existingEvent);
        }

        public bool CancelEvent(int eventId)
        {
            if (eventId <= 0)
                throw new ArgumentException("Valid Event ID is required to cancel.");

            return _eventRepository.CancelEvent(eventId);
        }
    }
}