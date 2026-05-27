using System;
using System.Collections.Generic;
using System.IO;

namespace DSW03A1.DataAccess
{
    public class WorkshopRepository
    {
        private string _filePath;

        public WorkshopRepository(string filePath)
        {
            _filePath = filePath;
        }

        public List<Workshop> LoadAll()
        {
            List<Workshop> workshops = new List<Workshop>();

            if (!File.Exists(_filePath))
                return workshops;

            using (StreamReader reader = new StreamReader(_filePath))
            {
                reader.ReadLine();

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    try
                    {
                        string[] parts = line.Split(',');

                        if (parts.Length < 5)
                            continue;

                        if (string.IsNullOrWhiteSpace(parts[0]) ||
                            string.IsNullOrWhiteSpace(parts[1]) ||
                            string.IsNullOrWhiteSpace(parts[2]) ||
                            string.IsNullOrWhiteSpace(parts[3]) ||
                            string.IsNullOrWhiteSpace(parts[4]))
                            continue;

                        string status = parts[4].Trim();
                        if (status != "Open" && status != "Closed")
                            continue;

                        int capacity;
                        if (!int.TryParse(parts[3].Trim(), out capacity))
                            continue;

                        Workshop workshop = new Workshop();
                        workshop.WorkshopId = parts[0].Trim();
                        workshop.Title = parts[1].Trim();
                        workshop.Category = parts[2].Trim();
                        workshop.Capacity = capacity;
                        workshop.Status = status;

                        workshops.Add(workshop);
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
            return workshops;
        }

        public void SaveAll(List<Workshop> workshops)
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false))
            {
                writer.WriteLine("WorkshopId,Title,Category,Capacity,Status");

                foreach (Workshop workshop in workshops)
                {
                    writer.WriteLine(workshop.WorkshopId + "," + workshop.Title + "," + workshop.Category + "," + workshop.Capacity + "," + workshop.Status);
                }
            }
        }
    }
}
