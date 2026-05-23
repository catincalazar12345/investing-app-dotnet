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
            this.cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet = new investing_app._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet();
            this.databaseDataSet = new investing_app.DatabaseDataSet();
            this.databaseDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(298, 195);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 610);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.BindingSource databaseDataSetBindingSource;
        private DatabaseDataSet databaseDataSet;
        private System.Windows.Forms.BindingSource cUSERSCATINSOURCEREPOSINVESTINGAPPINVESTINGAPPDATABASEMDFDataSetBindingSource;
        private _C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet _C__USERS_CATIN_SOURCE_REPOS_INVESTING_APP_INVESTING_APP_DATABASE_MDFDataSet;
        private System.Windows.Forms.Label label1;
    }
}

