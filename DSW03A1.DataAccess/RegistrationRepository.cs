using System;
using System.Collections.Generic;
using System.IO;

namespace DSW03A1.DataAccess
{
    public class RegistrationRepository
    {
        private string _filePath;

        public RegistrationRepository(string filePath)
        {
            _filePath = filePath;
        }

        public List<Registration> LoadAll()
        {
            List<Registration> registrations = new List<Registration>();

            if (!File.Exists(_filePath))
                return registrations;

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
                        if (status != "Active" && status != "Cancelled")
                            continue;

                        Registration registration = new Registration();
                        registration.RegistrationId = parts[0].Trim();
                        registration.WorkshopId = parts[1].Trim();
                        registration.ClientName = parts[2].Trim();
                        registration.ClientEmail = parts[3].Trim();
                        registration.Status = status;

                        registrations.Add(registration);
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
            return registrations;
        }

        public void SaveAll(List<Registration> registrations)
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false))
            {
                writer.WriteLine("RegistrationId,WorkshopId,ClientName,ClientEmail,Status");

                foreach (Registration registration in registrations)
                {
                    writer.WriteLine(registration.RegistrationId + "," + registration.WorkshopId + "," + registration.ClientName + "," + registration.ClientEmail + "," + registration.Status);
                }
            }
        }
    }
}
