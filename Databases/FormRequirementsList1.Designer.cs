namespace Databases
{
    partial class FormRequirementsList1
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
            System.Windows.Forms.Label iD_требованийLabel;
            System.Windows.Forms.Label районLabel;
            System.Windows.Forms.Label этажLabel;
            System.Windows.Forms.Label площадьLabel;
            System.Windows.Forms.Label количество_комнатLabel;
            System.Windows.Forms.Label ценаLabel;
            System.Windows.Forms.Label iD_покупателяLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRequirementsList1));
            this.требованияBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.требованияBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.realEststeDaleDataSet = new Databases.realEststeDaleDataSet();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.iD_требованийTextBox = new System.Windows.Forms.TextBox();
            this.районTextBox = new System.Windows.Forms.TextBox();
            this.этажTextBox = new System.Windows.Forms.TextBox();
            this.площадьTextBox = new System.Windows.Forms.TextBox();
            this.количество_комнатTextBox = new System.Windows.Forms.TextBox();
            this.ценаTextBox = new System.Windows.Forms.TextBox();
            this.iD_покупателяTextBox = new System.Windows.Forms.TextBox();
            this.BuyerButton = new System.Windows.Forms.Button();
            this.требованияTableAdapter = new Databases.realEststeDaleDataSetTableAdapters.ТребованияTableAdapter();
            this.tableAdapterManager = new Databases.realEststeDaleDataSetTableAdapters.TableAdapterManager();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.требованияBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            iD_требованийLabel = new System.Windows.Forms.Label();
            районLabel = new System.Windows.Forms.Label();
            этажLabel = new System.Windows.Forms.Label();
            площадьLabel = new System.Windows.Forms.Label();
            количество_комнатLabel = new System.Windows.Forms.Label();
            ценаLabel = new System.Windows.Forms.Label();
            iD_покупателяLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.требованияBindingNavigator)).BeginInit();
            this.требованияBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.требованияBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.realEststeDaleDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // iD_требованийLabel
            // 
            iD_требованийLabel.AutoSize = true;
            iD_требованийLabel.Location = new System.Drawing.Point(12, 46);
            iD_требованийLabel.Name = "iD_требованийLabel";
            iD_требованийLabel.Size = new System.Drawing.Size(105, 16);
            iD_требованийLabel.TabIndex = 1;
            iD_требованийLabel.Text = "ID требований:";
            // 
            // районLabel
            // 
            районLabel.AutoSize = true;
            районLabel.Location = new System.Drawing.Point(12, 74);
            районLabel.Name = "районLabel";
            районLabel.Size = new System.Drawing.Size(51, 16);
            районLabel.TabIndex = 3;
            районLabel.Text = "Район:";
            // 
            // этажLabel
            // 
            этажLabel.AutoSize = true;
            этажLabel.Location = new System.Drawing.Point(12, 102);
            этажLabel.Name = "этажLabel";
            этажLabel.Size = new System.Drawing.Size(44, 16);
            этажLabel.TabIndex = 5;
            этажLabel.Text = "Этаж:";
            // 
            // площадьLabel
            // 
            площадьLabel.AutoSize = true;
            площадьLabel.Location = new System.Drawing.Point(12, 130);
            площадьLabel.Name = "площадьLabel";
            площадьLabel.Size = new System.Drawing.Size(68, 16);
            площадьLabel.TabIndex = 7;
            площадьLabel.Text = "Площадь:";
            // 
            // количество_комнатLabel
            // 
            количество_комнатLabel.AutoSize = true;
            количество_комнатLabel.Location = new System.Drawing.Point(12, 158);
            количество_комнатLabel.Name = "количество_комнатLabel";
            количество_комнатLabel.Size = new System.Drawing.Size(138, 16);
            количество_комнатLabel.TabIndex = 9;
            количество_комнатLabel.Text = "Количество комнат:";
            // 
            // ценаLabel
            // 
            ценаLabel.AutoSize = true;
            ценаLabel.Location = new System.Drawing.Point(12, 186);
            ценаLabel.Name = "ценаLabel";
            ценаLabel.Size = new System.Drawing.Size(43, 16);
            ценаLabel.TabIndex = 11;
            ценаLabel.Text = "Цена:";
            // 
            // iD_покупателяLabel
            // 
            iD_покупателяLabel.AutoSize = true;
            iD_покупателяLabel.Location = new System.Drawing.Point(12, 214);
            iD_покупателяLabel.Name = "iD_покупателяLabel";
            iD_покупателяLabel.Size = new System.Drawing.Size(103, 16);
            iD_покупателяLabel.TabIndex = 13;
            iD_покупателяLabel.Text = "ID покупателя:";
            // 
            // требованияBindingNavigator
            // 
            this.требованияBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.требованияBindingNavigator.BindingSource = this.требованияBindingSource;
            this.требованияBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.требованияBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.требованияBindingNavigator.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.требованияBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.требованияBindingNavigatorSaveItem});
            this.требованияBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.требованияBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.требованияBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.требованияBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.требованияBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.требованияBindingNavigator.Name = "требованияBindingNavigator";
            this.требованияBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.требованияBindingNavigator.Size = new System.Drawing.Size(484, 27);
            this.требованияBindingNavigator.TabIndex = 0;
            this.требованияBindingNavigator.Text = "bindingNavigator1";
            // 
            // требованияBindingSource
            // 
            this.требованияBindingSource.DataMember = "Требования";
            this.требованияBindingSource.DataSource = this.realEststeDaleDataSet;
            // 
            // realEststeDaleDataSet
            // 
            this.realEststeDaleDataSet.DataSetName = "realEststeDaleDataSet";
            this.realEststeDaleDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            // iD_требованийTextBox
            // 
            this.iD_требованийTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.требованияBindingSource, "ID требований", true));
            this.iD_требованийTextBox.Location = new System.Drawing.Point(156, 43);
            this.iD_требованийTextBox.Name = "iD_требованийTextBox";
            this.iD_требованийTextBox.Size = new System.Drawing.Size(100, 22);
            this.iD_требованийTextBox.TabIndex = 2;
            // 
            // районTextBox
            // 
            this.районTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.требованияBindingSource, "Район", true));
            this.районTextBox.Location = new System.Drawing.Point(156, 71);
            this.районTextBox.Name = "районTextBox";
            this.районTextBox.Size = new System.Drawing.Size(100, 22);
            this.районTextBox.TabIndex = 4;
            // 
            // этажTextBox
            // 
            this.этажTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.требованияBindingSource, "Этаж", true));
            this.этажTextBox.Location = new System.Drawing.Point(156, 99);
            this.этажTextBox.Name = "этажTextBox";
            this.этажTextBox.Size = new System.Drawing.Size(100, 22);
            this.этажTextBox.TabIndex = 6;
            // 
            // площадьTextBox
            // 
            this.площадьTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.требованияBindingSource, "Площадь", true));
            this.площадьTextBox.Location = new System.Drawing.Point(156, 127);
            this.площадьTextBox.Name = "площадьTextBox";
            this.площадьTextBox.Size = new System.Drawing.Size(100, 22);
            this.площадьTextBox.TabIndex = 8;
            // 
            // количество_комнатTextBox
            // 
            this.количество_комнатTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.требованияBindingSource, "Количество комнат", true));
            this.количество_комнатTextBox.Location = new System.Drawing.Point(156, 155);
            this.количество_комнатTextBox.Name = "количество_комнатTextBox";
            this.количество_комнатTextBox.Size = new System.Drawing.Size(100, 22);
            this.количество_комнатTextBox.TabIndex = 10;
            // 
            // ценаTextBox
            // 
            this.ценаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.требованияBindingSource, "Цена", true, System.Windows.Forms.DataSourceUpdateMode.OnValidation, null, "C0"));
            this.ценаTextBox.Location = new System.Drawing.Point(156, 183);
            this.ценаTextBox.Name = "ценаTextBox";
            this.ценаTextBox.Size = new System.Drawing.Size(100, 22);
            this.ценаTextBox.TabIndex = 12;
            // 
            // iD_покупателяTextBox
            // 
            this.iD_покупателяTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.требованияBindingSource, "ID покупателя", true));
            this.iD_покупателяTextBox.Location = new System.Drawing.Point(156, 211);
            this.iD_покупателяTextBox.Name = "iD_покупателяTextBox";
            this.iD_покупателяTextBox.Size = new System.Drawing.Size(100, 22);
            this.iD_покупателяTextBox.TabIndex = 14;
            // 
            // BuyerButton
            // 
            this.BuyerButton.Location = new System.Drawing.Point(296, 211);
            this.BuyerButton.Name = "BuyerButton";
            this.BuyerButton.Size = new System.Drawing.Size(124, 23);
            this.BuyerButton.TabIndex = 15;
            this.BuyerButton.Text = "Покупатель";
            this.BuyerButton.UseVisualStyleBackColor = true;
            this.BuyerButton.Click += new System.EventHandler(this.BuyerButton_Click);
            // 
            // требованияTableAdapter
            // 
            this.требованияTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = Databases.realEststeDaleDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.КлиентыTableAdapter = null;
            this.tableAdapterManager.ПерсоналTableAdapter = null;
            this.tableAdapterManager.ПомещенияTableAdapter = null;
            this.tableAdapterManager.ПродажиTableAdapter = null;
            this.tableAdapterManager.ТребованияTableAdapter = this.требованияTableAdapter;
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
            // требованияBindingNavigatorSaveItem
            // 
            this.требованияBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.требованияBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("требованияBindingNavigatorSaveItem.Image")));
            this.требованияBindingNavigatorSaveItem.Name = "требованияBindingNavigatorSaveItem";
            this.требованияBindingNavigatorSaveItem.Size = new System.Drawing.Size(29, 24);
            this.требованияBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.требованияBindingNavigatorSaveItem.Click += new System.EventHandler(this.требованияBindingNavigatorSaveItem_Click);
            // 
            // FormRequirementsList1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 262);
            this.Controls.Add(this.BuyerButton);
            this.Controls.Add(iD_требованийLabel);
            this.Controls.Add(this.iD_требованийTextBox);
            this.Controls.Add(районLabel);
            this.Controls.Add(this.районTextBox);
            this.Controls.Add(этажLabel);
            this.Controls.Add(this.этажTextBox);
            this.Controls.Add(площадьLabel);
            this.Controls.Add(this.площадьTextBox);
            this.Controls.Add(количество_комнатLabel);
            this.Controls.Add(this.количество_комнатTextBox);
            this.Controls.Add(ценаLabel);
            this.Controls.Add(this.ценаTextBox);
            this.Controls.Add(iD_покупателяLabel);
            this.Controls.Add(this.iD_покупателяTextBox);
            this.Controls.Add(this.требованияBindingNavigator);
            this.Name = "FormRequirementsList1";
            this.Text = "Требования";
            this.Load += new System.EventHandler(this.FormRequirementsList_Load);
            this.Shown += new System.EventHandler(this.FormPremisesList_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.требованияBindingNavigator)).EndInit();
            this.требованияBindingNavigator.ResumeLayout(false);
            this.требованияBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.требованияBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.realEststeDaleDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private realEststeDaleDataSet realEststeDaleDataSet;
        private System.Windows.Forms.BindingSource требованияBindingSource;
        private realEststeDaleDataSetTableAdapters.ТребованияTableAdapter требованияTableAdapter;
        private realEststeDaleDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator требованияBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton требованияBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox iD_требованийTextBox;
        private System.Windows.Forms.TextBox районTextBox;
        private System.Windows.Forms.TextBox этажTextBox;
        private System.Windows.Forms.TextBox площадьTextBox;
        private System.Windows.Forms.TextBox количество_комнатTextBox;
        private System.Windows.Forms.TextBox ценаTextBox;
        private System.Windows.Forms.TextBox iD_покупателяTextBox;
        private System.Windows.Forms.Button BuyerButton;
    }
}