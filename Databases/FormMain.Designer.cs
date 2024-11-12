namespace Databases
{
    partial class FormMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.MenuStripMain = new System.Windows.Forms.MenuStrip();
            this.FileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.AboutProgramToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ReferencesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PremisesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.WorkersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.RequirementsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ClientsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.запросыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ContextMenuStripMain = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.FilesContextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ExitContextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AboutProgramContextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ReferencesContextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PremisesContextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.WorkersContextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.RequirementsContextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ClientsContextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStrip = new System.Windows.Forms.ToolStrip();
            this.ExitToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.AboutProgramToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.PremisesToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.WorkersToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.RequirementsToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.ClientsToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.MenuStripMain.SuspendLayout();
            this.ContextMenuStripMain.SuspendLayout();
            this.ToolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // MenuStripMain
            // 
            this.MenuStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MenuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FileToolStripMenuItem,
            this.ReferencesToolStripMenuItem});
            this.MenuStripMain.Location = new System.Drawing.Point(0, 0);
            this.MenuStripMain.Name = "MenuStripMain";
            this.MenuStripMain.Size = new System.Drawing.Size(800, 28);
            this.MenuStripMain.TabIndex = 0;
            this.MenuStripMain.Text = "menuStrip1";
            // 
            // FileToolStripMenuItem
            // 
            this.FileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ExitToolStripMenuItem,
            this.ToolStripSeparator,
            this.AboutProgramToolStripMenuItem});
            this.FileToolStripMenuItem.Name = "FileToolStripMenuItem";
            this.FileToolStripMenuItem.Size = new System.Drawing.Size(59, 24);
            this.FileToolStripMenuItem.Text = "Файл";
            this.FileToolStripMenuItem.ToolTipText = "О программе...";
            // 
            // ExitToolStripMenuItem
            // 
            this.ExitToolStripMenuItem.Image = global::Databases.Properties.Resources.Exit_icon_96_png;
            this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
            this.ExitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.X)));
            this.ExitToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.ExitToolStripMenuItem.Text = "Выход";
            this.ExitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItem_Click);
            // 
            // ToolStripSeparator
            // 
            this.ToolStripSeparator.Name = "ToolStripSeparator";
            this.ToolStripSeparator.Size = new System.Drawing.Size(240, 6);
            // 
            // AboutProgramToolStripMenuItem
            // 
            this.AboutProgramToolStripMenuItem.Image = global::Databases.Properties.Resources.About_program_icon_96_png;
            this.AboutProgramToolStripMenuItem.Name = "AboutProgramToolStripMenuItem";
            this.AboutProgramToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.I)));
            this.AboutProgramToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.AboutProgramToolStripMenuItem.Text = "О программе...";
            this.AboutProgramToolStripMenuItem.Click += new System.EventHandler(this.AboutProgramToolStripMenuItem_Click);
            // 
            // ReferencesToolStripMenuItem
            // 
            this.ReferencesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PremisesToolStripMenuItem,
            this.WorkersToolStripMenuItem,
            this.RequirementsToolStripMenuItem,
            this.ClientsToolStripMenuItem,
            this.запросыToolStripMenuItem});
            this.ReferencesToolStripMenuItem.Name = "ReferencesToolStripMenuItem";
            this.ReferencesToolStripMenuItem.Size = new System.Drawing.Size(117, 24);
            this.ReferencesToolStripMenuItem.Text = "Справочники";
            // 
            // PremisesToolStripMenuItem
            // 
            this.PremisesToolStripMenuItem.Image = global::Databases.Properties.Resources.Premises_icon_96_png;
            this.PremisesToolStripMenuItem.Name = "PremisesToolStripMenuItem";
            this.PremisesToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.B)));
            this.PremisesToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.PremisesToolStripMenuItem.Text = "Помещения";
            this.PremisesToolStripMenuItem.Click += new System.EventHandler(this.PremisesToolStripMenuItem_Click);
            // 
            // WorkersToolStripMenuItem
            // 
            this.WorkersToolStripMenuItem.Image = global::Databases.Properties.Resources.Workers_icon_96_png;
            this.WorkersToolStripMenuItem.Name = "WorkersToolStripMenuItem";
            this.WorkersToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.D)));
            this.WorkersToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.WorkersToolStripMenuItem.Text = "Сотрудники";
            this.WorkersToolStripMenuItem.Click += new System.EventHandler(this.WorkersToolStripButton_Click);
            // 
            // RequirementsToolStripMenuItem
            // 
            this.RequirementsToolStripMenuItem.Image = global::Databases.Properties.Resources.Requirements_icon_96_png;
            this.RequirementsToolStripMenuItem.Name = "RequirementsToolStripMenuItem";
            this.RequirementsToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.E)));
            this.RequirementsToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.RequirementsToolStripMenuItem.Text = "Требования";
            this.RequirementsToolStripMenuItem.Click += new System.EventHandler(this.RequirementsToolStripButton_Click);
            // 
            // ClientsToolStripMenuItem
            // 
            this.ClientsToolStripMenuItem.Image = global::Databases.Properties.Resources.Clients_icon_96_png;
            this.ClientsToolStripMenuItem.Name = "ClientsToolStripMenuItem";
            this.ClientsToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F)));
            this.ClientsToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.ClientsToolStripMenuItem.Text = "Клиенты";
            this.ClientsToolStripMenuItem.Click += new System.EventHandler(this.ClientsToolStripButton_Click);
            // 
            // запросыToolStripMenuItem
            // 
            this.запросыToolStripMenuItem.Name = "запросыToolStripMenuItem";
            this.запросыToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.запросыToolStripMenuItem.Text = "Запросы";
            this.запросыToolStripMenuItem.Click += new System.EventHandler(this.запросыToolStripMenuItem_Click);
            // 
            // ContextMenuStripMain
            // 
            this.ContextMenuStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ContextMenuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FilesContextToolStripMenuItem,
            this.ReferencesContextToolStripMenuItem});
            this.ContextMenuStripMain.Name = "contextMenuStripMain";
            this.ContextMenuStripMain.Size = new System.Drawing.Size(173, 52);
            // 
            // FilesContextToolStripMenuItem
            // 
            this.FilesContextToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ExitContextToolStripMenuItem,
            this.AboutProgramContextToolStripMenuItem});
            this.FilesContextToolStripMenuItem.Name = "FilesContextToolStripMenuItem";
            this.FilesContextToolStripMenuItem.Size = new System.Drawing.Size(172, 24);
            this.FilesContextToolStripMenuItem.Text = "Файл";
            // 
            // ExitContextToolStripMenuItem
            // 
            this.ExitContextToolStripMenuItem.Image = global::Databases.Properties.Resources.Exit_icon_96_png;
            this.ExitContextToolStripMenuItem.Name = "ExitContextToolStripMenuItem";
            this.ExitContextToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.X)));
            this.ExitContextToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.ExitContextToolStripMenuItem.Text = "Выход";
            this.ExitContextToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItem_Click);
            // 
            // AboutProgramContextToolStripMenuItem
            // 
            this.AboutProgramContextToolStripMenuItem.Image = global::Databases.Properties.Resources.About_program_icon_96_png;
            this.AboutProgramContextToolStripMenuItem.Name = "AboutProgramContextToolStripMenuItem";
            this.AboutProgramContextToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.I)));
            this.AboutProgramContextToolStripMenuItem.Size = new System.Drawing.Size(243, 26);
            this.AboutProgramContextToolStripMenuItem.Text = "О программе...";
            this.AboutProgramContextToolStripMenuItem.Click += new System.EventHandler(this.AboutProgramToolStripMenuItem_Click);
            // 
            // ReferencesContextToolStripMenuItem
            // 
            this.ReferencesContextToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PremisesContextToolStripMenuItem,
            this.WorkersContextToolStripMenuItem,
            this.RequirementsContextToolStripMenuItem,
            this.ClientsContextToolStripMenuItem});
            this.ReferencesContextToolStripMenuItem.Name = "ReferencesContextToolStripMenuItem";
            this.ReferencesContextToolStripMenuItem.Size = new System.Drawing.Size(172, 24);
            this.ReferencesContextToolStripMenuItem.Text = "Справочники";
            // 
            // PremisesContextToolStripMenuItem
            // 
            this.PremisesContextToolStripMenuItem.Image = global::Databases.Properties.Resources.Premises_icon_96_png;
            this.PremisesContextToolStripMenuItem.Name = "PremisesContextToolStripMenuItem";
            this.PremisesContextToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.B)));
            this.PremisesContextToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.PremisesContextToolStripMenuItem.Text = "Помещения";
            this.PremisesContextToolStripMenuItem.Click += new System.EventHandler(this.PremisesToolStripMenuItem_Click);
            // 
            // WorkersContextToolStripMenuItem
            // 
            this.WorkersContextToolStripMenuItem.Image = global::Databases.Properties.Resources.Workers_icon_96_png;
            this.WorkersContextToolStripMenuItem.Name = "WorkersContextToolStripMenuItem";
            this.WorkersContextToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.D)));
            this.WorkersContextToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.WorkersContextToolStripMenuItem.Text = "Работники";
            this.WorkersContextToolStripMenuItem.Click += new System.EventHandler(this.WorkersToolStripButton_Click);
            // 
            // RequirementsContextToolStripMenuItem
            // 
            this.RequirementsContextToolStripMenuItem.Image = global::Databases.Properties.Resources.Requirements_icon_96_png;
            this.RequirementsContextToolStripMenuItem.Name = "RequirementsContextToolStripMenuItem";
            this.RequirementsContextToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.E)));
            this.RequirementsContextToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.RequirementsContextToolStripMenuItem.Text = "Требования";
            this.RequirementsContextToolStripMenuItem.Click += new System.EventHandler(this.RequirementsToolStripButton_Click);
            // 
            // ClientsContextToolStripMenuItem
            // 
            this.ClientsContextToolStripMenuItem.Image = global::Databases.Properties.Resources.Clients_icon_96_png;
            this.ClientsContextToolStripMenuItem.Name = "ClientsContextToolStripMenuItem";
            this.ClientsContextToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F)));
            this.ClientsContextToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.ClientsContextToolStripMenuItem.Text = "Клиенты";
            this.ClientsContextToolStripMenuItem.Click += new System.EventHandler(this.ClientsToolStripButton_Click);
            // 
            // ToolStrip
            // 
            this.ToolStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ExitToolStripButton,
            this.AboutProgramToolStripButton,
            this.PremisesToolStripButton,
            this.WorkersToolStripButton,
            this.RequirementsToolStripButton,
            this.ClientsToolStripButton});
            this.ToolStrip.Location = new System.Drawing.Point(0, 28);
            this.ToolStrip.Name = "ToolStrip";
            this.ToolStrip.Size = new System.Drawing.Size(800, 27);
            this.ToolStrip.TabIndex = 2;
            this.ToolStrip.Text = "toolStrip1";
            // 
            // ExitToolStripButton
            // 
            this.ExitToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ExitToolStripButton.Image = global::Databases.Properties.Resources.Exit_icon_96_png;
            this.ExitToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ExitToolStripButton.Name = "ExitToolStripButton";
            this.ExitToolStripButton.Size = new System.Drawing.Size(29, 24);
            this.ExitToolStripButton.Text = "toolStripButton1";
            this.ExitToolStripButton.ToolTipText = "Выход";
            this.ExitToolStripButton.Click += new System.EventHandler(this.ExitToolStripMenuItem_Click);
            // 
            // AboutProgramToolStripButton
            // 
            this.AboutProgramToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.AboutProgramToolStripButton.Image = global::Databases.Properties.Resources.About_program_icon_96_png;
            this.AboutProgramToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.AboutProgramToolStripButton.Name = "AboutProgramToolStripButton";
            this.AboutProgramToolStripButton.Size = new System.Drawing.Size(29, 24);
            this.AboutProgramToolStripButton.Text = "О программе...";
            this.AboutProgramToolStripButton.Click += new System.EventHandler(this.AboutProgramToolStripMenuItem_Click);
            // 
            // PremisesToolStripButton
            // 
            this.PremisesToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.PremisesToolStripButton.Image = global::Databases.Properties.Resources.Premises_icon_96_png;
            this.PremisesToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.PremisesToolStripButton.Name = "PremisesToolStripButton";
            this.PremisesToolStripButton.Size = new System.Drawing.Size(29, 24);
            this.PremisesToolStripButton.Text = "Помещения";
            this.PremisesToolStripButton.Click += new System.EventHandler(this.PremisesToolStripMenuItem_Click);
            // 
            // WorkersToolStripButton
            // 
            this.WorkersToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.WorkersToolStripButton.Image = global::Databases.Properties.Resources.Workers_icon_96_png;
            this.WorkersToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.WorkersToolStripButton.Name = "WorkersToolStripButton";
            this.WorkersToolStripButton.Size = new System.Drawing.Size(29, 24);
            this.WorkersToolStripButton.Text = "Работники";
            this.WorkersToolStripButton.Click += new System.EventHandler(this.WorkersToolStripButton_Click);
            // 
            // RequirementsToolStripButton
            // 
            this.RequirementsToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.RequirementsToolStripButton.Image = global::Databases.Properties.Resources.Requirements_icon_96_png;
            this.RequirementsToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.RequirementsToolStripButton.Name = "RequirementsToolStripButton";
            this.RequirementsToolStripButton.RightToLeftAutoMirrorImage = true;
            this.RequirementsToolStripButton.Size = new System.Drawing.Size(29, 24);
            this.RequirementsToolStripButton.Click += new System.EventHandler(this.RequirementsToolStripButton_Click);
            // 
            // ClientsToolStripButton
            // 
            this.ClientsToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ClientsToolStripButton.Image = global::Databases.Properties.Resources.Clients_icon_96_png;
            this.ClientsToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ClientsToolStripButton.Name = "ClientsToolStripButton";
            this.ClientsToolStripButton.Size = new System.Drawing.Size(29, 24);
            this.ClientsToolStripButton.Click += new System.EventHandler(this.ClientsToolStripButton_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ContextMenuStrip = this.ContextMenuStripMain;
            this.Controls.Add(this.ToolStrip);
            this.Controls.Add(this.MenuStripMain);
            this.DataBindings.Add(new System.Windows.Forms.Binding("Location", global::Databases.Properties.Settings.Default, "FormPos", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = global::Databases.Properties.Settings.Default.FormPos;
            this.MainMenuStrip = this.MenuStripMain;
            this.Name = "FormMain";
            this.Text = "Программа для продажи недвижимости";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormMain_FormClosed);
            this.MenuStripMain.ResumeLayout(false);
            this.MenuStripMain.PerformLayout();
            this.ContextMenuStripMain.ResumeLayout(false);
            this.ToolStrip.ResumeLayout(false);
            this.ToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip MenuStripMain;
        private System.Windows.Forms.ToolStripMenuItem FileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ExitToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator ToolStripSeparator;
        private System.Windows.Forms.ToolStripMenuItem AboutProgramToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ReferencesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem PremisesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem WorkersToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip ContextMenuStripMain;
        private System.Windows.Forms.ToolStripMenuItem FilesContextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ExitContextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AboutProgramContextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ReferencesContextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem PremisesContextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem WorkersContextToolStripMenuItem;
        private System.Windows.Forms.ToolStrip ToolStrip;
        private System.Windows.Forms.ToolStripButton ExitToolStripButton;
        private System.Windows.Forms.ToolStripButton AboutProgramToolStripButton;
        private System.Windows.Forms.ToolStripButton PremisesToolStripButton;
        private System.Windows.Forms.ToolStripButton WorkersToolStripButton;
        private System.Windows.Forms.ToolStripMenuItem RequirementsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ClientsToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton RequirementsToolStripButton;
        private System.Windows.Forms.ToolStripButton ClientsToolStripButton;
        private System.Windows.Forms.ToolStripMenuItem RequirementsContextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ClientsContextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem запросыToolStripMenuItem;
    }
}

