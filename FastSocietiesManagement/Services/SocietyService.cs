using System;
using System.Collections.Generic;
using FastSocietiesManagement.DataAccess;
using FastSocietiesManagement.Models;

namespace FastSocietiesManagement.Services
{
    public class SocietyService
    {
        private readonly SocietyRepository _societyRepository;

        public SocietyService()
        {
            _societyRepository = new SocietyRepository();
        }

        public List<Society> GetAvailableSocieties()
        {
            return _societyRepository.GetApprovedSocieties();
        }

        public Society GetSocietyProfile(int headUserId)
        {
            return _societyRepository.GetSocietyByHeadId(headUserId);
        }

        public bool SaveSocietyProfile(int headUserId, string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Society Name cannot be empty.");

            Society existingSociety = _societyRepository.GetSocietyByHeadId(headUserId);

            if (existingSociety != null)
            {
                existingSociety.Name = name;
                existingSociety.Description = description;
                return _societyRepository.UpdateSocietyProfile(existingSociety);
            }
            else
            {
                Society newSociety = new Society
                {
                    HeadUserID = headUserId,
                    Name = name,
                    Description = description
                };
                return _societyRepository.InsertSociety(newSociety);
            }
        }
    }
}