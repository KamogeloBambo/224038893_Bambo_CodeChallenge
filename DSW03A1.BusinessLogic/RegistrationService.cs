using System.Collections.Generic;
using System.Linq;
using DSW03A1.DataAccess;

namespace DSW03A1.BusinessLogic
{
    public class RegistrationService
    {
        private readonly RegistrationRepository _repo;
        private List<Registration> _registrations;

        public RegistrationService(string registrationsFilePath)
        {
            _repo = new RegistrationRepository(registrationsFilePath);
            _registrations = _repo.LoadAll();
        }

        public List<Registration> GetAll()
        {
            return _registrations;
        }

        public string RegisterClient(string clientName, string clientEmail, string workshopId,
            WorkshopService workshopService, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(clientName)) { error = "Client name is required."; return null; }
            if (string.IsNullOrWhiteSpace(clientEmail)) { error = "Client email is required."; return null; }
            if (string.IsNullOrWhiteSpace(workshopId)) { error = "Workshop ID is required."; return null; }

            var workshop = workshopService.GetById(workshopId);
            if (workshop == null) { error = "Workshop not found."; return null; }
            if (workshop.Status != "Open") { error = "Workshop is not open for registration."; return null; }

            bool duplicate = _registrations.Any(r =>
                r.WorkshopId == workshopId &&
                r.ClientEmail.ToLower() == clientEmail.Trim().ToLower() &&
                r.Status == "Active");
            if (duplicate) { error = "This client is already registered for this workshop."; return null; }

            int available = workshopService.GetAvailableSpaces(workshopId, _registrations);
            if (available <= 0) { error = "No available spaces in this workshop."; return null; }

            string newId = GenerateRegistrationId();
            _registrations.Add(new Registration
            {
                RegistrationId = newId,
                WorkshopId = workshopId,
                ClientName = clientName.Trim(),
                ClientEmail = clientEmail.Trim(),
                Status = "Active"
            });
            _repo.SaveAll(_registrations);
            return newId;
        }

        public bool CancelRegistration(string registrationId, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(registrationId)) { error = "Registration ID is required."; return false; }

            var reg = _registrations.FirstOrDefault(r => r.RegistrationId == registrationId);
            if (reg == null) { error = "Registration not found."; return false; }
            if (reg.Status == "Cancelled") { error = "Registration is already cancelled."; return false; }

            reg.Status = "Cancelled";
            _repo.SaveAll(_registrations);
            return true;
        }

        public List<Registration> SearchByEmail(string emailQuery)
        {
            if (string.IsNullOrWhiteSpace(emailQuery)) return new List<Registration>();
            return _registrations
                .Where(r => r.ClientEmail.Contains(emailQuery.Trim()))
                .ToList();
        }

        private string GenerateRegistrationId()
        {
            int max = 0;
            foreach (var r in _registrations)
            {
                int num;
                if (r.RegistrationId.Length > 1 && int.TryParse(r.RegistrationId.Substring(1), out num) && num > max)
                    max = num;
            }
            return "R" + (max + 1).ToString("D3");
        }
    }
}
