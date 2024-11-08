namespace Databases
{
    partial class FormPremisesList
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
            System.Windows.Forms.Label владелецLabel;
            System.Windows.Forms.Label iD_владельцаLabel;
            System.Windows.Forms.Label наличие_балконаLabel;
            System.Windows.Forms.Label количество_комнатLabel;
            System.Windows.Forms.Label iD_помещенияLabel;
            System.Windows.Forms.Label площадьLabel;
            System.Windows.Forms.Label этажLabel;
            System.Windows.Forms.Label районLabel1;
            System.Windows.Forms.Label фотоLabel;
            System.Windows.Forms.Label адресLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPremisesList));
            this.realEstateSaleDataSet = new Databases.realEstateSaleDataSet();
            this.помещенияBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.помещенияTableAdapter = new Databases.realEstateSaleDataSetTableAdapters.ПомещенияTableAdapter();
            this.tableAdapterManager = new Databases.realEstateSaleDataSetTableAdapters.TableAdapterManager();
            this.помещенияBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.openFileDialogPhoto = new System.Windows.Forms.OpenFileDialog();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.районComboBox = new System.Windows.Forms.ComboBox();
            this.адресTextBox = new System.Windows.Forms.TextBox();
            this.buttonOpenPhoto = new System.Windows.Forms.Button();
            this.buttonOwner = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.iD_владельцаTextBox = new System.Windows.Forms.TextBox();
            this.наличие_балконаCheckBox = new System.Windows.Forms.CheckBox();
            this.владелецLabel1 = new System.Windows.Forms.Label();
            this.количество_комнатTextBox = new System.Windows.Forms.TextBox();
            this.площадьTextBox = new System.Windows.Forms.TextBox();
            this.iD_помещенияTextBox = new System.Windows.Forms.TextBox();
            this.этажTextBox = new System.Windows.Forms.TextBox();
            this.PhotoPictureBox = new System.Windows.Forms.PictureBox();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.помещенияBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            владелецLabel = new System.Windows.Forms.Label();
            iD_владельцаLabel = new System.Windows.Forms.Label();
            наличие_балконаLabel = new System.Windows.Forms.Label();
            количество_комнатLabel = new System.Windows.Forms.Label();
            iD_помещенияLabel = new System.Windows.Forms.Label();
            площадьLabel = new System.Windows.Forms.Label();
            этажLabel = new System.Windows.Forms.Label();
            районLabel1 = new System.Windows.Forms.Label();
            фотоLabel = new System.Windows.Forms.Label();
            адресLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.realEstateSaleDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.помещенияBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.помещенияBindingNavigator)).BeginInit();
            this.помещенияBindingNavigator.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PhotoPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // владелецLabel
            // 
            владелецLabel.AutoSize = true;
            владелецLabel.Location = new System.Drawing.Point(6, 88);
            владелецLabel.Name = "владелецLabel";
            владелецLabel.Size = new System.Drawing.Size(75, 16);
            владелецLabel.TabIndex = 23;
            владелецLabel.Text = "Владелец:";
            // 
            // iD_владельцаLabel
            // 
            iD_владельцаLabel.AutoSize = true;
            iD_владельцаLabel.Location = new System.Drawing.Point(6, 62);
            iD_владельцаLabel.Name = "iD_владельцаLabel";
            iD_владельцаLabel.Size = new System.Drawing.Size(97, 16);
            iD_владельцаLabel.TabIndex = 17;
            iD_владельцаLabel.Text = "ID владельца:";
            // 
            // наличие_балконаLabel
            // 
            наличие_балконаLabel.AutoSize = true;
            наличие_балконаLabel.Location = new System.Drawing.Point(6, 201);
            наличие_балконаLabel.Name = "наличие_балконаLabel";
            наличие_балконаLabel.Size = new System.Drawing.Size(126, 16);
            наличие_балконаLabel.TabIndex = 13;
            наличие_балконаLabel.Text = "Наличие балкона:";
            // 
            // количество_комнатLabel
            // 
            количество_комнатLabel.AutoSize = true;
            количество_комнатLabel.Location = new System.Drawing.Point(6, 175);
            количество_комнатLabel.Name = "количество_комнатLabel";
            количество_комнатLabel.Size = new System.Drawing.Size(138, 16);
            количество_комнатLabel.TabIndex = 11;
            количество_комнатLabel.Text = "Количество комнат:";
            // 
            // iD_помещенияLabel
            // 
            iD_помещенияLabel.AutoSize = true;
            iD_помещенияLabel.Location = new System.Drawing.Point(6, 32);
            iD_помещенияLabel.Name = "iD_помещенияLabel";
            iD_помещенияLabel.Size = new System.Drawing.Size(99, 16);
            iD_помещенияLabel.TabIndex = 1;
            iD_помещенияLabel.Text = "ID помещения:";
            // 
            // площадьLabel
            // 
            площадьLabel.AutoSize = true;
            площадьLabel.Location = new System.Drawing.Point(6, 145);
            площадьLabel.Name = "площадьLabel";
            площадьLabel.Size = new System.Drawing.Size(68, 16);
            площадьLabel.TabIndex = 9;
            площадьLabel.Text = "Площадь:";
            // 
            // этажLabel
            // 
            этажLabel.AutoSize = true;
            этажLabel.Location = new System.Drawing.Point(6, 117);
            этажLabel.Name = "этажLabel";
            этажLabel.Size = new System.Drawing.Size(44, 16);
            этажLabel.TabIndex = 7;
            этажLabel.Text = "Этаж:";
            // 
            // районLabel1
            // 
            районLabel1.AutoSize = true;
            районLabel1.Location = new System.Drawing.Point(6, 151);
            районLabel1.Name = "районLabel1";
            районLabel1.Size = new System.Drawing.Size(51, 16);
            районLabel1.TabIndex = 25;
            районLabel1.Text = "Район:";
            // 
            // фотоLabel
            // 
            фотоLabel.AutoSize = true;
            фотоLabel.Location = new System.Drawing.Point(6, 181);
            фотоLabel.Name = "фотоLabel";
            фотоLabel.Size = new System.Drawing.Size(44, 16);
            фотоLabel.TabIndex = 15;
            фотоLabel.Text = "Фото:";
            // 
            // адресLabel
            // 
            адресLabel.AutoSize = true;
            адресLabel.Location = new System.Drawing.Point(6, 120);
            адресLabel.Name = "адресLabel";
            адресLabel.Size = new System.Drawing.Size(50, 16);
            адресLabel.TabIndex = 3;
            адресLabel.Text = "Адрес:";
            // 
            // realEstateSaleDataSet
            // 
            this.realEstateSaleDataSet.DataSetName = "realEstateSaleDataSet";
            this.realEstateSaleDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // помещенияBindingSource
            // 
            this.помещенияBindingSource.DataMember = "Помещения";
            this.помещенияBindingSource.DataSource = this.realEstateSaleDataSet;
            // 
            // помещенияTableAdapter
            // 
            this.помещенияTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = Databases.realEstateSaleDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.КлиентыTableAdapter = null;
            this.tableAdapterManager.ПомещенияTableAdapter = this.помещенияTableAdapter;
            this.tableAdapterManager.ПродажиTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            this.tableAdapterManager.ТребованияTableAdapter = null;
            // 
            // помещенияBindingNavigator
            // 
            this.помещенияBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.помещенияBindingNavigator.BindingSource = this.помещенияBindingSource;
            this.помещенияBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.помещенияBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.помещенияBindingNavigator.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.помещенияBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.помещенияBindingNavigatorSaveItem});
            this.помещенияBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.помещенияBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.помещенияBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.помещенияBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.помещенияBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.помещенияBindingNavigator.Name = "помещенияBindingNavigator";
            this.помещенияBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.помещенияBindingNavigator.Size = new System.Drawing.Size(1014, 27);
            this.помещенияBindingNavigator.TabIndex = 0;
            this.помещенияBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(55, 24);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 27);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 27);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // openFileDialogPhoto
            // 
            this.openFileDialogPhoto.FileName = "openFileDialog1";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 27);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 629F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1014, 629);
            this.tableLayoutPanel1.TabIndex = 29;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(районLabel1);
            this.groupBox2.Controls.Add(this.PhotoPictureBox);
            this.groupBox2.Controls.Add(фотоLabel);
            this.groupBox2.Controls.Add(this.районComboBox);
            this.groupBox2.Controls.Add(this.адресTextBox);
            this.groupBox2.Controls.Add(this.buttonOpenPhoto);
            this.groupBox2.Controls.Add(адресLabel);
            this.groupBox2.Controls.Add(this.buttonOwner);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(510, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(501, 623);
            this.groupBox2.TabIndex = 29;
            this.groupBox2.TabStop = false;
            // 
            // районComboBox
            // 
            this.районComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.районComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.помещенияBindingSource, "Район", true));
            this.районComboBox.FormattingEnabled = true;
            this.районComboBox.Items.AddRange(new object[] {
            "Кировский",
            "Советский",
            "Ленинский",
            "Октябрьский"});
            this.районComboBox.Location = new System.Drawing.Point(63, 146);
            this.районComboBox.Name = "районComboBox";
            this.районComboBox.Size = new System.Drawing.Size(232, 24);
            this.районComboBox.TabIndex = 26;
            // 
            // адресTextBox
            // 
            this.адресTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.адресTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.помещенияBindingSource, "Адрес", true));
            this.адресTextBox.Location = new System.Drawing.Point(62, 117);
            this.адресTextBox.Name = "адресTextBox";
            this.адресTextBox.Size = new System.Drawing.Size(261, 22);
            this.адресTextBox.TabIndex = 4;
            // 
            // buttonOpenPhoto
            // 
            this.buttonOpenPhoto.Location = new System.Drawing.Point(62, 178);
            this.buttonOpenPhoto.Name = "buttonOpenPhoto";
            this.buttonOpenPhoto.Size = new System.Drawing.Size(152, 23);
            this.buttonOpenPhoto.TabIndex = 25;
            this.buttonOpenPhoto.Text = "Открыть фото";
            this.buttonOpenPhoto.UseVisualStyleBackColor = true;
            this.buttonOpenPhoto.Click += new System.EventHandler(this.buttonOpenPhoto_Click);
            // 
            // buttonOwner
            // 
            this.buttonOwner.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonOwner.Location = new System.Drawing.Point(6, 85);
            this.buttonOwner.Name = "buttonOwner";
            this.buttonOwner.Size = new System.Drawing.Size(106, 23);
            this.buttonOwner.TabIndex = 22;
            this.buttonOwner.Text = "Владелец";
            this.buttonOwner.UseVisualStyleBackColor = true;
            this.buttonOwner.Click += new System.EventHandler(this.buttonOwner_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(владелецLabel);
            this.groupBox1.Controls.Add(this.iD_владельцаTextBox);
            this.groupBox1.Controls.Add(iD_владельцаLabel);
            this.groupBox1.Controls.Add(this.наличие_балконаCheckBox);
            this.groupBox1.Controls.Add(наличие_балконаLabel);
            this.groupBox1.Controls.Add(this.владелецLabel1);
            this.groupBox1.Controls.Add(this.количество_комнатTextBox);
            this.groupBox1.Controls.Add(количество_комнатLabel);
            this.groupBox1.Controls.Add(iD_помещенияLabel);
            this.groupBox1.Controls.Add(this.площадьTextBox);
            this.groupBox1.Controls.Add(this.iD_помещенияTextBox);
            this.groupBox1.Controls.Add(площадьLabel);
            this.groupBox1.Controls.Add(this.этажTextBox);
            this.groupBox1.Controls.Add(этажLabel);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(501, 623);
            this.groupBox1.TabIndex = 28;
            this.groupBox1.TabStop = false;
            // 
            // iD_владельцаTextBox
            // 
            this.iD_владельцаTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.iD_владельцаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.помещенияBindingSource, "ID владельца", true));
            this.iD_владельцаTextBox.Location = new System.Drawing.Point(150, 57);
            this.iD_владельцаTextBox.Name = "iD_владельцаTextBox";
            this.iD_владельцаTextBox.Size = new System.Drawing.Size(189, 22);
            this.iD_владельцаTextBox.TabIndex = 18;
            // 
            // наличие_балконаCheckBox
            // 
            this.наличие_балконаCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("CheckState", this.помещенияBindingSource, "Наличие балкона", true));
            this.наличие_балконаCheckBox.Location = new System.Drawing.Point(150, 201);
            this.наличие_балконаCheckBox.Name = "наличие_балконаCheckBox";
            this.наличие_балконаCheckBox.Size = new System.Drawing.Size(104, 24);
            this.наличие_балконаCheckBox.TabIndex = 14;
            this.наличие_балконаCheckBox.UseVisualStyleBackColor = true;
            // 
            // владелецLabel1
            // 
            this.владелецLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.владелецLabel1.Location = new System.Drawing.Point(147, 88);
            this.владелецLabel1.Name = "владелецLabel1";
            this.владелецLabel1.Size = new System.Drawing.Size(333, 23);
            this.владелецLabel1.TabIndex = 24;
            this.владелецLabel1.Text = "label1";
            // 
            // количество_комнатTextBox
            // 
            this.количество_комнатTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.количество_комнатTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.помещенияBindingSource, "Количество комнат", true));
            this.количество_комнатTextBox.Location = new System.Drawing.Point(150, 170);
            this.количество_комнатTextBox.Name = "количество_комнатTextBox";
            this.количество_комнатTextBox.Size = new System.Drawing.Size(183, 22);
            this.количество_комнатTextBox.TabIndex = 12;
            // 
            // площадьTextBox
            // 
            this.площадьTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.площадьTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.помещенияBindingSource, "Площадь", true));
            this.площадьTextBox.Location = new System.Drawing.Point(150, 142);
            this.площадьTextBox.Name = "площадьTextBox";
            this.площадьTextBox.Size = new System.Drawing.Size(183, 22);
            this.площадьTextBox.TabIndex = 10;
            // 
            // iD_помещенияTextBox
            // 
            this.iD_помещенияTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.iD_помещенияTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.помещенияBindingSource, "ID помещения", true));
            this.iD_помещенияTextBox.Location = new System.Drawing.Point(150, 29);
            this.iD_помещенияTextBox.Name = "iD_помещенияTextBox";
            this.iD_помещенияTextBox.Size = new System.Drawing.Size(189, 22);
            this.iD_помещенияTextBox.TabIndex = 2;
            // 
            // этажTextBox
            // 
            this.этажTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.этажTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.помещенияBindingSource, "Этаж", true));
            this.этажTextBox.Location = new System.Drawing.Point(150, 114);
            this.этажTextBox.Name = "этажTextBox";
            this.этажTextBox.Size = new System.Drawing.Size(183, 22);
            this.этажTextBox.TabIndex = 8;
            // 
            // PhotoPictureBox
            // 
            this.PhotoPictureBox.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.помещенияBindingSource, "Фото", true));
            this.PhotoPictureBox.Location = new System.Drawing.Point(9, 207);
            this.PhotoPictureBox.Name = "PhotoPictureBox";
            this.PhotoPictureBox.Size = new System.Drawing.Size(286, 181);
            this.PhotoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PhotoPictureBox.TabIndex = 16;
            this.PhotoPictureBox.TabStop = false;
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // помещенияBindingNavigatorSaveItem
            // 
            this.помещенияBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.помещенияBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("помещенияBindingNavigatorSaveItem.Image")));
            this.помещенияBindingNavigatorSaveItem.Name = "помещенияBindingNavigatorSaveItem";
            this.помещенияBindingNavigatorSaveItem.Size = new System.Drawing.Size(29, 24);
            this.помещенияBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.помещенияBindingNavigatorSaveItem.Click += new System.EventHandler(this.помещенияBindingNavigatorSaveItem_Click);
            // 
            // FormPremisesList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1014, 656);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.помещенияBindingNavigator);
            this.Name = "FormPremisesList";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FormPremisesList_Load);
            this.Shown += new System.EventHandler(this.FormPremisesList_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.realEstateSaleDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.помещенияBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.помещенияBindingNavigator)).EndInit();
            this.помещенияBindingNavigator.ResumeLayout(false);
            this.помещенияBindingNavigator.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PhotoPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private realEstateSaleDataSet realEstateSaleDataSet;
        private System.Windows.Forms.BindingSource помещенияBindingSource;
        private realEstateSaleDataSetTableAdapters.ПомещенияTableAdapter помещенияTableAdapter;
        private realEstateSaleDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator помещенияBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton помещенияBindingNavigatorSaveItem;
        private System.Windows.Forms.OpenFileDialog openFileDialogPhoto;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.PictureBox PhotoPictureBox;
        private System.Windows.Forms.ComboBox районComboBox;
        private System.Windows.Forms.TextBox адресTextBox;
        private System.Windows.Forms.Button buttonOpenPhoto;
        private System.Windows.Forms.Button buttonOwner;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox iD_владельцаTextBox;
        private System.Windows.Forms.CheckBox наличие_балконаCheckBox;
        private System.Windows.Forms.Label владелецLabel1;
        private System.Windows.Forms.TextBox количество_комнатTextBox;
        private System.Windows.Forms.TextBox площадьTextBox;
        private System.Windows.Forms.TextBox iD_помещенияTextBox;
        private System.Windows.Forms.TextBox этажTextBox;
    }
}