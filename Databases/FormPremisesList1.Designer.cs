namespace Databases
{
    partial class FormPremisesList1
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
            System.Windows.Forms.Label iD_помещенияLabel;
            System.Windows.Forms.Label адресLabel;
            System.Windows.Forms.Label этажLabel;
            System.Windows.Forms.Label площадьLabel;
            System.Windows.Forms.Label количество_комнатLabel;
            System.Windows.Forms.Label наличие_балконаLabel;
            System.Windows.Forms.Label iD_владельцаLabel;
            System.Windows.Forms.Label фотоLabel;
            System.Windows.Forms.Label районLabel1;
            System.Windows.Forms.Label владелецLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPremisesList1));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.владелецLabel1 = new System.Windows.Forms.Label();
            this.premisesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.realEststeDaleDataSet = new Databases.realEststeDaleDataSet();
            this.buttonOwner = new System.Windows.Forms.Button();
            this.buttonOpenPhoto = new System.Windows.Forms.Button();
            this.районComboBox = new System.Windows.Forms.ComboBox();
            this.PhotoPictureBox1 = new System.Windows.Forms.PictureBox();
            this.iD_помещенияTextBox = new System.Windows.Forms.TextBox();
            this.адресTextBox = new System.Windows.Forms.TextBox();
            this.этажTextBox = new System.Windows.Forms.TextBox();
            this.площадьTextBox = new System.Windows.Forms.TextBox();
            this.количество_комнатTextBox = new System.Windows.Forms.TextBox();
            this.наличие_балконаCheckBox = new System.Windows.Forms.CheckBox();
            this.iD_владельцаTextBox = new System.Windows.Forms.TextBox();
            this.premisesBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.premisesBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.openFileDialogPhoto1 = new System.Windows.Forms.OpenFileDialog();
            this.клиентыBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.помещенияTableAdapter = new Databases.realEststeDaleDataSetTableAdapters.ПомещенияTableAdapter();
            this.tableAdapterManager = new Databases.realEststeDaleDataSetTableAdapters.TableAdapterManager();
            this.клиентыTableAdapter = new Databases.realEststeDaleDataSetTableAdapters.КлиентыTableAdapter();
            this.realEstateSaleDataSet = new Databases.realEstateSaleDataSet();
            this.помещенияBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.помещенияTableAdapter1 = new Databases.realEstateSaleDataSetTableAdapters.ПомещенияTableAdapter();
            this.tableAdapterManager1 = new Databases.realEstateSaleDataSetTableAdapters.TableAdapterManager();
            iD_помещенияLabel = new System.Windows.Forms.Label();
            адресLabel = new System.Windows.Forms.Label();
            этажLabel = new System.Windows.Forms.Label();
            площадьLabel = new System.Windows.Forms.Label();
            количество_комнатLabel = new System.Windows.Forms.Label();
            наличие_балконаLabel = new System.Windows.Forms.Label();
            iD_владельцаLabel = new System.Windows.Forms.Label();
            фотоLabel = new System.Windows.Forms.Label();
            районLabel1 = new System.Windows.Forms.Label();
            владелецLabel = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.premisesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.realEststeDaleDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PhotoPictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.premisesBindingNavigator)).BeginInit();
            this.premisesBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.клиентыBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.realEstateSaleDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.помещенияBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // iD_помещенияLabel
            // 
            iD_помещенияLabel.AutoSize = true;
            iD_помещенияLabel.Location = new System.Drawing.Point(12, 50);
            iD_помещенияLabel.Name = "iD_помещенияLabel";
            iD_помещенияLabel.Size = new System.Drawing.Size(99, 16);
            iD_помещенияLabel.TabIndex = 0;
            iD_помещенияLabel.Text = "ID помещения:";
            // 
            // адресLabel
            // 
            адресLabel.AutoSize = true;
            адресLabel.Location = new System.Drawing.Point(377, 144);
            адресLabel.Name = "адресLabel";
            адресLabel.Size = new System.Drawing.Size(50, 16);
            адресLabel.TabIndex = 2;
            адресLabel.Text = "Адрес:";
            // 
            // этажLabel
            // 
            этажLabel.AutoSize = true;
            этажLabel.Location = new System.Drawing.Point(12, 141);
            этажLabel.Name = "этажLabel";
            этажLabel.Size = new System.Drawing.Size(44, 16);
            этажLabel.TabIndex = 6;
            этажLabel.Text = "Этаж:";
            // 
            // площадьLabel
            // 
            площадьLabel.AutoSize = true;
            площадьLabel.Location = new System.Drawing.Point(12, 170);
            площадьLabel.Name = "площадьLabel";
            площадьLabel.Size = new System.Drawing.Size(68, 16);
            площадьLabel.TabIndex = 8;
            площадьLabel.Text = "Площадь:";
            // 
            // количество_комнатLabel
            // 
            количество_комнатLabel.AutoSize = true;
            количество_комнатLabel.Location = new System.Drawing.Point(12, 198);
            количество_комнатLabel.Name = "количество_комнатLabel";
            количество_комнатLabel.Size = new System.Drawing.Size(138, 16);
            количество_комнатLabel.TabIndex = 10;
            количество_комнатLabel.Text = "Количество комнат:";
            // 
            // наличие_балконаLabel
            // 
            наличие_балконаLabel.AutoSize = true;
            наличие_балконаLabel.Location = new System.Drawing.Point(12, 228);
            наличие_балконаLabel.Name = "наличие_балконаLabel";
            наличие_балконаLabel.Size = new System.Drawing.Size(126, 16);
            наличие_балконаLabel.TabIndex = 12;
            наличие_балконаLabel.Text = "Наличие балкона:";
            // 
            // iD_владельцаLabel
            // 
            iD_владельцаLabel.AutoSize = true;
            iD_владельцаLabel.Location = new System.Drawing.Point(12, 81);
            iD_владельцаLabel.Name = "iD_владельцаLabel";
            iD_владельцаLabel.Size = new System.Drawing.Size(97, 16);
            iD_владельцаLabel.TabIndex = 14;
            iD_владельцаLabel.Text = "ID владельца:";
            // 
            // фотоLabel
            // 
            фотоLabel.AutoSize = true;
            фотоLabel.Location = new System.Drawing.Point(377, 207);
            фотоLabel.Name = "фотоLabel";
            фотоLabel.Size = new System.Drawing.Size(44, 16);
            фотоLabel.TabIndex = 16;
            фотоLabel.Text = "Фото:";
            // 
            // районLabel1
            // 
            районLabel1.AutoSize = true;
            районLabel1.Location = new System.Drawing.Point(377, 175);
            районLabel1.Name = "районLabel1";
            районLabel1.Size = new System.Drawing.Size(51, 16);
            районLabel1.TabIndex = 18;
            районLabel1.Text = "Район:";
            // 
            // владелецLabel
            // 
            владелецLabel.AutoSize = true;
            владелецLabel.Location = new System.Drawing.Point(12, 111);
            владелецLabel.Name = "владелецLabel";
            владелецLabel.Size = new System.Drawing.Size(75, 16);
            владелецLabel.TabIndex = 21;
            владелецLabel.Text = "Владелец:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(владелецLabel);
            this.groupBox1.Controls.Add(this.владелецLabel1);
            this.groupBox1.Controls.Add(this.buttonOwner);
            this.groupBox1.Controls.Add(this.buttonOpenPhoto);
            this.groupBox1.Controls.Add(районLabel1);
            this.groupBox1.Controls.Add(this.районComboBox);
            this.groupBox1.Controls.Add(фотоLabel);
            this.groupBox1.Controls.Add(this.PhotoPictureBox1);
            this.groupBox1.Controls.Add(iD_помещенияLabel);
            this.groupBox1.Controls.Add(this.iD_помещенияTextBox);
            this.groupBox1.Controls.Add(адресLabel);
            this.groupBox1.Controls.Add(this.адресTextBox);
            this.groupBox1.Controls.Add(этажLabel);
            this.groupBox1.Controls.Add(this.этажTextBox);
            this.groupBox1.Controls.Add(площадьLabel);
            this.groupBox1.Controls.Add(this.площадьTextBox);
            this.groupBox1.Controls.Add(количество_комнатLabel);
            this.groupBox1.Controls.Add(this.количество_комнатTextBox);
            this.groupBox1.Controls.Add(наличие_балконаLabel);
            this.groupBox1.Controls.Add(this.наличие_балконаCheckBox);
            this.groupBox1.Controls.Add(iD_владельцаLabel);
            this.groupBox1.Controls.Add(this.iD_владельцаTextBox);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(940, 735);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            // 
            // владелецLabel1
            // 
            this.владелецLabel1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.premisesBindingSource, "Владелец", true));
            this.владелецLabel1.Location = new System.Drawing.Point(153, 111);
            this.владелецLabel1.Name = "владелецLabel1";
            this.владелецLabel1.Size = new System.Drawing.Size(333, 23);
            this.владелецLabel1.TabIndex = 22;
            this.владелецLabel1.Text = "label1";
            // 
            // premisesBindingSource
            // 
            this.premisesBindingSource.DataMember = "Помещения";
            this.premisesBindingSource.DataSource = this.realEststeDaleDataSet;
            // 
            // realEststeDaleDataSet
            // 
            this.realEststeDaleDataSet.DataSetName = "realEststeDaleDataSet";
            this.realEststeDaleDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // buttonOwner
            // 
            this.buttonOwner.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonOwner.Location = new System.Drawing.Point(380, 78);
            this.buttonOwner.Name = "buttonOwner";
            this.buttonOwner.Size = new System.Drawing.Size(106, 23);
            this.buttonOwner.TabIndex = 21;
            this.buttonOwner.Text = "Владелец";
            this.buttonOwner.UseVisualStyleBackColor = true;
            this.buttonOwner.Click += new System.EventHandler(this.buttonOwner_Click);
            // 
            // buttonOpenPhoto
            // 
            this.buttonOpenPhoto.Location = new System.Drawing.Point(427, 206);
            this.buttonOpenPhoto.Name = "buttonOpenPhoto";
            this.buttonOpenPhoto.Size = new System.Drawing.Size(152, 23);
            this.buttonOpenPhoto.TabIndex = 20;
            this.buttonOpenPhoto.Text = "Открыть фото";
            this.buttonOpenPhoto.UseVisualStyleBackColor = true;
            this.buttonOpenPhoto.Click += new System.EventHandler(this.buttonOpenPhoto_Click);
            // 
            // районComboBox
            // 
            this.районComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.premisesBindingSource, "Район", true));
            this.районComboBox.FormattingEnabled = true;
            this.районComboBox.Items.AddRange(new object[] {
            "Кировский",
            "Ленинский",
            "Советский",
            "Октябрьский"});
            this.районComboBox.Location = new System.Drawing.Point(434, 172);
            this.районComboBox.Name = "районComboBox";
            this.районComboBox.Size = new System.Drawing.Size(191, 24);
            this.районComboBox.TabIndex = 19;
            // 
            // PhotoPictureBox1
            // 
            this.PhotoPictureBox1.DataBindings.Add(new System.Windows.Forms.Binding("Image", this.premisesBindingSource, "Фото", true));
            this.PhotoPictureBox1.Location = new System.Drawing.Point(380, 235);
            this.PhotoPictureBox1.Name = "PhotoPictureBox1";
            this.PhotoPictureBox1.Size = new System.Drawing.Size(233, 151);
            this.PhotoPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PhotoPictureBox1.TabIndex = 17;
            this.PhotoPictureBox1.TabStop = false;
            // 
            // iD_помещенияTextBox
            // 
            this.iD_помещенияTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.premisesBindingSource, "ID помещения", true));
            this.iD_помещенияTextBox.Location = new System.Drawing.Point(156, 47);
            this.iD_помещенияTextBox.Name = "iD_помещенияTextBox";
            this.iD_помещенияTextBox.Size = new System.Drawing.Size(190, 22);
            this.iD_помещенияTextBox.TabIndex = 1;
            // 
            // адресTextBox
            // 
            this.адресTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.premisesBindingSource, "Адрес", true));
            this.адресTextBox.Location = new System.Drawing.Point(434, 141);
            this.адресTextBox.Name = "адресTextBox";
            this.адресTextBox.Size = new System.Drawing.Size(265, 22);
            this.адресTextBox.TabIndex = 3;
            // 
            // этажTextBox
            // 
            this.этажTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.premisesBindingSource, "Этаж", true));
            this.этажTextBox.Location = new System.Drawing.Point(156, 139);
            this.этажTextBox.Name = "этажTextBox";
            this.этажTextBox.Size = new System.Drawing.Size(190, 22);
            this.этажTextBox.TabIndex = 7;
            // 
            // площадьTextBox
            // 
            this.площадьTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.premisesBindingSource, "Площадь", true));
            this.площадьTextBox.Location = new System.Drawing.Point(156, 167);
            this.площадьTextBox.Name = "площадьTextBox";
            this.площадьTextBox.Size = new System.Drawing.Size(190, 22);
            this.площадьTextBox.TabIndex = 9;
            // 
            // количество_комнатTextBox
            // 
            this.количество_комнатTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.premisesBindingSource, "Количество комнат", true));
            this.количество_комнатTextBox.Location = new System.Drawing.Point(156, 195);
            this.количество_комнатTextBox.Name = "количество_комнатTextBox";
            this.количество_комнатTextBox.Size = new System.Drawing.Size(190, 22);
            this.количество_комнатTextBox.TabIndex = 11;
            // 
            // наличие_балконаCheckBox
            // 
            this.наличие_балконаCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("CheckState", this.premisesBindingSource, "Наличие балкона", true));
            this.наличие_балконаCheckBox.Location = new System.Drawing.Point(156, 223);
            this.наличие_балконаCheckBox.Name = "наличие_балконаCheckBox";
            this.наличие_балконаCheckBox.Size = new System.Drawing.Size(104, 24);
            this.наличие_балконаCheckBox.TabIndex = 13;
            this.наличие_балконаCheckBox.UseVisualStyleBackColor = true;
            // 
            // iD_владельцаTextBox
            // 
            this.iD_владельцаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.premisesBindingSource, "ID владельца", true));
            this.iD_владельцаTextBox.Location = new System.Drawing.Point(156, 78);
            this.iD_владельцаTextBox.Name = "iD_владельцаTextBox";
            this.iD_владельцаTextBox.Size = new System.Drawing.Size(190, 22);
            this.iD_владельцаTextBox.TabIndex = 15;
            // 
            // premisesBindingNavigator
            // 
            this.premisesBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.premisesBindingNavigator.BindingSource = this.premisesBindingSource;
            this.premisesBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.premisesBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.premisesBindingNavigator.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.premisesBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.premisesBindingNavigatorSaveItem});
            this.premisesBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.premisesBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.premisesBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.premisesBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.premisesBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.premisesBindingNavigator.Name = "premisesBindingNavigator";
            this.premisesBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.premisesBindingNavigator.Size = new System.Drawing.Size(940, 27);
            this.premisesBindingNavigator.TabIndex = 18;
            this.premisesBindingNavigator.Text = "bindingNavigator1";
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
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(55, 24);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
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
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // premisesBindingNavigatorSaveItem
            // 
            this.premisesBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.premisesBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("premisesBindingNavigatorSaveItem.Image")));
            this.premisesBindingNavigatorSaveItem.Name = "premisesBindingNavigatorSaveItem";
            this.premisesBindingNavigatorSaveItem.Size = new System.Drawing.Size(29, 24);
            this.premisesBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.premisesBindingNavigatorSaveItem.Click += new System.EventHandler(this.premisesBindingNavigatorSaveItem_Click_1);
            // 
            // openFileDialogPhoto1
            // 
            this.openFileDialogPhoto1.FileName = "openFileDialog1";
            // 
            // клиентыBindingSource
            // 
            this.клиентыBindingSource.DataMember = "Клиенты";
            this.клиентыBindingSource.DataSource = this.realEststeDaleDataSet;
            // 
            // помещенияTableAdapter
            // 
            this.помещенияTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = Databases.realEststeDaleDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.КлиентыTableAdapter = null;
            this.tableAdapterManager.ПерсоналTableAdapter = null;
            this.tableAdapterManager.ПомещенияTableAdapter = this.помещенияTableAdapter;
            this.tableAdapterManager.ПродажиTableAdapter = null;
            this.tableAdapterManager.ТребованияTableAdapter = null;
            // 
            // клиентыTableAdapter
            // 
            this.клиентыTableAdapter.ClearBeforeFill = true;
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
            // помещенияTableAdapter1
            // 
            this.помещенияTableAdapter1.ClearBeforeFill = true;
            // 
            // tableAdapterManager1
            // 
            this.tableAdapterManager1.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager1.UpdateOrder = Databases.realEstateSaleDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager1.КлиентыTableAdapter = null;
            this.tableAdapterManager1.ПомещенияTableAdapter = this.помещенияTableAdapter1;
            this.tableAdapterManager1.ПродажиTableAdapter = null;
            this.tableAdapterManager1.СотрудникиTableAdapter = null;
            this.tableAdapterManager1.ТребованияTableAdapter = null;
            // 
            // FormPremisesList1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 735);
            this.Controls.Add(this.premisesBindingNavigator);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormPremisesList1";
            this.Text = "Помещения";
            this.Load += new System.EventHandler(this.FormPremisesList1_Load);
            this.Shown += new System.EventHandler(this.FormPremisesList_Shown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.premisesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.realEststeDaleDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PhotoPictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.premisesBindingNavigator)).EndInit();
            this.premisesBindingNavigator.ResumeLayout(false);
            this.premisesBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.клиентыBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.realEstateSaleDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.помещенияBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private realEststeDaleDataSet realEststeDaleDataSet;
        private System.Windows.Forms.BindingSource premisesBindingSource;
        private realEststeDaleDataSetTableAdapters.ПомещенияTableAdapter помещенияTableAdapter;
        private realEststeDaleDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator premisesBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton premisesBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox iD_помещенияTextBox;
        private System.Windows.Forms.TextBox адресTextBox;
        private System.Windows.Forms.TextBox этажTextBox;
        private System.Windows.Forms.TextBox площадьTextBox;
        private System.Windows.Forms.TextBox количество_комнатTextBox;
        private System.Windows.Forms.CheckBox наличие_балконаCheckBox;
        private System.Windows.Forms.TextBox iD_владельцаTextBox;
        private System.Windows.Forms.ComboBox районComboBox;
        private System.Windows.Forms.PictureBox PhotoPictureBox1;
        private System.Windows.Forms.Button buttonOpenPhoto;
        private System.Windows.Forms.OpenFileDialog openFileDialogPhoto1;
        private System.Windows.Forms.Button buttonOwner;
        private System.Windows.Forms.BindingSource клиентыBindingSource;
        private realEststeDaleDataSetTableAdapters.КлиентыTableAdapter клиентыTableAdapter;
        private System.Windows.Forms.Label владелецLabel1;
        private realEstateSaleDataSet realEstateSaleDataSet;
        private System.Windows.Forms.BindingSource помещенияBindingSource;
        private realEstateSaleDataSetTableAdapters.ПомещенияTableAdapter помещенияTableAdapter1;
        private realEstateSaleDataSetTableAdapters.TableAdapterManager tableAdapterManager1;
    }
}