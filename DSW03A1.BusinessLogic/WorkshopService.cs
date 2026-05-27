using System.Collections.Generic;
using System.Linq;
using DSW03A1.DataAccess;

namespace DSW03A1.BusinessLogic
{
    public class WorkshopService
    {
        private readonly WorkshopRepository _repo;
        private List<Workshop> _workshops;

        public WorkshopService(string workshopsFilePath)
        {
            _repo = new WorkshopRepository(workshopsFilePath);
            _workshops = _repo.LoadAll();
        }

        public List<Workshop> GetOpenWorkshops()
        {
            return _workshops.Where(w => w.Status == "Open").ToList();
        }

        public Workshop GetById(string workshopId)
        {
            return _workshops.FirstOrDefault(w => w.WorkshopId == workshopId);
        }

        public int GetAvailableSpaces(string workshopId, List<Registration> allRegistrations)
        {
            var workshop = GetById(workshopId);
            if (workshop == null) return 0;
            int active = allRegistrations.Count(r => r.WorkshopId == workshopId && r.Status == "Active");
            return workshop.Capacity - active;
        }

        public string AddWorkshop(string title, string category, string capacityStr, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(title)) { error = "Title is required."; return null; }
            if (string.IsNullOrWhiteSpace(category)) { error = "Category is required."; return null; }

            int capacity;
            if (!int.TryParse(capacityStr, out capacity) || capacity <= 0)
            {
                error = "Capacity must be a number greater than 0.";
                return null;
            }

            string newId = GenerateWorkshopId();
            _workshops.Add(new Workshop
            {
                WorkshopId = newId,
                Title = title.Trim(),
                Category = category.Trim(),
                Capacity = capacity,
                Status = "Open"
            });
            _repo.SaveAll(_workshops);
            return newId;
        }

        private string GenerateWorkshopId()
        {
            int max = 0;
            foreach (var w in _workshops)
            {
                int num;
                if (w.WorkshopId.Length > 1 && int.TryParse(w.WorkshopId.Substring(1), out num) && num > max)
                    max = num;
            }
            return "W" + (max + 1).ToString("D3");
        }
    }
}
