using System;
using System.Data;
using FastSocietiesManagement.DataAccess;

namespace FastSocietiesManagement.Services
{
    public class MembershipService
    {
        private readonly MembershipRepository _membershipRepository;

        public MembershipService()
        {
            _membershipRepository = new MembershipRepository();
        }

        public bool ApplyForMembership(int studentId, int societyId)
        {
            // Business Rule: Prevent duplicate applications
            if (_membershipRepository.HasExistingMembership(studentId, societyId))
            {
                throw new InvalidOperationException("You already have a Pending or Approved membership for this society.");
            }

            return _membershipRepository.InsertMembership(studentId, societyId);
        }

        public DataTable GetUserMemberships(int studentId)
        {
            return _membershipRepository.GetMembershipsByStudent(studentId);
        }

        public DataTable GetPendingRequests(int societyId)
        {
            return _membershipRepository.GetPendingRequests(societyId);
        }

        public DataTable GetActiveMembers(int societyId)
        {
            return _membershipRepository.GetActiveMembers(societyId);
        }

        public bool ProcessMembershipRequest(int membershipId, string status)
        {
            if (status != "Approved" && status != "Rejected")
            {
                throw new ArgumentException("Invalid status provided.");
            }

            return _membershipRepository.UpdateMembershipStatus(membershipId, status);
        }

        public bool RevokeMembership(int membershipId)
        {
            // Changes the status from Approved to Rejected
            return _membershipRepository.UpdateMembershipStatus(membershipId, "Rejected");
        }
    }
}