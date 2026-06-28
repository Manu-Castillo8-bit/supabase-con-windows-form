namespace Prueba
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPasajeros;
        private System.Windows.Forms.TabPage tabAviones;
        private System.Windows.Forms.TabPage tabEmpleados;
        private System.Windows.Forms.TabPage tabVuelos;
        private System.Windows.Forms.TabPage tabBoletos;
        private System.Windows.Forms.TabPage tabReservas;
        private System.Windows.Forms.TabPage tabEmpleadoVuelo;

        // Controles para PASAJEROS
        private System.Windows.Forms.Label lblIdPasajero;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblTipoDoc;
        private System.Windows.Forms.Label lblNumDoc;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtIdPasajero;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.TextBox txtTipoDoc;
        private System.Windows.Forms.TextBox txtNumDoc;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.DataGridView dgvPasajeros;
        private System.Windows.Forms.Button btnNuevoPasajero;
        private System.Windows.Forms.Button btnGuardarPasajero;
        private System.Windows.Forms.Button btnEditarPasajero;
        private System.Windows.Forms.Button btnEliminarPasajero;
        private System.Windows.Forms.Button btnCancelarPasajero;
        private System.Windows.Forms.Button btnBuscarPasajero;
        private System.Windows.Forms.TextBox txtBuscarPasajero;

        // Controles para AVIONES
        private System.Windows.Forms.Label lblIdAvion;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.Label lblFabricante;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.Label lblAerolina;
        private System.Windows.Forms.TextBox txtIdAvion;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.TextBox txtFabricante;
        private System.Windows.Forms.TextBox txtCapacidad;
        private System.Windows.Forms.TextBox txtAerolina;
        private System.Windows.Forms.DataGridView dgvAviones;
        private System.Windows.Forms.Button btnNuevoAvion;
        private System.Windows.Forms.Button btnGuardarAvion;
        private System.Windows.Forms.Button btnEditarAvion;
        private System.Windows.Forms.Button btnEliminarAvion;
        private System.Windows.Forms.Button btnCancelarAvion;

        // Controles para EMPLEADOS
        private System.Windows.Forms.Label lblIdEmpleado;
        private System.Windows.Forms.Label lblNombresEmp;
        private System.Windows.Forms.Label lblApellidosEmp;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.Label lblTelefonoEmp;
        private System.Windows.Forms.Label lblFechaIngreso;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtIdEmpleado;
        private System.Windows.Forms.TextBox txtNombresEmp;
        private System.Windows.Forms.TextBox txtApellidosEmp;
        private System.Windows.Forms.TextBox txtCargo;
        private System.Windows.Forms.TextBox txtTelefonoEmp;
        private System.Windows.Forms.DateTimePicker dtpFechaIngreso;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.Button btnNuevoEmpleado;
        private System.Windows.Forms.Button btnGuardarEmpleado;
        private System.Windows.Forms.Button btnEditarEmpleado;
        private System.Windows.Forms.Button btnEliminarEmpleado;
        private System.Windows.Forms.Button btnCancelarEmpleado;

        // Controles para VUELOS
        private System.Windows.Forms.Label lblIdVuelo;
        private System.Windows.Forms.Label lblNumeroVuelo;
        private System.Windows.Forms.Label lblOrigen;
        private System.Windows.Forms.Label lblFechaSalida;
        private System.Windows.Forms.Label lblFechaIngresa;
        private System.Windows.Forms.Label lblEstadoVuelo;
        private System.Windows.Forms.Label lblPrecioBase;
        private System.Windows.Forms.Label lblAvion;
        private System.Windows.Forms.TextBox txtIdVuelo;
        private System.Windows.Forms.TextBox txtNumeroVuelo;
        private System.Windows.Forms.TextBox txtOrigen;
        private System.Windows.Forms.DateTimePicker dtpFechaSalida;
        private System.Windows.Forms.DateTimePicker dtpFechaIngresa;
        private System.Windows.Forms.ComboBox cmbEstadoVuelo;
        private System.Windows.Forms.TextBox txtPrecioBase;
        private System.Windows.Forms.ComboBox cmbAvion;
        private System.Windows.Forms.DataGridView dgvVuelos;
        private System.Windows.Forms.Button btnNuevoVuelo;
        private System.Windows.Forms.Button btnGuardarVuelo;
        private System.Windows.Forms.Button btnEditarVuelo;
        private System.Windows.Forms.Button btnEliminarVuelo;
        private System.Windows.Forms.Button btnCancelarVuelo;

        // Controles para BOLETOS
        private System.Windows.Forms.Label lblIdBoleto;
        private System.Windows.Forms.Label lblPasajeroBoleto;
        private System.Windows.Forms.Label lblVueloBoleto;
        private System.Windows.Forms.Label lblAsiento;
        private System.Windows.Forms.Label lblClase;
        private System.Windows.Forms.Label lblPrecioBoleto;
        private System.Windows.Forms.Label lblEstadoBoleto;
        private System.Windows.Forms.TextBox txtIdBoleto;
        private System.Windows.Forms.ComboBox cmbPasajeroBoleto;
        private System.Windows.Forms.ComboBox cmbVueloBoleto;
        private System.Windows.Forms.TextBox txtAsiento;
        private System.Windows.Forms.TextBox txtClase;
        private System.Windows.Forms.TextBox txtPrecioBoleto;
        private System.Windows.Forms.ComboBox cmbEstadoBoleto;
        private System.Windows.Forms.DataGridView dgvBoletos;
        private System.Windows.Forms.Button btnNuevoBoleto;
        private System.Windows.Forms.Button btnGuardarBoleto;
        private System.Windows.Forms.Button btnEditarBoleto;
        private System.Windows.Forms.Button btnEliminarBoleto;
        private System.Windows.Forms.Button btnCancelarBoleto;

        // Controles para RESERVAS
        private System.Windows.Forms.Label lblIdReserva;
        private System.Windows.Forms.Label lblPasajeroReserva;
        private System.Windows.Forms.Label lblVueloReserva;
        private System.Windows.Forms.Label lblPrecioReserva;
        private System.Windows.Forms.Label lblFechaReserva;
        private System.Windows.Forms.Label lblEstadoReserva;
        private System.Windows.Forms.TextBox txtIdReserva;
        private System.Windows.Forms.ComboBox cmbPasajeroReserva;
        private System.Windows.Forms.ComboBox cmbVueloReserva;
        private System.Windows.Forms.TextBox txtPrecioReserva;
        private System.Windows.Forms.DateTimePicker dtpFechaReserva;
        private System.Windows.Forms.ComboBox cmbEstadoReserva;
        private System.Windows.Forms.DataGridView dgvReservas;
        private System.Windows.Forms.Button btnNuevoReserva;
        private System.Windows.Forms.Button btnGuardarReserva;
        private System.Windows.Forms.Button btnEditarReserva;
        private System.Windows.Forms.Button btnEliminarReserva;
        private System.Windows.Forms.Button btnCancelarReserva;

        // Controles para EMPLEADO_VUELO
        private System.Windows.Forms.Label lblIdEV;
        private System.Windows.Forms.Label lblEmpleadoEV;
        private System.Windows.Forms.Label lblVueloEV;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.Label lblFechaAsignacion;
        private System.Windows.Forms.TextBox txtIdEV;
        private System.Windows.Forms.ComboBox cmbEmpleadoEV;
        private System.Windows.Forms.ComboBox cmbVueloEV;
        private System.Windows.Forms.TextBox txtRol;
        private System.Windows.Forms.DateTimePicker dtpFechaAsignacion;
        private System.Windows.Forms.DataGridView dgvEmpleadoVuelo;
        private System.Windows.Forms.Button btnNuevoEV;
        private System.Windows.Forms.Button btnGuardarEV;
        private System.Windows.Forms.Button btnEditarEV;
        private System.Windows.Forms.Button btnEliminarEV;
        private System.Windows.Forms.Button btnCancelarEV;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPasajeros = new System.Windows.Forms.TabPage();
            this.tabAviones = new System.Windows.Forms.TabPage();
            this.tabEmpleados = new System.Windows.Forms.TabPage();
            this.tabVuelos = new System.Windows.Forms.TabPage();
            this.tabBoletos = new System.Windows.Forms.TabPage();
            this.tabReservas = new System.Windows.Forms.TabPage();
            this.tabEmpleadoVuelo = new System.Windows.Forms.TabPage();

            // Inicializar DataGridViews
            this.dgvPasajeros = new System.Windows.Forms.DataGridView();
            this.dgvAviones = new System.Windows.Forms.DataGridView();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.dgvVuelos = new System.Windows.Forms.DataGridView();
            this.dgvBoletos = new System.Windows.Forms.DataGridView();
            this.dgvReservas = new System.Windows.Forms.DataGridView();
            this.dgvEmpleadoVuelo = new System.Windows.Forms.DataGridView();

            // Inicializar controles PASAJEROS
            this.lblIdPasajero = new System.Windows.Forms.Label();
            this.lblNombres = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.lblTipoDoc = new System.Windows.Forms.Label();
            this.lblNumDoc = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtIdPasajero = new System.Windows.Forms.TextBox();
            this.txtNombres = new System.Windows.Forms.TextBox();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.txtTipoDoc = new System.Windows.Forms.TextBox();
            this.txtNumDoc = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.btnNuevoPasajero = new System.Windows.Forms.Button();
            this.btnGuardarPasajero = new System.Windows.Forms.Button();
            this.btnEditarPasajero = new System.Windows.Forms.Button();
            this.btnEliminarPasajero = new System.Windows.Forms.Button();
            this.btnCancelarPasajero = new System.Windows.Forms.Button();
            this.btnBuscarPasajero = new System.Windows.Forms.Button();
            this.txtBuscarPasajero = new System.Windows.Forms.TextBox();

            // Inicializar controles AVIONES
            this.lblIdAvion = new System.Windows.Forms.Label();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.lblFabricante = new System.Windows.Forms.Label();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.lblAerolina = new System.Windows.Forms.Label();
            this.txtIdAvion = new System.Windows.Forms.TextBox();
            this.txtMatricula = new System.Windows.Forms.TextBox();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.txtFabricante = new System.Windows.Forms.TextBox();
            this.txtCapacidad = new System.Windows.Forms.TextBox();
            this.txtAerolina = new System.Windows.Forms.TextBox();
            this.btnNuevoAvion = new System.Windows.Forms.Button();
            this.btnGuardarAvion = new System.Windows.Forms.Button();
            this.btnEditarAvion = new System.Windows.Forms.Button();
            this.btnEliminarAvion = new System.Windows.Forms.Button();
            this.btnCancelarAvion = new System.Windows.Forms.Button();

            // Inicializar controles EMPLEADOS
            this.lblIdEmpleado = new System.Windows.Forms.Label();
            this.lblNombresEmp = new System.Windows.Forms.Label();
            this.lblApellidosEmp = new System.Windows.Forms.Label();
            this.lblCargo = new System.Windows.Forms.Label();
            this.lblTelefonoEmp = new System.Windows.Forms.Label();
            this.lblFechaIngreso = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtIdEmpleado = new System.Windows.Forms.TextBox();
            this.txtNombresEmp = new System.Windows.Forms.TextBox();
            this.txtApellidosEmp = new System.Windows.Forms.TextBox();
            this.txtCargo = new System.Windows.Forms.TextBox();
            this.txtTelefonoEmp = new System.Windows.Forms.TextBox();
            this.dtpFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.btnNuevoEmpleado = new System.Windows.Forms.Button();
            this.btnGuardarEmpleado = new System.Windows.Forms.Button();
            this.btnEditarEmpleado = new System.Windows.Forms.Button();
            this.btnEliminarEmpleado = new System.Windows.Forms.Button();
            this.btnCancelarEmpleado = new System.Windows.Forms.Button();

            // Inicializar controles VUELOS
            this.lblIdVuelo = new System.Windows.Forms.Label();
            this.lblNumeroVuelo = new System.Windows.Forms.Label();
            this.lblOrigen = new System.Windows.Forms.Label();
            this.lblFechaSalida = new System.Windows.Forms.Label();
            this.lblFechaIngresa = new System.Windows.Forms.Label();
            this.lblEstadoVuelo = new System.Windows.Forms.Label();
            this.lblPrecioBase = new System.Windows.Forms.Label();
            this.lblAvion = new System.Windows.Forms.Label();
            this.txtIdVuelo = new System.Windows.Forms.TextBox();
            this.txtNumeroVuelo = new System.Windows.Forms.TextBox();
            this.txtOrigen = new System.Windows.Forms.TextBox();
            this.dtpFechaSalida = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaIngresa = new System.Windows.Forms.DateTimePicker();
            this.cmbEstadoVuelo = new System.Windows.Forms.ComboBox();
            this.txtPrecioBase = new System.Windows.Forms.TextBox();
            this.cmbAvion = new System.Windows.Forms.ComboBox();
            this.btnNuevoVuelo = new System.Windows.Forms.Button();
            this.btnGuardarVuelo = new System.Windows.Forms.Button();
            this.btnEditarVuelo = new System.Windows.Forms.Button();
            this.btnEliminarVuelo = new System.Windows.Forms.Button();
            this.btnCancelarVuelo = new System.Windows.Forms.Button();

            // Inicializar controles BOLETOS
            this.lblIdBoleto = new System.Windows.Forms.Label();
            this.lblPasajeroBoleto = new System.Windows.Forms.Label();
            this.lblVueloBoleto = new System.Windows.Forms.Label();
            this.lblAsiento = new System.Windows.Forms.Label();
            this.lblClase = new System.Windows.Forms.Label();
            this.lblPrecioBoleto = new System.Windows.Forms.Label();
            this.lblEstadoBoleto = new System.Windows.Forms.Label();
            this.txtIdBoleto = new System.Windows.Forms.TextBox();
            this.cmbPasajeroBoleto = new System.Windows.Forms.ComboBox();
            this.cmbVueloBoleto = new System.Windows.Forms.ComboBox();
            this.txtAsiento = new System.Windows.Forms.TextBox();
            this.txtClase = new System.Windows.Forms.TextBox();
            this.txtPrecioBoleto = new System.Windows.Forms.TextBox();
            this.cmbEstadoBoleto = new System.Windows.Forms.ComboBox();
            this.btnNuevoBoleto = new System.Windows.Forms.Button();
            this.btnGuardarBoleto = new System.Windows.Forms.Button();
            this.btnEditarBoleto = new System.Windows.Forms.Button();
            this.btnEliminarBoleto = new System.Windows.Forms.Button();
            this.btnCancelarBoleto = new System.Windows.Forms.Button();

            // Inicializar controles RESERVAS
            this.lblIdReserva = new System.Windows.Forms.Label();
            this.lblPasajeroReserva = new System.Windows.Forms.Label();
            this.lblVueloReserva = new System.Windows.Forms.Label();
            this.lblPrecioReserva = new System.Windows.Forms.Label();
            this.lblFechaReserva = new System.Windows.Forms.Label();
            this.lblEstadoReserva = new System.Windows.Forms.Label();
            this.txtIdReserva = new System.Windows.Forms.TextBox();
            this.cmbPasajeroReserva = new System.Windows.Forms.ComboBox();
            this.cmbVueloReserva = new System.Windows.Forms.ComboBox();
            this.txtPrecioReserva = new System.Windows.Forms.TextBox();
            this.dtpFechaReserva = new System.Windows.Forms.DateTimePicker();
            this.cmbEstadoReserva = new System.Windows.Forms.ComboBox();
            this.btnNuevoReserva = new System.Windows.Forms.Button();
            this.btnGuardarReserva = new System.Windows.Forms.Button();
            this.btnEditarReserva = new System.Windows.Forms.Button();
            this.btnEliminarReserva = new System.Windows.Forms.Button();
            this.btnCancelarReserva = new System.Windows.Forms.Button();

            // Inicializar controles EMPLEADO_VUELO
            this.lblIdEV = new System.Windows.Forms.Label();
            this.lblEmpleadoEV = new System.Windows.Forms.Label();
            this.lblVueloEV = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();
            this.lblFechaAsignacion = new System.Windows.Forms.Label();
            this.txtIdEV = new System.Windows.Forms.TextBox();
            this.cmbEmpleadoEV = new System.Windows.Forms.ComboBox();
            this.cmbVueloEV = new System.Windows.Forms.ComboBox();
            this.txtRol = new System.Windows.Forms.TextBox();
            this.dtpFechaAsignacion = new System.Windows.Forms.DateTimePicker();
            this.btnNuevoEV = new System.Windows.Forms.Button();
            this.btnGuardarEV = new System.Windows.Forms.Button();
            this.btnEditarEV = new System.Windows.Forms.Button();
            this.btnEliminarEV = new System.Windows.Forms.Button();
            this.btnCancelarEV = new System.Windows.Forms.Button();

            // Configuración del TabControl
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Controls.Add(this.tabPasajeros);
            this.tabControl1.Controls.Add(this.tabAviones);
            this.tabControl1.Controls.Add(this.tabEmpleados);
            this.tabControl1.Controls.Add(this.tabVuelos);
            this.tabControl1.Controls.Add(this.tabBoletos);
            this.tabControl1.Controls.Add(this.tabReservas);
            this.tabControl1.Controls.Add(this.tabEmpleadoVuelo);

            // Tab Pages
            this.tabPasajeros.Text = "Pasajeros";
            this.tabAviones.Text = "Aviones";
            this.tabEmpleados.Text = "Empleados";
            this.tabVuelos.Text = "Vuelos";
            this.tabBoletos.Text = "Boletos";
            this.tabReservas.Text = "Reservas";
            this.tabEmpleadoVuelo.Text = "Empleados - Vuelos";

            // Agregar DataGridViews a cada tab
            this.dgvPasajeros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPasajeros.Controls.Add(this.dgvPasajeros);

            this.dgvAviones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabAviones.Controls.Add(this.dgvAviones);

            this.dgvEmpleados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabEmpleados.Controls.Add(this.dgvEmpleados);

            this.dgvVuelos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabVuelos.Controls.Add(this.dgvVuelos);

            this.dgvBoletos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabBoletos.Controls.Add(this.dgvBoletos);

            this.dgvReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReservas.Controls.Add(this.dgvReservas);

            this.dgvEmpleadoVuelo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabEmpleadoVuelo.Controls.Add(this.dgvEmpleadoVuelo);

            // Configuración del formulario
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Sistema de Gestión Aerolínea - CRUD Completo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}


