namespace RentaCar
{
    partial class frmListaVehiculo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnMenuInicio = new System.Windows.Forms.Button();
            this.btnMenuClientes = new System.Windows.Forms.Button();
            this.btnMenuVehiculos = new System.Windows.Forms.Button();
            this.btnMenuContratos = new System.Windows.Forms.Button();
            this.btnMenuEmpleados = new System.Windows.Forms.Button();
            this.btnMenuReportes = new System.Windows.Forms.Button();
            this.btnMenuConfiguracion = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblUsuarioAdmin = new System.Windows.Forms.Label();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dgvVehiculos = new System.Windows.Forms.DataGridView();
            this.lblMostrando = new System.Windows.Forms.Label();
            this.colPlaca = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMarca = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAnio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCombustible = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransmision = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecioDiario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colfotoPath = new System.Windows.Forms.DataGridViewImageColumn();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehiculos)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(74)))));
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Controls.Add(this.btnMenuInicio);
            this.pnlSidebar.Controls.Add(this.btnMenuClientes);
            this.pnlSidebar.Controls.Add(this.btnMenuVehiculos);
            this.pnlSidebar.Controls.Add(this.btnMenuContratos);
            this.pnlSidebar.Controls.Add(this.btnMenuEmpleados);
            this.pnlSidebar.Controls.Add(this.btnMenuReportes);
            this.pnlSidebar.Controls.Add(this.btnMenuConfiguracion);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 640);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(20, 20);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(170, 40);
            this.lblLogo.TabIndex = 1;
            this.lblLogo.Text = "Rent a Car";
            // 
            // btnMenuInicio
            // 
            this.btnMenuInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(74)))));
            this.btnMenuInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuInicio.FlatAppearance.BorderSize = 0;
            this.btnMenuInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuInicio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuInicio.ForeColor = System.Drawing.Color.White;
            this.btnMenuInicio.Location = new System.Drawing.Point(0, 90);
            this.btnMenuInicio.Name = "btnMenuInicio";
            this.btnMenuInicio.Size = new System.Drawing.Size(200, 42);
            this.btnMenuInicio.TabIndex = 2;
            this.btnMenuInicio.Text = "   Inicio";
            this.btnMenuInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuInicio.UseVisualStyleBackColor = false;
            // 
            // btnMenuClientes
            // 
            this.btnMenuClientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(74)))));
            this.btnMenuClientes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuClientes.FlatAppearance.BorderSize = 0;
            this.btnMenuClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuClientes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuClientes.ForeColor = System.Drawing.Color.White;
            this.btnMenuClientes.Location = new System.Drawing.Point(0, 135);
            this.btnMenuClientes.Name = "btnMenuClientes";
            this.btnMenuClientes.Size = new System.Drawing.Size(200, 42);
            this.btnMenuClientes.TabIndex = 3;
            this.btnMenuClientes.Text = "   Clientes";
            this.btnMenuClientes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuClientes.UseVisualStyleBackColor = false;
            // 
            // btnMenuVehiculos
            // 
            this.btnMenuVehiculos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnMenuVehiculos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuVehiculos.FlatAppearance.BorderSize = 0;
            this.btnMenuVehiculos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuVehiculos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuVehiculos.ForeColor = System.Drawing.Color.White;
            this.btnMenuVehiculos.Location = new System.Drawing.Point(0, 180);
            this.btnMenuVehiculos.Name = "btnMenuVehiculos";
            this.btnMenuVehiculos.Size = new System.Drawing.Size(200, 42);
            this.btnMenuVehiculos.TabIndex = 4;
            this.btnMenuVehiculos.Text = "   Vehículos";
            this.btnMenuVehiculos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuVehiculos.UseVisualStyleBackColor = false;
            this.btnMenuVehiculos.Click += new System.EventHandler(this.btnMenuVehiculos_Click);
            // 
            // btnMenuContratos
            // 
            this.btnMenuContratos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(74)))));
            this.btnMenuContratos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuContratos.FlatAppearance.BorderSize = 0;
            this.btnMenuContratos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuContratos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuContratos.ForeColor = System.Drawing.Color.White;
            this.btnMenuContratos.Location = new System.Drawing.Point(0, 225);
            this.btnMenuContratos.Name = "btnMenuContratos";
            this.btnMenuContratos.Size = new System.Drawing.Size(200, 42);
            this.btnMenuContratos.TabIndex = 5;
            this.btnMenuContratos.Text = "   Contratos";
            this.btnMenuContratos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuContratos.UseVisualStyleBackColor = false;
            // 
            // btnMenuEmpleados
            // 
            this.btnMenuEmpleados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(74)))));
            this.btnMenuEmpleados.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuEmpleados.FlatAppearance.BorderSize = 0;
            this.btnMenuEmpleados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuEmpleados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuEmpleados.ForeColor = System.Drawing.Color.White;
            this.btnMenuEmpleados.Location = new System.Drawing.Point(0, 270);
            this.btnMenuEmpleados.Name = "btnMenuEmpleados";
            this.btnMenuEmpleados.Size = new System.Drawing.Size(200, 42);
            this.btnMenuEmpleados.TabIndex = 6;
            this.btnMenuEmpleados.Text = "   Empleados";
            this.btnMenuEmpleados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuEmpleados.UseVisualStyleBackColor = false;
            // 
            // btnMenuReportes
            // 
            this.btnMenuReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(74)))));
            this.btnMenuReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuReportes.FlatAppearance.BorderSize = 0;
            this.btnMenuReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuReportes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuReportes.ForeColor = System.Drawing.Color.White;
            this.btnMenuReportes.Location = new System.Drawing.Point(0, 315);
            this.btnMenuReportes.Name = "btnMenuReportes";
            this.btnMenuReportes.Size = new System.Drawing.Size(200, 42);
            this.btnMenuReportes.TabIndex = 7;
            this.btnMenuReportes.Text = "   Reportes";
            this.btnMenuReportes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuReportes.UseVisualStyleBackColor = false;
            // 
            // btnMenuConfiguracion
            // 
            this.btnMenuConfiguracion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(74)))));
            this.btnMenuConfiguracion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuConfiguracion.FlatAppearance.BorderSize = 0;
            this.btnMenuConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuConfiguracion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuConfiguracion.ForeColor = System.Drawing.Color.White;
            this.btnMenuConfiguracion.Location = new System.Drawing.Point(0, 360);
            this.btnMenuConfiguracion.Name = "btnMenuConfiguracion";
            this.btnMenuConfiguracion.Size = new System.Drawing.Size(200, 42);
            this.btnMenuConfiguracion.TabIndex = 8;
            this.btnMenuConfiguracion.Text = "   Configuración";
            this.btnMenuConfiguracion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuConfiguracion.UseVisualStyleBackColor = false;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblUsuarioAdmin);
            this.pnlHeader.Location = new System.Drawing.Point(200, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 60);
            this.pnlHeader.TabIndex = 9;
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(74)))));
            this.lblTitulo.Location = new System.Drawing.Point(20, 16);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(400, 30);
            this.lblTitulo.TabIndex = 10;
            this.lblTitulo.Text = "Lista de Vehículos";
            // 
            // lblUsuarioAdmin
            // 
            this.lblUsuarioAdmin.BackColor = System.Drawing.Color.Transparent;
            this.lblUsuarioAdmin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarioAdmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblUsuarioAdmin.Location = new System.Drawing.Point(680, 12);
            this.lblUsuarioAdmin.Name = "lblUsuarioAdmin";
            this.lblUsuarioAdmin.Size = new System.Drawing.Size(110, 36);
            this.lblUsuarioAdmin.TabIndex = 11;
            this.lblUsuarioAdmin.Text = "Admin\nAdministrador";
            // 
            // pnlContenido
            // 
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.pnlContenido.Controls.Add(this.btnCancelar);
            this.pnlContenido.Controls.Add(this.btnEliminar);
            this.pnlContenido.Controls.Add(this.btnEditar);
            this.pnlContenido.Controls.Add(this.lblBuscar);
            this.pnlContenido.Controls.Add(this.txtBuscar);
            this.pnlContenido.Controls.Add(this.btnBuscar);
            this.pnlContenido.Controls.Add(this.dgvVehiculos);
            this.pnlContenido.Controls.Add(this.lblMostrando);
            this.pnlContenido.Location = new System.Drawing.Point(200, 60);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Size = new System.Drawing.Size(800, 580);
            this.pnlContenido.TabIndex = 12;
            // 
            // lblBuscar
            // 
            this.lblBuscar.BackColor = System.Drawing.Color.Transparent;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblBuscar.Location = new System.Drawing.Point(20, 25);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(105, 23);
            this.lblBuscar.TabIndex = 13;
            this.lblBuscar.Text = "Buscar vehículo:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscar.Location = new System.Drawing.Point(130, 22);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(395, 23);
            this.txtBuscar.TabIndex = 14;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(540, 19);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 30);
            this.btnBuscar.TabIndex = 15;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            // 
            // dgvVehiculos
            // 
            this.dgvVehiculos.AllowUserToAddRows = false;
            this.dgvVehiculos.AllowUserToDeleteRows = false;
            this.dgvVehiculos.BackgroundColor = System.Drawing.Color.White;
            this.dgvVehiculos.ColumnHeadersHeight = 29;
            this.dgvVehiculos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPlaca,
            this.colMarca,
            this.colModelo,
            this.colAnio,
            this.colClase,
            this.colTipo,
            this.colColor,
            this.colCombustible,
            this.colTransmision,
            this.colPrecioDiario,
            this.colEstado,
            this.colfotoPath});
            this.dgvVehiculos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvVehiculos.Location = new System.Drawing.Point(20, 70);
            this.dgvVehiculos.Name = "dgvVehiculos";
            this.dgvVehiculos.ReadOnly = true;
            this.dgvVehiculos.RowHeadersVisible = false;
            this.dgvVehiculos.RowHeadersWidth = 51;
            this.dgvVehiculos.RowTemplate.Height = 30;
            this.dgvVehiculos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVehiculos.Size = new System.Drawing.Size(760, 300);
            this.dgvVehiculos.TabIndex = 16;
            // 
            // lblMostrando
            // 
            this.lblMostrando.BackColor = System.Drawing.Color.Transparent;
            this.lblMostrando.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostrando.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblMostrando.Location = new System.Drawing.Point(20, 392);
            this.lblMostrando.Name = "lblMostrando";
            this.lblMostrando.Size = new System.Drawing.Size(300, 23);
            this.lblMostrando.TabIndex = 17;
            this.lblMostrando.Text = "Mostrando 1 a 4 de 4 registros";
            // 
            // colPlaca
            // 
            this.colPlaca.HeaderText = "Placa";
            this.colPlaca.MinimumWidth = 6;
            this.colPlaca.Name = "colPlaca";
            this.colPlaca.ReadOnly = true;
            this.colPlaca.Width = 90;
            // 
            // colMarca
            // 
            this.colMarca.HeaderText = "Marca";
            this.colMarca.MinimumWidth = 6;
            this.colMarca.Name = "colMarca";
            this.colMarca.ReadOnly = true;
            // 
            // colModelo
            // 
            this.colModelo.HeaderText = "Modelo";
            this.colModelo.MinimumWidth = 6;
            this.colModelo.Name = "colModelo";
            this.colModelo.ReadOnly = true;
            // 
            // colAnio
            // 
            this.colAnio.HeaderText = "Año";
            this.colAnio.Name = "colAnio";
            this.colAnio.ReadOnly = true;
            // 
            // colClase
            // 
            this.colClase.HeaderText = "Clase";
            this.colClase.Name = "colClase";
            this.colClase.ReadOnly = true;
            // 
            // colTipo
            // 
            this.colTipo.HeaderText = "Tipo";
            this.colTipo.MinimumWidth = 6;
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;
            this.colTipo.Width = 70;
            // 
            // colColor
            // 
            this.colColor.HeaderText = "Color";
            this.colColor.Name = "colColor";
            this.colColor.ReadOnly = true;
            // 
            // colCombustible
            // 
            this.colCombustible.HeaderText = "Combustible";
            this.colCombustible.Name = "colCombustible";
            this.colCombustible.ReadOnly = true;
            // 
            // colTransmision
            // 
            this.colTransmision.HeaderText = "Transmision";
            this.colTransmision.Name = "colTransmision";
            this.colTransmision.ReadOnly = true;
            // 
            // colPrecioDiario
            // 
            this.colPrecioDiario.HeaderText = "Precio Diario";
            this.colPrecioDiario.MinimumWidth = 6;
            this.colPrecioDiario.Name = "colPrecioDiario";
            this.colPrecioDiario.ReadOnly = true;
            this.colPrecioDiario.Width = 90;
            // 
            // colEstado
            // 
            this.colEstado.HeaderText = "Estado";
            this.colEstado.MinimumWidth = 6;
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            this.colEstado.Width = 120;
            // 
            // colfotoPath
            // 
            this.colfotoPath.HeaderText = "Foto";
            this.colfotoPath.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.colfotoPath.Name = "colfotoPath";
            this.colfotoPath.ReadOnly = true;
            this.colfotoPath.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colfotoPath.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.Location = new System.Drawing.Point(381, 387);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(120, 36);
            this.btnEditar.TabIndex = 39;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(520, 387);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(120, 36);
            this.btnEliminar.TabIndex = 40;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(660, 387);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 36);
            this.btnCancelar.TabIndex = 42;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // frmListaVehiculo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlContenido);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmListaVehiculo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rent a Car - Lista de Vehículos";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehiculos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnMenuInicio;
        private System.Windows.Forms.Button btnMenuClientes;
        private System.Windows.Forms.Button btnMenuVehiculos;
        private System.Windows.Forms.Button btnMenuContratos;
        private System.Windows.Forms.Button btnMenuEmpleados;
        private System.Windows.Forms.Button btnMenuReportes;
        private System.Windows.Forms.Button btnMenuConfiguracion;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblUsuarioAdmin;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvVehiculos;
        private System.Windows.Forms.Label lblMostrando;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlaca;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMarca;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModelo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAnio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCombustible;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransmision;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecioDiario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewImageColumn colfotoPath;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
