namespace TP_Integrador_Curso_C__Nivel_2
{
    partial class Pantalla_1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.DGV_Articulos = new System.Windows.Forms.DataGridView();
            this.PB_Articulos = new System.Windows.Forms.PictureBox();
            this.txt_Filtro = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Insertar = new System.Windows.Forms.Button();
            this.btn_Modificar = new System.Windows.Forms.Button();
            this.btn_Eliminar = new System.Windows.Forms.Button();
            this.txt_Filtro_Avanzado = new System.Windows.Forms.TextBox();
            this.cmb_Criterio = new System.Windows.Forms.ComboBox();
            this.cmb_Campo = new System.Windows.Forms.ComboBox();
            this.btn_Buscar = new System.Windows.Forms.Button();
            this.lbl_Criterio = new System.Windows.Forms.Label();
            this.lbl_Filtro_Avanzado = new System.Windows.Forms.Label();
            this.lbl_Campo = new System.Windows.Forms.Label();
            this.cmb_Marca = new System.Windows.Forms.ComboBox();
            this.cmb_Categoria = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Articulos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PB_Articulos)).BeginInit();
            this.SuspendLayout();
            // 
            // DGV_Articulos
            // 
            this.DGV_Articulos.AllowUserToAddRows = false;
            this.DGV_Articulos.AllowUserToDeleteRows = false;
            this.DGV_Articulos.AllowUserToResizeColumns = false;
            this.DGV_Articulos.AllowUserToResizeRows = false;
            this.DGV_Articulos.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.DGV_Articulos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Articulos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.DGV_Articulos.Location = new System.Drawing.Point(12, 36);
            this.DGV_Articulos.Name = "DGV_Articulos";
            this.DGV_Articulos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Articulos.Size = new System.Drawing.Size(537, 385);
            this.DGV_Articulos.TabIndex = 0;
            this.DGV_Articulos.SelectionChanged += new System.EventHandler(this.DGV_Articulos_SelectionChanged);
            // 
            // PB_Articulos
            // 
            this.PB_Articulos.Location = new System.Drawing.Point(555, 36);
            this.PB_Articulos.Name = "PB_Articulos";
            this.PB_Articulos.Size = new System.Drawing.Size(302, 385);
            this.PB_Articulos.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PB_Articulos.TabIndex = 1;
            this.PB_Articulos.TabStop = false;
            // 
            // txt_Filtro
            // 
            this.txt_Filtro.Location = new System.Drawing.Point(60, 10);
            this.txt_Filtro.Name = "txt_Filtro";
            this.txt_Filtro.Size = new System.Drawing.Size(176, 20);
            this.txt_Filtro.TabIndex = 9;
            this.txt_Filtro.TextChanged += new System.EventHandler(this.txt_Filtro_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label1.Location = new System.Drawing.Point(14, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Buscar";
            // 
            // btn_Insertar
            // 
            this.btn_Insertar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Insertar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(1)))), ((int)(((byte)(71)))));
            this.btn_Insertar.Location = new System.Drawing.Point(12, 427);
            this.btn_Insertar.Name = "btn_Insertar";
            this.btn_Insertar.Size = new System.Drawing.Size(136, 33);
            this.btn_Insertar.TabIndex = 10;
            this.btn_Insertar.Text = "Agregar Articulo";
            this.btn_Insertar.UseVisualStyleBackColor = false;
            this.btn_Insertar.Click += new System.EventHandler(this.btn_Insertar_Click);
            // 
            // btn_Modificar
            // 
            this.btn_Modificar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Modificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(1)))), ((int)(((byte)(71)))));
            this.btn_Modificar.Location = new System.Drawing.Point(154, 427);
            this.btn_Modificar.Name = "btn_Modificar";
            this.btn_Modificar.Size = new System.Drawing.Size(136, 33);
            this.btn_Modificar.TabIndex = 11;
            this.btn_Modificar.Text = "Modificar";
            this.btn_Modificar.UseVisualStyleBackColor = false;
            this.btn_Modificar.Click += new System.EventHandler(this.btn_Modificar_Click);
            // 
            // btn_Eliminar
            // 
            this.btn_Eliminar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Eliminar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(1)))), ((int)(((byte)(71)))));
            this.btn_Eliminar.Location = new System.Drawing.Point(296, 427);
            this.btn_Eliminar.Name = "btn_Eliminar";
            this.btn_Eliminar.Size = new System.Drawing.Size(136, 33);
            this.btn_Eliminar.TabIndex = 12;
            this.btn_Eliminar.Text = "Eliminar";
            this.btn_Eliminar.UseVisualStyleBackColor = false;
            this.btn_Eliminar.Click += new System.EventHandler(this.btn_Eliminar_Click);
            // 
            // txt_Filtro_Avanzado
            // 
            this.txt_Filtro_Avanzado.Location = new System.Drawing.Point(71, 522);
            this.txt_Filtro_Avanzado.Name = "txt_Filtro_Avanzado";
            this.txt_Filtro_Avanzado.Size = new System.Drawing.Size(141, 20);
            this.txt_Filtro_Avanzado.TabIndex = 24;
            // 
            // cmb_Criterio
            // 
            this.cmb_Criterio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Criterio.FormattingEnabled = true;
            this.cmb_Criterio.Location = new System.Drawing.Point(291, 493);
            this.cmb_Criterio.Name = "cmb_Criterio";
            this.cmb_Criterio.Size = new System.Drawing.Size(141, 21);
            this.cmb_Criterio.TabIndex = 23;
            // 
            // cmb_Campo
            // 
            this.cmb_Campo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Campo.FormattingEnabled = true;
            this.cmb_Campo.Location = new System.Drawing.Point(291, 466);
            this.cmb_Campo.Name = "cmb_Campo";
            this.cmb_Campo.Size = new System.Drawing.Size(141, 21);
            this.cmb_Campo.TabIndex = 22;
            this.cmb_Campo.SelectedIndexChanged += new System.EventHandler(this.cmb_Campo_SelectedIndexChanged);
            // 
            // btn_Buscar
            // 
            this.btn_Buscar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Buscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(1)))), ((int)(((byte)(71)))));
            this.btn_Buscar.Location = new System.Drawing.Point(291, 522);
            this.btn_Buscar.Name = "btn_Buscar";
            this.btn_Buscar.Size = new System.Drawing.Size(96, 23);
            this.btn_Buscar.TabIndex = 21;
            this.btn_Buscar.Text = "Buscar";
            this.btn_Buscar.UseVisualStyleBackColor = false;
            this.btn_Buscar.Click += new System.EventHandler(this.btn_Buscar_Click);
            // 
            // lbl_Criterio
            // 
            this.lbl_Criterio.AutoSize = true;
            this.lbl_Criterio.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lbl_Criterio.Location = new System.Drawing.Point(246, 496);
            this.lbl_Criterio.Name = "lbl_Criterio";
            this.lbl_Criterio.Size = new System.Drawing.Size(39, 13);
            this.lbl_Criterio.TabIndex = 20;
            this.lbl_Criterio.Text = "Criterio";
            // 
            // lbl_Filtro_Avanzado
            // 
            this.lbl_Filtro_Avanzado.AutoSize = true;
            this.lbl_Filtro_Avanzado.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lbl_Filtro_Avanzado.Location = new System.Drawing.Point(35, 524);
            this.lbl_Filtro_Avanzado.Name = "lbl_Filtro_Avanzado";
            this.lbl_Filtro_Avanzado.Size = new System.Drawing.Size(29, 13);
            this.lbl_Filtro_Avanzado.TabIndex = 19;
            this.lbl_Filtro_Avanzado.Text = "Filtro";
            // 
            // lbl_Campo
            // 
            this.lbl_Campo.AutoSize = true;
            this.lbl_Campo.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lbl_Campo.Location = new System.Drawing.Point(245, 469);
            this.lbl_Campo.Name = "lbl_Campo";
            this.lbl_Campo.Size = new System.Drawing.Size(40, 13);
            this.lbl_Campo.TabIndex = 18;
            this.lbl_Campo.Text = "Campo";
            // 
            // cmb_Marca
            // 
            this.cmb_Marca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Marca.FormattingEnabled = true;
            this.cmb_Marca.Location = new System.Drawing.Point(71, 493);
            this.cmb_Marca.Name = "cmb_Marca";
            this.cmb_Marca.Size = new System.Drawing.Size(141, 21);
            this.cmb_Marca.TabIndex = 28;
            // 
            // cmb_Categoria
            // 
            this.cmb_Categoria.BackColor = System.Drawing.SystemColors.Window;
            this.cmb_Categoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Categoria.FormattingEnabled = true;
            this.cmb_Categoria.Location = new System.Drawing.Point(71, 466);
            this.cmb_Categoria.Name = "cmb_Categoria";
            this.cmb_Categoria.Size = new System.Drawing.Size(141, 21);
            this.cmb_Categoria.TabIndex = 27;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label2.Location = new System.Drawing.Point(13, 469);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 13);
            this.label2.TabIndex = 26;
            this.label2.Text = "Categoria";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label3.Location = new System.Drawing.Point(28, 496);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 25;
            this.label3.Text = "Marca";
            // 
            // Pantalla_1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(1)))), ((int)(((byte)(71)))));
            this.ClientSize = new System.Drawing.Size(869, 558);
            this.Controls.Add(this.cmb_Marca);
            this.Controls.Add(this.cmb_Categoria);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_Filtro_Avanzado);
            this.Controls.Add(this.cmb_Criterio);
            this.Controls.Add(this.cmb_Campo);
            this.Controls.Add(this.btn_Buscar);
            this.Controls.Add(this.lbl_Criterio);
            this.Controls.Add(this.lbl_Filtro_Avanzado);
            this.Controls.Add(this.lbl_Campo);
            this.Controls.Add(this.btn_Eliminar);
            this.Controls.Add(this.btn_Modificar);
            this.Controls.Add(this.btn_Insertar);
            this.Controls.Add(this.txt_Filtro);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PB_Articulos);
            this.Controls.Add(this.DGV_Articulos);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(1)))), ((int)(((byte)(71)))));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Pantalla_1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Storage";
            this.Load += new System.EventHandler(this.Pantalla_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Articulos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PB_Articulos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DGV_Articulos;
        private System.Windows.Forms.PictureBox PB_Articulos;
        private System.Windows.Forms.TextBox txt_Filtro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Insertar;
        private System.Windows.Forms.Button btn_Modificar;
        private System.Windows.Forms.Button btn_Eliminar;
        private System.Windows.Forms.TextBox txt_Filtro_Avanzado;
        private System.Windows.Forms.ComboBox cmb_Criterio;
        private System.Windows.Forms.ComboBox cmb_Campo;
        private System.Windows.Forms.Button btn_Buscar;
        private System.Windows.Forms.Label lbl_Criterio;
        private System.Windows.Forms.Label lbl_Filtro_Avanzado;
        private System.Windows.Forms.Label lbl_Campo;
        private System.Windows.Forms.ComboBox cmb_Marca;
        private System.Windows.Forms.ComboBox cmb_Categoria;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

