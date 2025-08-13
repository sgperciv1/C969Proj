namespace C969Proj.Forms
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.calMainMenu = new System.Windows.Forms.MonthCalendar();
            this.dgvAppoinment = new System.Windows.Forms.DataGridView();
            this.tsiLoginStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.customersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAddAppoiontment = new System.Windows.Forms.Button();
            this.btnEditAppointment = new System.Windows.Forms.Button();
            this.btnDeleteAppointment = new System.Windows.Forms.Button();
            this.btnCloseMainMenu = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.btnSearchCalendar = new System.Windows.Forms.Button();
            this.rbtnPacific = new System.Windows.Forms.RadioButton();
            this.rbtnMountain = new System.Windows.Forms.RadioButton();
            this.radioCentral = new System.Windows.Forms.RadioButton();
            this.radioEastern = new System.Windows.Forms.RadioButton();
            this.lblTimeZone = new System.Windows.Forms.Label();
            this.btnViewDetails = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppoinment)).BeginInit();
            this.tsiLoginStrip.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Main Menu";
            // 
            // calMainMenu
            // 
            this.calMainMenu.Location = new System.Drawing.Point(12, 74);
            this.calMainMenu.Name = "calMainMenu";
            this.calMainMenu.TabIndex = 6;
            this.calMainMenu.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.calMainMenu_DateChanged);
            // 
            // dgvAppoinment
            // 
            this.dgvAppoinment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppoinment.Location = new System.Drawing.Point(250, 119);
            this.dgvAppoinment.Name = "dgvAppoinment";
            this.dgvAppoinment.Size = new System.Drawing.Size(723, 508);
            this.dgvAppoinment.TabIndex = 8;
            // 
            // tsiLoginStrip
            // 
            this.tsiLoginStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.tsiLoginStrip.Location = new System.Drawing.Point(0, 643);
            this.tsiLoginStrip.Name = "tsiLoginStrip";
            this.tsiLoginStrip.Size = new System.Drawing.Size(985, 22);
            this.tsiLoginStrip.TabIndex = 9;
            this.tsiLoginStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(118, 17);
            this.toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.customersToolStripMenuItem,
            this.reportsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(985, 24);
            this.menuStrip1.TabIndex = 10;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // customersToolStripMenuItem
            // 
            this.customersToolStripMenuItem.Name = "customersToolStripMenuItem";
            this.customersToolStripMenuItem.Size = new System.Drawing.Size(76, 20);
            this.customersToolStripMenuItem.Text = "Customers";
            this.customersToolStripMenuItem.Click += new System.EventHandler(this.customersToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.reportsToolStripMenuItem.Text = "Reports";
            this.reportsToolStripMenuItem.Click += new System.EventHandler(this.reportsToolStripMenuItem_Click);
            // 
            // btnAddAppoiontment
            // 
            this.btnAddAppoiontment.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddAppoiontment.Location = new System.Drawing.Point(12, 238);
            this.btnAddAppoiontment.Name = "btnAddAppoiontment";
            this.btnAddAppoiontment.Size = new System.Drawing.Size(227, 40);
            this.btnAddAppoiontment.TabIndex = 1;
            this.btnAddAppoiontment.Text = "Add";
            this.btnAddAppoiontment.UseVisualStyleBackColor = true;
            this.btnAddAppoiontment.Click += new System.EventHandler(this.btnAddAppoiontment_Click);
            // 
            // btnEditAppointment
            // 
            this.btnEditAppointment.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditAppointment.Location = new System.Drawing.Point(12, 284);
            this.btnEditAppointment.Name = "btnEditAppointment";
            this.btnEditAppointment.Size = new System.Drawing.Size(227, 40);
            this.btnEditAppointment.TabIndex = 2;
            this.btnEditAppointment.Text = "Edit";
            this.btnEditAppointment.UseVisualStyleBackColor = true;
            this.btnEditAppointment.Click += new System.EventHandler(this.btnEditAppointment_Click);
            // 
            // btnDeleteAppointment
            // 
            this.btnDeleteAppointment.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteAppointment.Location = new System.Drawing.Point(12, 330);
            this.btnDeleteAppointment.Name = "btnDeleteAppointment";
            this.btnDeleteAppointment.Size = new System.Drawing.Size(227, 40);
            this.btnDeleteAppointment.TabIndex = 3;
            this.btnDeleteAppointment.Text = "Delete";
            this.btnDeleteAppointment.UseVisualStyleBackColor = true;
            this.btnDeleteAppointment.Click += new System.EventHandler(this.btnDeleteAppointment_Click);
            // 
            // btnCloseMainMenu
            // 
            this.btnCloseMainMenu.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseMainMenu.Location = new System.Drawing.Point(12, 587);
            this.btnCloseMainMenu.Name = "btnCloseMainMenu";
            this.btnCloseMainMenu.Size = new System.Drawing.Size(227, 40);
            this.btnCloseMainMenu.TabIndex = 7;
            this.btnCloseMainMenu.Text = "Close";
            this.btnCloseMainMenu.UseVisualStyleBackColor = true;
            this.btnCloseMainMenu.Click += new System.EventHandler(this.btnCloseMainMenu_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(251, 74);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(472, 26);
            this.textBox1.TabIndex = 11;
            // 
            // btnSearchCalendar
            // 
            this.btnSearchCalendar.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchCalendar.Location = new System.Drawing.Point(746, 74);
            this.btnSearchCalendar.Name = "btnSearchCalendar";
            this.btnSearchCalendar.Size = new System.Drawing.Size(227, 28);
            this.btnSearchCalendar.TabIndex = 12;
            this.btnSearchCalendar.Text = "Search";
            this.btnSearchCalendar.UseVisualStyleBackColor = true;
            // 
            // rbtnPacific
            // 
            this.rbtnPacific.AutoSize = true;
            this.rbtnPacific.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnPacific.Location = new System.Drawing.Point(12, 456);
            this.rbtnPacific.Name = "rbtnPacific";
            this.rbtnPacific.Size = new System.Drawing.Size(164, 24);
            this.rbtnPacific.TabIndex = 13;
            this.rbtnPacific.TabStop = true;
            this.rbtnPacific.Text = "Pacific Standard Time";
            this.rbtnPacific.UseVisualStyleBackColor = true;
            // 
            // rbtnMountain
            // 
            this.rbtnMountain.AutoSize = true;
            this.rbtnMountain.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnMountain.Location = new System.Drawing.Point(12, 486);
            this.rbtnMountain.Name = "rbtnMountain";
            this.rbtnMountain.Size = new System.Drawing.Size(180, 24);
            this.rbtnMountain.TabIndex = 14;
            this.rbtnMountain.TabStop = true;
            this.rbtnMountain.Text = "Mountain Standard Time";
            this.rbtnMountain.UseVisualStyleBackColor = true;
            // 
            // radioCentral
            // 
            this.radioCentral.AutoSize = true;
            this.radioCentral.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioCentral.Location = new System.Drawing.Point(12, 516);
            this.radioCentral.Name = "radioCentral";
            this.radioCentral.Size = new System.Drawing.Size(161, 24);
            this.radioCentral.TabIndex = 15;
            this.radioCentral.TabStop = true;
            this.radioCentral.Text = "Central Daylight Time";
            this.radioCentral.UseVisualStyleBackColor = true;
            // 
            // radioEastern
            // 
            this.radioEastern.AutoSize = true;
            this.radioEastern.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioEastern.Location = new System.Drawing.Point(12, 546);
            this.radioEastern.Name = "radioEastern";
            this.radioEastern.Size = new System.Drawing.Size(169, 24);
            this.radioEastern.TabIndex = 16;
            this.radioEastern.TabStop = true;
            this.radioEastern.Text = "Eastern Standard Time";
            this.radioEastern.UseVisualStyleBackColor = true;
            // 
            // lblTimeZone
            // 
            this.lblTimeZone.AutoSize = true;
            this.lblTimeZone.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeZone.Location = new System.Drawing.Point(8, 424);
            this.lblTimeZone.Name = "lblTimeZone";
            this.lblTimeZone.Size = new System.Drawing.Size(120, 20);
            this.lblTimeZone.TabIndex = 17;
            this.lblTimeZone.Text = "Select Time Zone:";
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewDetails.Location = new System.Drawing.Point(12, 376);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(227, 40);
            this.btnViewDetails.TabIndex = 18;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = true;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 665);
            this.Controls.Add(this.btnViewDetails);
            this.Controls.Add(this.lblTimeZone);
            this.Controls.Add(this.radioEastern);
            this.Controls.Add(this.radioCentral);
            this.Controls.Add(this.rbtnMountain);
            this.Controls.Add(this.rbtnPacific);
            this.Controls.Add(this.btnSearchCalendar);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.tsiLoginStrip);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.dgvAppoinment);
            this.Controls.Add(this.btnCloseMainMenu);
            this.Controls.Add(this.calMainMenu);
            this.Controls.Add(this.btnDeleteAppointment);
            this.Controls.Add(this.btnEditAppointment);
            this.Controls.Add(this.btnAddAppoiontment);
            this.Controls.Add(this.label1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Main";
            this.Text = "Main Menu";
            this.Load += new System.EventHandler(this.MainMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppoinment)).EndInit();
            this.tsiLoginStrip.ResumeLayout(false);
            this.tsiLoginStrip.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MonthCalendar calMainMenu;
        private System.Windows.Forms.DataGridView dgvAppoinment;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.StatusStrip tsiLoginStrip;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem customersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.Button btnAddAppoiontment;
        private System.Windows.Forms.Button btnEditAppointment;
        private System.Windows.Forms.Button btnDeleteAppointment;
        private System.Windows.Forms.Button btnCloseMainMenu;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnSearchCalendar;
        private System.Windows.Forms.RadioButton rbtnPacific;
        private System.Windows.Forms.RadioButton rbtnMountain;
        private System.Windows.Forms.RadioButton radioCentral;
        private System.Windows.Forms.RadioButton radioEastern;
        private System.Windows.Forms.Label lblTimeZone;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Button btnViewDetails;
    }
}