
namespace SunExpertSAP
{
    partial class FormDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDetail));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtProduct = new System.Windows.Forms.TextBox();
            this.txtClient = new System.Windows.Forms.TextBox();
            this.txtDescriptionProduct = new System.Windows.Forms.TextBox();
            this.txtKilosFinishProduct = new System.Windows.Forms.TextBox();
            this.txtOrder = new System.Windows.Forms.TextBox();
            this.txtCastName = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.dgvMaterialize = new System.Windows.Forms.DataGridView();
            this.lblMessagge = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterialize)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Producto:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(339, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cliente:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Descripcion de Producto:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Kilos Producto Terminado:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(282, 114);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(43, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Pedido:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(448, 113);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Norma Reparto:";
            // 
            // txtProduct
            // 
            this.txtProduct.Location = new System.Drawing.Point(16, 25);
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.ReadOnly = true;
            this.txtProduct.Size = new System.Drawing.Size(254, 20);
            this.txtProduct.TabIndex = 6;
            // 
            // txtClient
            // 
            this.txtClient.Location = new System.Drawing.Point(342, 24);
            this.txtClient.Name = "txtClient";
            this.txtClient.ReadOnly = true;
            this.txtClient.Size = new System.Drawing.Size(315, 20);
            this.txtClient.TabIndex = 7;
            // 
            // txtDescriptionProduct
            // 
            this.txtDescriptionProduct.Location = new System.Drawing.Point(13, 77);
            this.txtDescriptionProduct.Name = "txtDescriptionProduct";
            this.txtDescriptionProduct.ReadOnly = true;
            this.txtDescriptionProduct.Size = new System.Drawing.Size(644, 20);
            this.txtDescriptionProduct.TabIndex = 8;
            // 
            // txtKilosFinishProduct
            // 
            this.txtKilosFinishProduct.Location = new System.Drawing.Point(13, 132);
            this.txtKilosFinishProduct.Name = "txtKilosFinishProduct";
            this.txtKilosFinishProduct.ReadOnly = true;
            this.txtKilosFinishProduct.Size = new System.Drawing.Size(257, 20);
            this.txtKilosFinishProduct.TabIndex = 9;
            // 
            // txtOrder
            // 
            this.txtOrder.Location = new System.Drawing.Point(281, 132);
            this.txtOrder.Name = "txtOrder";
            this.txtOrder.ReadOnly = true;
            this.txtOrder.Size = new System.Drawing.Size(158, 20);
            this.txtOrder.TabIndex = 10;
            // 
            // txtCastName
            // 
            this.txtCastName.Location = new System.Drawing.Point(451, 132);
            this.txtCastName.Name = "txtCastName";
            this.txtCastName.ReadOnly = true;
            this.txtCastName.Size = new System.Drawing.Size(206, 20);
            this.txtCastName.TabIndex = 11;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.SpringGreen;
            this.btnLoad.Location = new System.Drawing.Point(16, 171);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 23);
            this.btnLoad.TabIndex = 12;
            this.btnLoad.Text = "Cargar";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(112, 171);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // dgvMaterialize
            // 
            this.dgvMaterialize.AllowUserToAddRows = false;
            this.dgvMaterialize.AllowUserToDeleteRows = false;
            this.dgvMaterialize.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaterialize.Location = new System.Drawing.Point(0, 200);
            this.dgvMaterialize.Name = "dgvMaterialize";
            this.dgvMaterialize.RowHeadersWidth = 62;
            this.dgvMaterialize.Size = new System.Drawing.Size(817, 321);
            this.dgvMaterialize.TabIndex = 14;
            // 
            // lblMessagge
            // 
            this.lblMessagge.AutoSize = true;
            this.lblMessagge.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessagge.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblMessagge.Location = new System.Drawing.Point(215, 176);
            this.lblMessagge.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMessagge.Name = "lblMessagge";
            this.lblMessagge.Size = new System.Drawing.Size(0, 17);
            this.lblMessagge.TabIndex = 15;
            // 
            // FormDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(816, 519);
            this.Controls.Add(this.lblMessagge);
            this.Controls.Add(this.dgvMaterialize);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.txtCastName);
            this.Controls.Add(this.txtOrder);
            this.Controls.Add(this.txtKilosFinishProduct);
            this.Controls.Add(this.txtDescriptionProduct);
            this.Controls.Add(this.txtClient);
            this.Controls.Add(this.txtProduct);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Packing Sap";
            this.Load += new System.EventHandler(this.FormDetail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterialize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtProduct;
        private System.Windows.Forms.TextBox txtClient;
        private System.Windows.Forms.TextBox txtDescriptionProduct;
        private System.Windows.Forms.TextBox txtKilosFinishProduct;
        private System.Windows.Forms.TextBox txtOrder;
        private System.Windows.Forms.TextBox txtCastName;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.DataGridView dgvMaterialize;
        private System.Windows.Forms.Label lblMessagge;
    }
}