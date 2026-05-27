namespace DSW03A1.Presentation
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.grpView = new System.Windows.Forms.GroupBox();
            this.btnViewWorkshops = new System.Windows.Forms.Button();
            this.grpRegister = new System.Windows.Forms.GroupBox();
            this.lblClientName = new System.Windows.Forms.Label();
            this.txtClientName = new System.Windows.Forms.TextBox();
            this.lblClientEmail = new System.Windows.Forms.Label();
            this.txtClientEmail = new System.Windows.Forms.TextBox();
            this.lblWorkshopId = new System.Windows.Forms.Label();
            this.txtWorkshopId = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblSearchEmail = new System.Windows.Forms.Label();
            this.txtSearchEmail = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.grpCancel = new System.Windows.Forms.GroupBox();
            this.lblCancelId = new System.Windows.Forms.Label();
            this.txtCancelId = new System.Windows.Forms.TextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpAddWorkshop = new System.Windows.Forms.GroupBox();
            this.lblNewTitle = new System.Windows.Forms.Label();
            this.txtNewTitle = new System.Windows.Forms.TextBox();
            this.lblNewCategory = new System.Windows.Forms.Label();
            this.txtNewCategory = new System.Windows.Forms.TextBox();
            this.lblNewCapacity = new System.Windows.Forms.Label();
            this.txtNewCapacity = new System.Windows.Forms.TextBox();
            this.btnAddWorkshop = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblDisplay = new System.Windows.Forms.Label();
            this.lstDisplay = new System.Windows.Forms.ListBox();

            // grpView
            this.grpView.Controls.Add(this.btnViewWorkshops);
            this.grpView.Location = new System.Drawing.Point(12, 12);
            this.grpView.Size = new System.Drawing.Size(210, 55);
            this.grpView.Text = "1. Available Workshops";
            this.btnViewWorkshops.Location = new System.Drawing.Point(10, 20);
            this.btnViewWorkshops.Size = new System.Drawing.Size(185, 25);
            this.btnViewWorkshops.Text = "View Available Workshops";
            this.btnViewWorkshops.Click += new System.EventHandler(this.btnViewWorkshops_Click);

            // grpRegister
            this.grpRegister.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblClientName, this.txtClientName,
                this.lblClientEmail, this.txtClientEmail,
                this.lblWorkshopId, this.txtWorkshopId,
                this.btnRegister });
            this.grpRegister.Location = new System.Drawing.Point(12, 75);
            this.grpRegister.Size = new System.Drawing.Size(320, 140);
            this.grpRegister.Text = "2. Register Client";
            this.lblClientName.Location = new System.Drawing.Point(10, 22); this.lblClientName.Size = new System.Drawing.Size(90, 20); this.lblClientName.Text = "Client Name:";
            this.txtClientName.Location = new System.Drawing.Point(105, 20); this.txtClientName.Size = new System.Drawing.Size(200, 20);
            this.lblClientEmail.Location = new System.Drawing.Point(10, 50); this.lblClientEmail.Size = new System.Drawing.Size(90, 20); this.lblClientEmail.Text = "Client Email:";
            this.txtClientEmail.Location = new System.Drawing.Point(105, 48); this.txtClientEmail.Size = new System.Drawing.Size(200, 20);
            this.lblWorkshopId.Location = new System.Drawing.Point(10, 78); this.lblWorkshopId.Size = new System.Drawing.Size(90, 20); this.lblWorkshopId.Text = "Workshop ID:";
            this.txtWorkshopId.Location = new System.Drawing.Point(105, 76); this.txtWorkshopId.Size = new System.Drawing.Size(200, 20);
            this.btnRegister.Location = new System.Drawing.Point(105, 108); this.btnRegister.Size = new System.Drawing.Size(130, 25); this.btnRegister.Text = "Register Client";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // grpSearch
            this.grpSearch.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSearchEmail, this.txtSearchEmail, this.btnSearch });
            this.grpSearch.Location = new System.Drawing.Point(12, 225);
            this.grpSearch.Size = new System.Drawing.Size(320, 65);
            this.grpSearch.Text = "3. Search by Email";
            this.lblSearchEmail.Location = new System.Drawing.Point(10, 25); this.lblSearchEmail.Size = new System.Drawing.Size(45, 20); this.lblSearchEmail.Text = "Email:";
            this.txtSearchEmail.Location = new System.Drawing.Point(60, 23); this.txtSearchEmail.Size = new System.Drawing.Size(175, 20);
            this.btnSearch.Location = new System.Drawing.Point(245, 22); this.btnSearch.Size = new System.Drawing.Size(60, 23); this.btnSearch.Text = "Search";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // grpCancel
            this.grpCancel.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblCancelId, this.txtCancelId, this.btnCancel });
            this.grpCancel.Location = new System.Drawing.Point(12, 300);
            this.grpCancel.Size = new System.Drawing.Size(320, 65);
            this.grpCancel.Text = "4. Cancel Registration";
            this.lblCancelId.Location = new System.Drawing.Point(10, 25); this.lblCancelId.Size = new System.Drawing.Size(90, 20); this.lblCancelId.Text = "Reg ID:";
            this.txtCancelId.Location = new System.Drawing.Point(105, 23); this.txtCancelId.Size = new System.Drawing.Size(130, 20);
            this.btnCancel.Location = new System.Drawing.Point(245, 22); this.btnCancel.Size = new System.Drawing.Size(60, 23); this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // grpAddWorkshop
            this.grpAddWorkshop.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblNewTitle, this.txtNewTitle,
                this.lblNewCategory, this.txtNewCategory,
                this.lblNewCapacity, this.txtNewCapacity,
                this.btnAddWorkshop });
            this.grpAddWorkshop.Location = new System.Drawing.Point(12, 375);
            this.grpAddWorkshop.Size = new System.Drawing.Size(320, 140);
            this.grpAddWorkshop.Text = "5. Add New Workshop";
            this.lblNewTitle.Location = new System.Drawing.Point(10, 22); this.lblNewTitle.Size = new System.Drawing.Size(90, 20); this.lblNewTitle.Text = "Title:";
            this.txtNewTitle.Location = new System.Drawing.Point(105, 20); this.txtNewTitle.Size = new System.Drawing.Size(200, 20);
            this.lblNewCategory.Location = new System.Drawing.Point(10, 50); this.lblNewCategory.Size = new System.Drawing.Size(90, 20); this.lblNewCategory.Text = "Category:";
            this.txtNewCategory.Location = new System.Drawing.Point(105, 48); this.txtNewCategory.Size = new System.Drawing.Size(200, 20);
            this.lblNewCapacity.Location = new System.Drawing.Point(10, 78); this.lblNewCapacity.Size = new System.Drawing.Size(90, 20); this.lblNewCapacity.Text = "Capacity:";
            this.txtNewCapacity.Location = new System.Drawing.Point(105, 76); this.txtNewCapacity.Size = new System.Drawing.Size(200, 20);
            this.btnAddWorkshop.Location = new System.Drawing.Point(105, 108); this.btnAddWorkshop.Size = new System.Drawing.Size(130, 25); this.btnAddWorkshop.Text = "Add Workshop";
            this.btnAddWorkshop.Click += new System.EventHandler(this.btnAddWorkshop_Click);

            // btnExit
            this.btnExit.Location = new System.Drawing.Point(12, 525);
            this.btnExit.Size = new System.Drawing.Size(100, 30);
            this.btnExit.Text = "6. Exit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // lstDisplay
            this.lblDisplay.Location = new System.Drawing.Point(345, 12);
            this.lblDisplay.Size = new System.Drawing.Size(60, 20);
            this.lblDisplay.Text = "Results:";
            this.lstDisplay.Font = new System.Drawing.Font("Courier New", 8.25F);
            this.lstDisplay.Location = new System.Drawing.Point(345, 35);
            this.lstDisplay.Size = new System.Drawing.Size(630, 520);
            this.lstDisplay.HorizontalScrollbar = true;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(995, 575);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.grpView, this.grpRegister, this.grpSearch,
                this.grpCancel, this.grpAddWorkshop,
                this.btnExit, this.lblDisplay, this.lstDisplay });
            this.Text = "Workshop Booking System";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }
        #endregion

        private System.Windows.Forms.GroupBox grpView;
        private System.Windows.Forms.Button btnViewWorkshops;
        private System.Windows.Forms.GroupBox grpRegister;
        private System.Windows.Forms.Label lblClientName;
        private System.Windows.Forms.TextBox txtClientName;
        private System.Windows.Forms.Label lblClientEmail;
        private System.Windows.Forms.TextBox txtClientEmail;
        private System.Windows.Forms.Label lblWorkshopId;
        private System.Windows.Forms.TextBox txtWorkshopId;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchEmail;
        private System.Windows.Forms.TextBox txtSearchEmail;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.GroupBox grpCancel;
        private System.Windows.Forms.Label lblCancelId;
        private System.Windows.Forms.TextBox txtCancelId;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpAddWorkshop;
        private System.Windows.Forms.Label lblNewTitle;
        private System.Windows.Forms.TextBox txtNewTitle;
        private System.Windows.Forms.Label lblNewCategory;
        private System.Windows.Forms.TextBox txtNewCategory;
        private System.Windows.Forms.Label lblNewCapacity;
        private System.Windows.Forms.TextBox txtNewCapacity;
        private System.Windows.Forms.Button btnAddWorkshop;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.ListBox lstDisplay;
    }
}
