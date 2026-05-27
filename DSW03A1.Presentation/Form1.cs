using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;
using DSW03A1.BusinessLogic;
using DSW03A1.DataAccess;

namespace DSW03A1.Presentation
{
    public partial class Form1 : Form
    {
        private WorkshopService _workshopService;
        private RegistrationService _registrationService;

        public Form1()
        {
            InitializeComponent();
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _workshopService = new WorkshopService(Path.Combine(baseDir, "workshops.csv"));
            _registrationService = new RegistrationService(Path.Combine(baseDir, "registrations.csv"));
        }

        private void btnViewWorkshops_Click(object sender, EventArgs e)
        {
            lstDisplay.Items.Clear();
            lstDisplay.Items.Add(string.Format("{0,-8} {1,-35} {2,-22} {3,-10} {4}",
                "ID", "Title", "Category", "Capacity", "Available"));
            lstDisplay.Items.Add(new string('-', 90));

            List<DSW03A1.DataAccess.Workshop> open = _workshopService.GetOpenWorkshops();
            List<DSW03A1.DataAccess.Registration> allRegs = _registrationService.GetAll();

            foreach (var w in open)
            {
                int available = _workshopService.GetAvailableSpaces(w.WorkshopId, allRegs);
                lstDisplay.Items.Add(string.Format("{0,-8} {1,-35} {2,-22} {3,-10} {4}",
                    w.WorkshopId, w.Title, w.Category, w.Capacity, available));
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string error;
            string id = _registrationService.RegisterClient(
                txtClientName.Text, txtClientEmail.Text, txtWorkshopId.Text,
                _workshopService, out error);

            if (error != null)
                MessageBox.Show(error, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                MessageBox.Show("Registered successfully! Registration ID: " + id,
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtClientName.Clear(); txtClientEmail.Clear(); txtWorkshopId.Clear();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lstDisplay.Items.Clear();
            List<DSW03A1.DataAccess.Registration> results = _registrationService.SearchByEmail(txtSearchEmail.Text);

            if (results.Count == 0) { lstDisplay.Items.Add("No registrations found."); return; }

            lstDisplay.Items.Add(string.Format("{0,-8} {1,-8} {2,-25} {3,-30} {4}",
                "RegID", "WshpID", "Client Name", "Email", "Status"));
            lstDisplay.Items.Add(new string('-', 90));

            foreach (var r in results)
            {
                var workshop = _workshopService.GetById(r.WorkshopId);
                string title = workshop != null ? workshop.Title : r.WorkshopId;
                lstDisplay.Items.Add(string.Format("{0,-8} {1,-8} {2,-25} {3,-30} {4}",
                    r.RegistrationId, r.WorkshopId, r.ClientName, r.ClientEmail, r.Status));
                lstDisplay.Items.Add("         Workshop: " + title);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            string error;
            bool success = _registrationService.CancelRegistration(txtCancelId.Text, out error);

            if (!success)
                MessageBox.Show(error, "Cancellation Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                MessageBox.Show("Registration cancelled successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCancelId.Clear();
            }
        }

        private void btnAddWorkshop_Click(object sender, EventArgs e)
        {
            string error;
            string id = _workshopService.AddWorkshop(
                txtNewTitle.Text, txtNewCategory.Text, txtNewCapacity.Text, out error);

            if (error != null)
                MessageBox.Show(error, "Add Workshop Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
            {
                MessageBox.Show("Workshop added successfully! Workshop ID: " + id,
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewTitle.Clear(); txtNewCategory.Clear(); txtNewCapacity.Clear();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
