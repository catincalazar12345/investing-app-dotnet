namespace investing_app
{
    partial class Form1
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.investorIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.initialBudgetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet = new investing_app._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet();
            this.databaseDataSet = new investing_app.DatabaseDataSet();
            this.databaseDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.investorIdDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.phoneDataGridViewTextBoxColumn,
            this.initialBudgetDataGridViewTextBoxColumn});
            this.dataGridView1.DataMember = "Investors";
            this.dataGridView1.DataSource = this.cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(37, 8);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(543, 393);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // investorIdDataGridViewTextBoxColumn
            // 
            this.investorIdDataGridViewTextBoxColumn.DataPropertyName = "InvestorId";
            this.investorIdDataGridViewTextBoxColumn.HeaderText = "InvestorId";
            this.investorIdDataGridViewTextBoxColumn.Name = "investorIdDataGridViewTextBoxColumn";
            this.investorIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "Email";
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            // 
            // phoneDataGridViewTextBoxColumn
            // 
            this.phoneDataGridViewTextBoxColumn.DataPropertyName = "Phone";
            this.phoneDataGridViewTextBoxColumn.HeaderText = "Phone";
            this.phoneDataGridViewTextBoxColumn.Name = "phoneDataGridViewTextBoxColumn";
            // 
            // initialBudgetDataGridViewTextBoxColumn
            // 
            this.initialBudgetDataGridViewTextBoxColumn.DataPropertyName = "InitialBudget";
            this.initialBudgetDataGridViewTextBoxColumn.HeaderText = "InitialBudget";
            this.initialBudgetDataGridViewTextBoxColumn.Name = "initialBudgetDataGridViewTextBoxColumn";
            // 
            // cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource
            // 
            this.cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource.DataSource = this._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet;
            this.cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource.Position = 0;
            // 
            // _C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet
            // 
            this._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet.DataSetName = "_C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet";
            this._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // databaseDataSet
            // 
            this.databaseDataSet.DataSetName = "DatabaseDataSet";
            this.databaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // databaseDataSetBindingSource
            // 
            this.databaseDataSetBindingSource.DataSource = this.databaseDataSet;
            this.databaseDataSetBindingSource.Position = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 610);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource databaseDataSetBindingSource;
        private DatabaseDataSet databaseDataSet;
        private System.Windows.Forms.BindingSource cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource;
        private _C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet _C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet;
        private System.Windows.Forms.DataGridViewTextBoxColumn investorIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn phoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn initialBudgetDataGridViewTextBoxColumn;
    }
}

