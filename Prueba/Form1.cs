using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace Prueba
{
    public partial class Form1 : Form
    {
        // ============================================================
        // CONFIGURACIÓN DE SUPABASE - SESSION POOLER (IPv4)
        // ============================================================

        // 🔥 IMPORTANTE: Reemplaza estos valores con los de tu proyecto
        private const string SUPABASE_HOST = "aws-1-us-west-2.pooler.supabase.com"; // ← Cambia según tu región
        private const string SUPABASE_DATABASE = "postgres";
        private const string SUPABASE_USER = "postgres.zcjaezblgcpryelheyoc"; // ← Cambia por tu usuario
        private const string SUPABASE_PASSWORD = "2788218@clases"; // ← Tu contraseña
        private const int SUPABASE_PORT = 5432;

        // Cadena de conexión con Session Pooler (IPv4)
        private static readonly string CONNECTION_STRING =
            $"Host={SUPABASE_HOST};Port={SUPABASE_PORT};Database={SUPABASE_DATABASE};Username={SUPABASE_USER};Password={SUPABASE_PASSWORD};SSL Mode=Require;Trust Server Certificate=true;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Probar conexión primero
            if (!ProbarConexion())
            {
                MessageBox.Show(
                    "❌ No se pudo conectar a Supabase.\n\n" +
                    "Verifica que:\n" +
                    "1. El host del pooler sea correcto (ej: aws-us-east-1.pooler.supabase.com)\n" +
                    "2. El usuario sea 'postgres.[tu-proyecto]'\n" +
                    "3. La contraseña sea correcta",
                    "Error de Conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Si la conexión es exitosa, cargar todos los datos
            CargarPasajeros();
            CargarAviones();
            CargarEmpleados();
            CargarVuelos();
            CargarBoletos();
            CargarReservas();
            CargarEmpleadoVuelo();

            // Configurar estados iniciales de botones
            ConfigurarEstadoBotonesPasajero(false);
            ConfigurarEstadoBotonesAvion(false);
            ConfigurarEstadoBotonesEmpleado(false);
            ConfigurarEstadoBotonesVuelo(false);
            ConfigurarEstadoBotonesBoleto(false);
            ConfigurarEstadoBotonesReserva(false);
            ConfigurarEstadoBotonesEmpleadoVuelo(false);
        }

        // ============================================================
        // MÉTODOS DE CONEXIÓN A SUPABASE
        // ============================================================

        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(CONNECTION_STRING);
        }

        private DataTable ExecuteQuery(string query, NpgsqlParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();
            using (NpgsqlConnection conn = GetConnection())
            using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dataTable);
                }
            }
            return dataTable;
        }

        private int ExecuteNonQuery(string query, NpgsqlParameter[] parameters = null)
        {
            using (NpgsqlConnection conn = GetConnection())
            using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private object ExecuteScalar(string query, NpgsqlParameter[] parameters = null)
        {
            using (NpgsqlConnection conn = GetConnection())
            using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        private bool ProbarConexion()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    MessageBox.Show($"✅ Conexión exitosa a Supabase!\n\nHost: {SUPABASE_HOST}\nUsuario: {SUPABASE_USER}",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error de conexión:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ============================================================
        // CRUD - PASAJEROS
        // ============================================================

        private void CargarPasajeros()
        {
            try
            {
                string query = "SELECT * FROM pasajero ORDER BY id_pasajero";
                DataTable dt = ExecuteQuery(query);
                dgvPasajeros.DataSource = dt;dgvPasajeros.DataSource = dt;
                ConfigurarColumnasPasajero();
            }   
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar pasajeros: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasPasajero()
        {
            if (dgvPasajeros.Columns.Count > 0)
            {
                dgvPasajeros.Columns["id_pasajero"].HeaderText = "ID";
                dgvPasajeros.Columns["nombres"].HeaderText = "Nombres";
                dgvPasajeros.Columns["apellidos"].HeaderText = "Apellidos";
                dgvPasajeros.Columns["tipo_documento"].HeaderText = "Tipo Doc.";
                dgvPasajeros.Columns["nume_documento"].HeaderText = "N° Documento";
                dgvPasajeros.Columns["email"].HeaderText = "Email";
                dgvPasajeros.Columns["telefono"].HeaderText = "Teléfono";
                foreach (DataGridViewColumn col in dgvPasajeros.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void LimpiarCamposPasajero()
        {
            txtIdPasajero.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtTipoDoc.Clear();
            txtNumDoc.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            txtBuscarPasajero.Clear();
        }

        private void ConfigurarEstadoBotonesPasajero(bool editMode)
        {
            btnNuevoPasajero.Enabled = !editMode;
            btnGuardarPasajero.Enabled = editMode;
            btnEditarPasajero.Enabled = !editMode && dgvPasajeros.SelectedRows.Count > 0;
            btnEliminarPasajero.Enabled = !editMode && dgvPasajeros.SelectedRows.Count > 0;
            btnCancelarPasajero.Enabled = editMode;
            btnBuscarPasajero.Enabled = !editMode;
            txtBuscarPasajero.Enabled = !editMode;
            HabilitarCamposPasajero(editMode);
        }

        private void HabilitarCamposPasajero(bool enable)
        {
            txtNombres.Enabled = enable;
            txtApellidos.Enabled = enable;
            txtTipoDoc.Enabled = enable;
            txtNumDoc.Enabled = enable;
            txtEmail.Enabled = enable;
            txtTelefono.Enabled = enable;
        }

        private void btnNuevoPasajero_Click(object sender, EventArgs e)
        {
            LimpiarCamposPasajero();
            ConfigurarEstadoBotonesPasajero(true);
            txtNombres.Focus();
        }

        private void btnGuardarPasajero_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(txtNombres.Text))
                    throw new Exception("El campo Nombres es obligatorio.");
                if (string.IsNullOrWhiteSpace(txtApellidos.Text))
                    throw new Exception("El campo Apellidos es obligatorio.");
                if (string.IsNullOrWhiteSpace(txtTipoDoc.Text))
                    throw new Exception("El campo Tipo Documento es obligatorio.");
                if (string.IsNullOrWhiteSpace(txtNumDoc.Text))
                    throw new Exception("El campo Número Documento es obligatorio.");

                if (!string.IsNullOrEmpty(txtEmail.Text) && !EsEmailValido(txtEmail.Text))
                    throw new Exception("El formato del email no es válido.");

                if (string.IsNullOrEmpty(txtIdPasajero.Text)) // NUEVO
                {
                    string query = @"
                        INSERT INTO pasajero (nombres, apellidos, tipo_documento, nume_documento, email, telefono)
                        VALUES (@nombres, @apellidos, @tipoDoc, @numDoc, @email, @telefono)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombres", txtNombres.Text.Trim()),
                        new NpgsqlParameter("@apellidos", txtApellidos.Text.Trim()),
                        new NpgsqlParameter("@tipoDoc", txtTipoDoc.Text.Trim()),
                        new NpgsqlParameter("@numDoc", txtNumDoc.Text.Trim()),
                        new NpgsqlParameter("@email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()),
                        new NpgsqlParameter("@telefono", string.IsNullOrEmpty(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim())
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Pasajero guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // EDITAR
                {
                    string query = @"
                        UPDATE pasajero 
                        SET nombres = @nombres, apellidos = @apellidos, tipo_documento = @tipoDoc,
                            nume_documento = @numDoc, email = @email, telefono = @telefono
                        WHERE id_pasajero = @id";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", Convert.ToInt32(txtIdPasajero.Text)),
                        new NpgsqlParameter("@nombres", txtNombres.Text.Trim()),
                        new NpgsqlParameter("@apellidos", txtApellidos.Text.Trim()),
                        new NpgsqlParameter("@tipoDoc", txtTipoDoc.Text.Trim()),
                        new NpgsqlParameter("@numDoc", txtNumDoc.Text.Trim()),
                        new NpgsqlParameter("@email", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()),
                        new NpgsqlParameter("@telefono", string.IsNullOrEmpty(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim())
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Pasajero actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarPasajeros();
                LimpiarCamposPasajero();
                ConfigurarEstadoBotonesPasajero(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarPasajero_Click(object sender, EventArgs e)
        {
            if (dgvPasajeros.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvPasajeros.SelectedRows[0];
                txtIdPasajero.Text = row.Cells["id_pasajero"].Value.ToString();
                txtNombres.Text = row.Cells["nombres"].Value.ToString();
                txtApellidos.Text = row.Cells["apellidos"].Value.ToString();
                txtTipoDoc.Text = row.Cells["tipo_documento"].Value.ToString();
                txtNumDoc.Text = row.Cells["nume_documento"].Value.ToString();
                txtEmail.Text = row.Cells["email"].Value?.ToString();
                txtTelefono.Text = row.Cells["telefono"].Value?.ToString();

                ConfigurarEstadoBotonesPasajero(true);
            }
        }

        private void btnEliminarPasajero_Click(object sender, EventArgs e)
        {
            if (dgvPasajeros.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("¿Está seguro de eliminar este pasajero?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvPasajeros.SelectedRows[0].Cells["id_pasajero"].Value);

                        // Verificar si tiene boletos o reservas
                        string checkQuery = @"
                            SELECT COUNT(*) FROM boletos WHERE id_pasajero = @id
                            UNION ALL
                            SELECT COUNT(*) FROM reserva WHERE id_pasajero = @id";

                        NpgsqlParameter[] checkParams = new NpgsqlParameter[] { new NpgsqlParameter("@id", id) };
                        DataTable dt = ExecuteQuery(checkQuery, checkParams);

                        foreach (DataRow row in dt.Rows)
                        {
                            if (Convert.ToInt32(row[0]) > 0)
                            {
                                MessageBox.Show("No se puede eliminar porque tiene boletos o reservas asociados.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        string query = "DELETE FROM pasajero WHERE id_pasajero = @id";
                        ExecuteNonQuery(query, checkParams);
                        MessageBox.Show("Pasajero eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarPasajeros();
                        LimpiarCamposPasajero();
                        ConfigurarEstadoBotonesPasajero(false);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancelarPasajero_Click(object sender, EventArgs e)
        {
            LimpiarCamposPasajero();
            ConfigurarEstadoBotonesPasajero(false);
        }

        private void btnBuscarPasajero_Click(object sender, EventArgs e)
        {
            string search = txtBuscarPasajero.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                CargarPasajeros();
                return;
            }

            try
            {
                string query = @"
                    SELECT * FROM pasajero 
                    WHERE nombres ILIKE @search OR apellidos ILIKE @search 
                    OR nume_documento ILIKE @search OR email ILIKE @search";

                NpgsqlParameter[] parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@search", $"%{search}%")
                };

                DataTable dt = ExecuteQuery(query, parameters);
                dgvPasajeros.DataSource = dt;
                ConfigurarColumnasPasajero();

                if (dt.Rows.Count == 0)
                    MessageBox.Show("No se encontraron resultados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPasajeros_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPasajeros.SelectedRows.Count > 0)
            {
                ConfigurarEstadoBotonesPasajero(false);
            }
        }

        private bool EsEmailValido(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // ============================================================
        // CRUD - AVIONES
        // ============================================================

        private void CargarAviones()
        {
            try
            {
                string query = "SELECT * FROM avion ORDER BY id_avion";
                DataTable dt = ExecuteQuery(query);
                dgvAviones.DataSource = dt;
                ConfigurarColumnasAvion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar aviones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasAvion()
        {
            if (dgvAviones.Columns.Count > 0)
            {
                dgvAviones.Columns["id_avion"].HeaderText = "ID";
                dgvAviones.Columns["matricula"].HeaderText = "Matrícula";
                dgvAviones.Columns["modelo"].HeaderText = "Modelo";
                dgvAviones.Columns["fabricante"].HeaderText = "Fabricante";
                dgvAviones.Columns["capacidad_total"].HeaderText = "Capacidad";
                dgvAviones.Columns["aerolina"].HeaderText = "Aerolínea";
                foreach (DataGridViewColumn col in dgvAviones.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void LimpiarCamposAvion()
        {
            txtIdAvion.Clear();
            txtMatricula.Clear();
            txtModelo.Clear();
            txtFabricante.Clear();
            txtCapacidad.Clear();
            txtAerolina.Clear();
        }

        private void ConfigurarEstadoBotonesAvion(bool editMode)
        {
            btnNuevoAvion.Enabled = !editMode;
            btnGuardarAvion.Enabled = editMode;
            btnEditarAvion.Enabled = !editMode && dgvAviones.SelectedRows.Count > 0;
            btnEliminarAvion.Enabled = !editMode && dgvAviones.SelectedRows.Count > 0;
            btnCancelarAvion.Enabled = editMode;
            HabilitarCamposAvion(editMode);
        }

        private void HabilitarCamposAvion(bool enable)
        {
            txtMatricula.Enabled = enable;
            txtModelo.Enabled = enable;
            txtFabricante.Enabled = enable;
            txtCapacidad.Enabled = enable;
            txtAerolina.Enabled = enable;
        }

        private void btnNuevoAvion_Click(object sender, EventArgs e)
        {
            LimpiarCamposAvion();
            ConfigurarEstadoBotonesAvion(true);
            txtMatricula.Focus();
        }

        private void btnGuardarAvion_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMatricula.Text))
                    throw new Exception("La matrícula es obligatoria.");
                if (string.IsNullOrWhiteSpace(txtModelo.Text))
                    throw new Exception("El modelo es obligatorio.");
                if (string.IsNullOrWhiteSpace(txtCapacidad.Text))
                    throw new Exception("La capacidad es obligatoria.");
                if (!int.TryParse(txtCapacidad.Text, out int capacidad))
                    throw new Exception("La capacidad debe ser un número válido.");

                if (string.IsNullOrEmpty(txtIdAvion.Text))
                {
                    string query = @"
                        INSERT INTO avion (matricula, modelo, fabricante, capacidad_total, aerolina)
                        VALUES (@matricula, @modelo, @fabricante, @capacidad, @aerolina)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@matricula", txtMatricula.Text.Trim()),
                        new NpgsqlParameter("@modelo", txtModelo.Text.Trim()),
                        new NpgsqlParameter("@fabricante", string.IsNullOrEmpty(txtFabricante.Text) ? (object)DBNull.Value : txtFabricante.Text.Trim()),
                        new NpgsqlParameter("@capacidad", capacidad),
                        new NpgsqlParameter("@aerolina", string.IsNullOrEmpty(txtAerolina.Text) ? (object)DBNull.Value : txtAerolina.Text.Trim())
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Avión guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string query = @"
                        UPDATE avion 
                        SET matricula = @matricula, modelo = @modelo, fabricante = @fabricante,
                            capacidad_total = @capacidad, aerolina = @aerolina
                        WHERE id_avion = @id";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", Convert.ToInt32(txtIdAvion.Text)),
                        new NpgsqlParameter("@matricula", txtMatricula.Text.Trim()),
                        new NpgsqlParameter("@modelo", txtModelo.Text.Trim()),
                        new NpgsqlParameter("@fabricante", string.IsNullOrEmpty(txtFabricante.Text) ? (object)DBNull.Value : txtFabricante.Text.Trim()),
                        new NpgsqlParameter("@capacidad", capacidad),
                        new NpgsqlParameter("@aerolina", string.IsNullOrEmpty(txtAerolina.Text) ? (object)DBNull.Value : txtAerolina.Text.Trim())
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Avión actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarAviones();
                LimpiarCamposAvion();
                ConfigurarEstadoBotonesAvion(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarAvion_Click(object sender, EventArgs e)
        {
            if (dgvAviones.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvAviones.SelectedRows[0];
                txtIdAvion.Text = row.Cells["id_avion"].Value.ToString();
                txtMatricula.Text = row.Cells["matricula"].Value.ToString();
                txtModelo.Text = row.Cells["modelo"].Value.ToString();
                txtFabricante.Text = row.Cells["fabricante"].Value?.ToString();
                txtCapacidad.Text = row.Cells["capacidad_total"].Value.ToString();
                txtAerolina.Text = row.Cells["aerolina"].Value?.ToString();

                ConfigurarEstadoBotonesAvion(true);
            }
        }

        private void btnEliminarAvion_Click(object sender, EventArgs e)
        {
            if (dgvAviones.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("¿Está seguro de eliminar este avión?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvAviones.SelectedRows[0].Cells["id_avion"].Value);

                        // Verificar si tiene vuelos asociados
                        string checkQuery = "SELECT COUNT(*) FROM vuelo WHERE id_avion = @id";
                        NpgsqlParameter[] checkParams = new NpgsqlParameter[] { new NpgsqlParameter("@id", id) };
                        int count = Convert.ToInt32(ExecuteScalar(checkQuery, checkParams));

                        if (count > 0)
                        {
                            MessageBox.Show("No se puede eliminar porque tiene vuelos asociados.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string query = "DELETE FROM avion WHERE id_avion = @id";
                        ExecuteNonQuery(query, checkParams);
                        MessageBox.Show("Avión eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarAviones();
                        LimpiarCamposAvion();
                        ConfigurarEstadoBotonesAvion(false);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancelarAvion_Click(object sender, EventArgs e)
        {
            LimpiarCamposAvion();
            ConfigurarEstadoBotonesAvion(false);
        }

        private void dgvAviones_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAviones.SelectedRows.Count > 0)
            {
                ConfigurarEstadoBotonesAvion(false);
            }
        }

        // ============================================================
        // CRUD - EMPLEADOS
        // ============================================================

        private void CargarEmpleados()
        {
            try
            {
                string query = "SELECT * FROM empleados ORDER BY id_empleado";
                DataTable dt = ExecuteQuery(query);
                dgvEmpleados.DataSource = dt;
                ConfigurarColumnasEmpleado();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empleados: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasEmpleado()
        {
            if (dgvEmpleados.Columns.Count > 0)
            {
                dgvEmpleados.Columns["id_empleado"].HeaderText = "ID";
                dgvEmpleados.Columns["nombres"].HeaderText = "Nombres";
                dgvEmpleados.Columns["apellidos"].HeaderText = "Apellidos";
                dgvEmpleados.Columns["cargo"].HeaderText = "Cargo";
                dgvEmpleados.Columns["telefono"].HeaderText = "Teléfono";
                dgvEmpleados.Columns["fecha_ingreso"].HeaderText = "Fecha Ingreso";
                dgvEmpleados.Columns["estado"].HeaderText = "Estado";
                foreach (DataGridViewColumn col in dgvEmpleados.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void LimpiarCamposEmpleado()
        {
            txtIdEmpleado.Clear();
            txtNombresEmp.Clear();
            txtApellidosEmp.Clear();
            txtCargo.Clear();
            txtTelefonoEmp.Clear();
            dtpFechaIngreso.Value = DateTime.Now;
            cmbEstado.SelectedIndex = 0;
        }

        private void ConfigurarEstadoBotonesEmpleado(bool editMode)
        {
            btnNuevoEmpleado.Enabled = !editMode;
            btnGuardarEmpleado.Enabled = editMode;
            btnEditarEmpleado.Enabled = !editMode && dgvEmpleados.SelectedRows.Count > 0;
            btnEliminarEmpleado.Enabled = !editMode && dgvEmpleados.SelectedRows.Count > 0;
            btnCancelarEmpleado.Enabled = editMode;
            HabilitarCamposEmpleado(editMode);
        }

        private void HabilitarCamposEmpleado(bool enable)
        {
            txtNombresEmp.Enabled = enable;
            txtApellidosEmp.Enabled = enable;
            txtCargo.Enabled = enable;
            txtTelefonoEmp.Enabled = enable;
            dtpFechaIngreso.Enabled = enable;
            cmbEstado.Enabled = enable;
        }

        private void btnNuevoEmpleado_Click(object sender, EventArgs e)
        {
            LimpiarCamposEmpleado();
            ConfigurarEstadoBotonesEmpleado(true);
            txtNombresEmp.Focus();
        }

        private void btnGuardarEmpleado_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombresEmp.Text))
                    throw new Exception("El campo Nombres es obligatorio.");
                if (string.IsNullOrWhiteSpace(txtApellidosEmp.Text))
                    throw new Exception("El campo Apellidos es obligatorio.");

                if (string.IsNullOrEmpty(txtIdEmpleado.Text))
                {
                    string query = @"
                        INSERT INTO empleados (nombres, apellidos, cargo, telefono, fecha_ingreso, estado)
                        VALUES (@nombres, @apellidos, @cargo, @telefono, @fechaIngreso, @estado)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@nombres", txtNombresEmp.Text.Trim()),
                        new NpgsqlParameter("@apellidos", txtApellidosEmp.Text.Trim()),
                        new NpgsqlParameter("@cargo", string.IsNullOrEmpty(txtCargo.Text) ? (object)DBNull.Value : txtCargo.Text.Trim()),
                        new NpgsqlParameter("@telefono", string.IsNullOrEmpty(txtTelefonoEmp.Text) ? (object)DBNull.Value : txtTelefonoEmp.Text.Trim()),
                        new NpgsqlParameter("@fechaIngreso", dtpFechaIngreso.Value),
                        new NpgsqlParameter("@estado", cmbEstado.SelectedItem?.ToString() ?? "Activo")
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Empleado guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string query = @"
                        UPDATE empleados 
                        SET nombres = @nombres, apellidos = @apellidos, cargo = @cargo,
                            telefono = @telefono, fecha_ingreso = @fechaIngreso, estado = @estado
                        WHERE id_empleado = @id";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", Convert.ToInt32(txtIdEmpleado.Text)),
                        new NpgsqlParameter("@nombres", txtNombresEmp.Text.Trim()),
                        new NpgsqlParameter("@apellidos", txtApellidosEmp.Text.Trim()),
                        new NpgsqlParameter("@cargo", string.IsNullOrEmpty(txtCargo.Text) ? (object)DBNull.Value : txtCargo.Text.Trim()),
                        new NpgsqlParameter("@telefono", string.IsNullOrEmpty(txtTelefonoEmp.Text) ? (object)DBNull.Value : txtTelefonoEmp.Text.Trim()),
                        new NpgsqlParameter("@fechaIngreso", dtpFechaIngreso.Value),
                        new NpgsqlParameter("@estado", cmbEstado.SelectedItem?.ToString() ?? "Activo")
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Empleado actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarEmpleados();
                LimpiarCamposEmpleado();
                ConfigurarEstadoBotonesEmpleado(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarEmpleado_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvEmpleados.SelectedRows[0];
                txtIdEmpleado.Text = row.Cells["id_empleado"].Value.ToString();
                txtNombresEmp.Text = row.Cells["nombres"].Value.ToString();
                txtApellidosEmp.Text = row.Cells["apellidos"].Value.ToString();
                txtCargo.Text = row.Cells["cargo"].Value?.ToString();
                txtTelefonoEmp.Text = row.Cells["telefono"].Value?.ToString();
                if (row.Cells["fecha_ingreso"].Value != DBNull.Value)
                    dtpFechaIngreso.Value = Convert.ToDateTime(row.Cells["fecha_ingreso"].Value);
                cmbEstado.SelectedItem = row.Cells["estado"].Value?.ToString() ?? "Activo";

                ConfigurarEstadoBotonesEmpleado(true);
            }
        }

        private void btnEliminarEmpleado_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("¿Está seguro de eliminar este empleado?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvEmpleados.SelectedRows[0].Cells["id_empleado"].Value);

                        string checkQuery = "SELECT COUNT(*) FROM empleado_vuelo WHERE id_empleado = @id";
                        NpgsqlParameter[] checkParams = new NpgsqlParameter[] { new NpgsqlParameter("@id", id) };
                        int count = Convert.ToInt32(ExecuteScalar(checkQuery, checkParams));

                        if (count > 0)
                        {
                            MessageBox.Show("No se puede eliminar porque tiene vuelos asignados.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string query = "DELETE FROM empleados WHERE id_empleado = @id";
                        ExecuteNonQuery(query, checkParams);
                        MessageBox.Show("Empleado eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarEmpleados();
                        LimpiarCamposEmpleado();
                        ConfigurarEstadoBotonesEmpleado(false);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancelarEmpleado_Click(object sender, EventArgs e)
        {
            LimpiarCamposEmpleado();
            ConfigurarEstadoBotonesEmpleado(false);
        }

        private void dgvEmpleados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmpleados.SelectedRows.Count > 0)
            {
                ConfigurarEstadoBotonesEmpleado(false);
            }
        }

        // ============================================================
        // CRUD - VUELOS
        // ============================================================

        private void CargarVuelos()
        {
            try
            {
                string query = @"
                    SELECT v.*, a.matricula as avion_matricula 
                    FROM vuelo v 
                    LEFT JOIN avion a ON v.id_avion = a.id_avion 
                    ORDER BY v.id_vuelo";
                DataTable dt = ExecuteQuery(query);
                dgvVuelos.DataSource = dt;
                ConfigurarColumnasVuelo();
                CargarComboAviones();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar vuelos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasVuelo()
        {
            if (dgvVuelos.Columns.Count > 0)
            {
                dgvVuelos.Columns["id_vuelo"].HeaderText = "ID";
                dgvVuelos.Columns["numero_vuelo"].HeaderText = "N° Vuelo";
                dgvVuelos.Columns["id_origen"].HeaderText = "Origen";
                dgvVuelos.Columns["fecha_salida"].HeaderText = "Fecha Salida";
                dgvVuelos.Columns["fecha_ingresa"].HeaderText = "Fecha Ingresa";
                dgvVuelos.Columns["estado"].HeaderText = "Estado";
                dgvVuelos.Columns["precio_base"].HeaderText = "Precio Base";
                dgvVuelos.Columns["avion_matricula"].HeaderText = "Avión";
                if (dgvVuelos.Columns.Contains("id_avion"))
                    dgvVuelos.Columns["id_avion"].Visible = false;
                foreach (DataGridViewColumn col in dgvVuelos.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void CargarComboAviones()
        {
            try
            {
                string query = "SELECT id_avion, matricula FROM avion ORDER BY matricula";
                DataTable dt = ExecuteQuery(query);
                cmbAvion.DataSource = dt;
                cmbAvion.DisplayMember = "matricula";
                cmbAvion.ValueMember = "id_avion";
                cmbAvion.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar aviones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCamposVuelo()
        {
            txtIdVuelo.Clear();
            txtNumeroVuelo.Clear();
            txtOrigen.Clear();
            dtpFechaSalida.Value = DateTime.Now;
            dtpFechaIngresa.Value = DateTime.Now;
            cmbEstadoVuelo.SelectedIndex = 0;
            txtPrecioBase.Clear();
            cmbAvion.SelectedIndex = -1;
        }

        private void ConfigurarEstadoBotonesVuelo(bool editMode)
        {
            btnNuevoVuelo.Enabled = !editMode;
            btnGuardarVuelo.Enabled = editMode;
            btnEditarVuelo.Enabled = !editMode && dgvVuelos.SelectedRows.Count > 0;
            btnEliminarVuelo.Enabled = !editMode && dgvVuelos.SelectedRows.Count > 0;
            btnCancelarVuelo.Enabled = editMode;
            HabilitarCamposVuelo(editMode);
        }

        private void HabilitarCamposVuelo(bool enable)
        {
            txtNumeroVuelo.Enabled = enable;
            txtOrigen.Enabled = enable;
            dtpFechaSalida.Enabled = enable;
            dtpFechaIngresa.Enabled = enable;
            cmbEstadoVuelo.Enabled = enable;
            txtPrecioBase.Enabled = enable;
            cmbAvion.Enabled = enable;
        }

        private void btnNuevoVuelo_Click(object sender, EventArgs e)
        {
            LimpiarCamposVuelo();
            ConfigurarEstadoBotonesVuelo(true);
            txtNumeroVuelo.Focus();
        }

        private void btnGuardarVuelo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNumeroVuelo.Text))
                    throw new Exception("El número de vuelo es obligatorio.");
                if (string.IsNullOrWhiteSpace(txtOrigen.Text))
                    throw new Exception("El origen es obligatorio.");
                if (!decimal.TryParse(txtPrecioBase.Text, out decimal precio))
                    throw new Exception("El precio base debe ser un número válido.");

                if (string.IsNullOrEmpty(txtIdVuelo.Text))
                {
                    string query = @"
                        INSERT INTO vuelo (numero_vuelo, id_origen, fecha_salida, fecha_ingresa, 
                                          id_avion, estado, precio_base)
                        VALUES (@numero, @origen, @fechaSalida, @fechaIngresa, 
                                @idAvion, @estado, @precio)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@numero", txtNumeroVuelo.Text.Trim()),
                        new NpgsqlParameter("@origen", txtOrigen.Text.Trim().ToUpper()),
                        new NpgsqlParameter("@fechaSalida", dtpFechaSalida.Value),
                        new NpgsqlParameter("@fechaIngresa", dtpFechaIngresa.Value),
                        new NpgsqlParameter("@idAvion", cmbAvion.SelectedValue != null ? (object)cmbAvion.SelectedValue : DBNull.Value),
                        new NpgsqlParameter("@estado", cmbEstadoVuelo.SelectedItem?.ToString() ?? "Programado"),
                        new NpgsqlParameter("@precio", precio)
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Vuelo guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string query = @"
                        UPDATE vuelo 
                        SET numero_vuelo = @numero, id_origen = @origen, fecha_salida = @fechaSalida,
                            fecha_ingresa = @fechaIngresa, id_avion = @idAvion, estado = @estado,
                            precio_base = @precio
                        WHERE id_vuelo = @id";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", Convert.ToInt32(txtIdVuelo.Text)),
                        new NpgsqlParameter("@numero", txtNumeroVuelo.Text.Trim()),
                        new NpgsqlParameter("@origen", txtOrigen.Text.Trim().ToUpper()),
                        new NpgsqlParameter("@fechaSalida", dtpFechaSalida.Value),
                        new NpgsqlParameter("@fechaIngresa", dtpFechaIngresa.Value),
                        new NpgsqlParameter("@idAvion", cmbAvion.SelectedValue != null ? (object)cmbAvion.SelectedValue : DBNull.Value),
                        new NpgsqlParameter("@estado", cmbEstadoVuelo.SelectedItem?.ToString() ?? "Programado"),
                        new NpgsqlParameter("@precio", precio)
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Vuelo actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarVuelos();
                LimpiarCamposVuelo();
                ConfigurarEstadoBotonesVuelo(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarVuelo_Click(object sender, EventArgs e)
        {
            if (dgvVuelos.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvVuelos.SelectedRows[0];
                txtIdVuelo.Text = row.Cells["id_vuelo"].Value.ToString();
                txtNumeroVuelo.Text = row.Cells["numero_vuelo"].Value.ToString();
                txtOrigen.Text = row.Cells["id_origen"].Value.ToString();
                if (row.Cells["fecha_salida"].Value != DBNull.Value)
                    dtpFechaSalida.Value = Convert.ToDateTime(row.Cells["fecha_salida"].Value);
                if (row.Cells["fecha_ingresa"].Value != DBNull.Value)
                    dtpFechaIngresa.Value = Convert.ToDateTime(row.Cells["fecha_ingresa"].Value);
                cmbEstadoVuelo.SelectedItem = row.Cells["estado"].Value?.ToString() ?? "Programado";
                txtPrecioBase.Text = row.Cells["precio_base"].Value?.ToString();

                if (row.Cells["id_avion"].Value != DBNull.Value)
                    cmbAvion.SelectedValue = Convert.ToInt32(row.Cells["id_avion"].Value);

                ConfigurarEstadoBotonesVuelo(true);
            }
        }

        private void btnEliminarVuelo_Click(object sender, EventArgs e)
        {
            if (dgvVuelos.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("¿Está seguro de eliminar este vuelo?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvVuelos.SelectedRows[0].Cells["id_vuelo"].Value);

                        // Verificar relaciones
                        string checkQuery = @"
                            SELECT COUNT(*) FROM boletos WHERE id_vuelo = @id
                            UNION ALL
                            SELECT COUNT(*) FROM reserva WHERE id_vuelo = @id
                            UNION ALL
                            SELECT COUNT(*) FROM empleado_vuelo WHERE id_vuelo = @id";

                        NpgsqlParameter[] checkParams = new NpgsqlParameter[] { new NpgsqlParameter("@id", id) };
                        DataTable dt = ExecuteQuery(checkQuery, checkParams);

                        foreach (DataRow row in dt.Rows)
                        {
                            if (Convert.ToInt32(row[0]) > 0)
                            {
                                MessageBox.Show("No se puede eliminar porque tiene boletos, reservas o empleados asignados.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        string query = "DELETE FROM vuelo WHERE id_vuelo = @id";
                        ExecuteNonQuery(query, checkParams);
                        MessageBox.Show("Vuelo eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarVuelos();
                        LimpiarCamposVuelo();
                        ConfigurarEstadoBotonesVuelo(false);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancelarVuelo_Click(object sender, EventArgs e)
        {
            LimpiarCamposVuelo();
            ConfigurarEstadoBotonesVuelo(false);
        }

        private void dgvVuelos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVuelos.SelectedRows.Count > 0)
            {
                ConfigurarEstadoBotonesVuelo(false);
            }
        }

        // ============================================================
        // CRUD - BOLETOS
        // ============================================================

        private void CargarBoletos()
        {
            try
            {
                string query = @"
                    SELECT b.*, p.nombres || ' ' || p.apellidos as pasajero_nombre,
                           v.numero_vuelo as vuelo_numero
                    FROM boletos b
                    LEFT JOIN pasajero p ON b.id_pasajero = p.id_pasajero
                    LEFT JOIN vuelo v ON b.id_vuelo = v.id_vuelo
                    ORDER BY b.id_boletos";
                DataTable dt = ExecuteQuery(query);
                dgvBoletos.DataSource = dt;
                ConfigurarColumnasBoleto();
                CargarCombosBoleto();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar boletos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasBoleto()
        {
            if (dgvBoletos.Columns.Count > 0)
            {
                dgvBoletos.Columns["id_boletos"].HeaderText = "ID";
                dgvBoletos.Columns["numero_asiento"].HeaderText = "Asiento";
                dgvBoletos.Columns["clase"].HeaderText = "Clase";
                dgvBoletos.Columns["precio"].HeaderText = "Precio";
                dgvBoletos.Columns["estado"].HeaderText = "Estado";
                dgvBoletos.Columns["pasajero_nombre"].HeaderText = "Pasajero";
                dgvBoletos.Columns["vuelo_numero"].HeaderText = "Vuelo";
                if (dgvBoletos.Columns.Contains("id_pasajero"))
                    dgvBoletos.Columns["id_pasajero"].Visible = false;
                if (dgvBoletos.Columns.Contains("id_vuelo"))
                    dgvBoletos.Columns["id_vuelo"].Visible = false;
                foreach (DataGridViewColumn col in dgvBoletos.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void CargarCombosBoleto()
        {
            try
            {
                string queryPasajeros = "SELECT id_pasajero, nombres || ' ' || apellidos as nombre_completo FROM pasajero ORDER BY nombre_completo";
                DataTable dtPasajeros = ExecuteQuery(queryPasajeros);
                cmbPasajeroBoleto.DataSource = dtPasajeros;
                cmbPasajeroBoleto.DisplayMember = "nombre_completo";
                cmbPasajeroBoleto.ValueMember = "id_pasajero";

                string queryVuelos = "SELECT id_vuelo, numero_vuelo FROM vuelo ORDER BY numero_vuelo";
                DataTable dtVuelos = ExecuteQuery(queryVuelos);
                cmbVueloBoleto.DataSource = dtVuelos;
                cmbVueloBoleto.DisplayMember = "numero_vuelo";
                cmbVueloBoleto.ValueMember = "id_vuelo";

                cmbPasajeroBoleto.SelectedIndex = -1;
                cmbVueloBoleto.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar combos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCamposBoleto()
        {
            txtIdBoleto.Clear();
            txtAsiento.Clear();
            txtClase.Clear();
            txtPrecioBoleto.Clear();
            cmbEstadoBoleto.SelectedIndex = 0;
            cmbPasajeroBoleto.SelectedIndex = -1;
            cmbVueloBoleto.SelectedIndex = -1;
        }

        private void ConfigurarEstadoBotonesBoleto(bool editMode)
        {
            btnNuevoBoleto.Enabled = !editMode;
            btnGuardarBoleto.Enabled = editMode;
            btnEditarBoleto.Enabled = !editMode && dgvBoletos.SelectedRows.Count > 0;
            btnEliminarBoleto.Enabled = !editMode && dgvBoletos.SelectedRows.Count > 0;
            btnCancelarBoleto.Enabled = editMode;
            HabilitarCamposBoleto(editMode);
        }

        private void HabilitarCamposBoleto(bool enable)
        {
            txtAsiento.Enabled = enable;
            txtClase.Enabled = enable;
            txtPrecioBoleto.Enabled = enable;
            cmbEstadoBoleto.Enabled = enable;
            cmbPasajeroBoleto.Enabled = enable;
            cmbVueloBoleto.Enabled = enable;
        }

        private void btnNuevoBoleto_Click(object sender, EventArgs e)
        {
            LimpiarCamposBoleto();
            ConfigurarEstadoBotonesBoleto(true);
            txtAsiento.Focus();
        }

        private void btnGuardarBoleto_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPasajeroBoleto.SelectedValue == null || Convert.ToInt32(cmbPasajeroBoleto.SelectedValue) == 0)
                    throw new Exception("Debe seleccionar un pasajero.");
                if (cmbVueloBoleto.SelectedValue == null || Convert.ToInt32(cmbVueloBoleto.SelectedValue) == 0)
                    throw new Exception("Debe seleccionar un vuelo.");
                if (string.IsNullOrWhiteSpace(txtAsiento.Text))
                    throw new Exception("El número de asiento es obligatorio.");
                if (string.IsNullOrWhiteSpace(txtClase.Text))
                    throw new Exception("La clase es obligatoria.");
                if (!decimal.TryParse(txtPrecioBoleto.Text, out decimal precio))
                    throw new Exception("El precio debe ser un número válido.");

                if (string.IsNullOrEmpty(txtIdBoleto.Text))
                {
                    string query = @"
                        INSERT INTO boletos (id_pasajero, id_vuelo, numero_asiento, clase, precio, estado)
                        VALUES (@idPasajero, @idVuelo, @asiento, @clase, @precio, @estado)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@idPasajero", Convert.ToInt32(cmbPasajeroBoleto.SelectedValue)),
                        new NpgsqlParameter("@idVuelo", Convert.ToInt32(cmbVueloBoleto.SelectedValue)),
                        new NpgsqlParameter("@asiento", txtAsiento.Text.Trim()),
                        new NpgsqlParameter("@clase", txtClase.Text.Trim()),
                        new NpgsqlParameter("@precio", precio),
                        new NpgsqlParameter("@estado", cmbEstadoBoleto.SelectedItem?.ToString() ?? "Activo")
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Boleto guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string query = @"
                        UPDATE boletos 
                        SET id_pasajero = @idPasajero, id_vuelo = @idVuelo, numero_asiento = @asiento,
                            clase = @clase, precio = @precio, estado = @estado
                        WHERE id_boletos = @id";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", Convert.ToInt32(txtIdBoleto.Text)),
                        new NpgsqlParameter("@idPasajero", Convert.ToInt32(cmbPasajeroBoleto.SelectedValue)),
                        new NpgsqlParameter("@idVuelo", Convert.ToInt32(cmbVueloBoleto.SelectedValue)),
                        new NpgsqlParameter("@asiento", txtAsiento.Text.Trim()),
                        new NpgsqlParameter("@clase", txtClase.Text.Trim()),
                        new NpgsqlParameter("@precio", precio),
                        new NpgsqlParameter("@estado", cmbEstadoBoleto.SelectedItem?.ToString() ?? "Activo")
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Boleto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarBoletos();
                LimpiarCamposBoleto();
                ConfigurarEstadoBotonesBoleto(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarBoleto_Click(object sender, EventArgs e)
        {
            if (dgvBoletos.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvBoletos.SelectedRows[0];
                txtIdBoleto.Text = row.Cells["id_boletos"].Value.ToString();
                txtAsiento.Text = row.Cells["numero_asiento"].Value.ToString();
                txtClase.Text = row.Cells["clase"].Value.ToString();
                txtPrecioBoleto.Text = row.Cells["precio"].Value.ToString();
                cmbEstadoBoleto.SelectedItem = row.Cells["estado"].Value?.ToString() ?? "Activo";

                if (row.Cells["id_pasajero"].Value != DBNull.Value)
                    cmbPasajeroBoleto.SelectedValue = Convert.ToInt32(row.Cells["id_pasajero"].Value);
                if (row.Cells["id_vuelo"].Value != DBNull.Value)
                    cmbVueloBoleto.SelectedValue = Convert.ToInt32(row.Cells["id_vuelo"].Value);

                ConfigurarEstadoBotonesBoleto(true);
            }
        }

        private void btnEliminarBoleto_Click(object sender, EventArgs e)
        {
            if (dgvBoletos.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("¿Está seguro de eliminar este boleto?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvBoletos.SelectedRows[0].Cells["id_boletos"].Value);
                        string query = "DELETE FROM boletos WHERE id_boletos = @id";
                        NpgsqlParameter[] parameters = new NpgsqlParameter[] { new NpgsqlParameter("@id", id) };
                        ExecuteNonQuery(query, parameters);
                        MessageBox.Show("Boleto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarBoletos();
                        LimpiarCamposBoleto();
                        ConfigurarEstadoBotonesBoleto(false);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancelarBoleto_Click(object sender, EventArgs e)
        {
            LimpiarCamposBoleto();
            ConfigurarEstadoBotonesBoleto(false);
        }

        private void dgvBoletos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBoletos.SelectedRows.Count > 0)
            {
                ConfigurarEstadoBotonesBoleto(false);
            }
        }

        // ============================================================
        // CRUD - RESERVAS
        // ============================================================

        private void CargarReservas()
        {
            try
            {
                string query = @"
                    SELECT r.*, p.nombres || ' ' || p.apellidos as pasajero_nombre,
                           v.numero_vuelo as vuelo_numero
                    FROM reserva r
                    LEFT JOIN pasajero p ON r.id_pasajero = p.id_pasajero
                    LEFT JOIN vuelo v ON r.id_vuelo = v.id_vuelo
                    ORDER BY r.id_reserva";
                DataTable dt = ExecuteQuery(query);
                dgvReservas.DataSource = dt;
                ConfigurarColumnasReserva();
                CargarCombosReserva();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar reservas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasReserva()
        {
            if (dgvReservas.Columns.Count > 0)
            {
                dgvReservas.Columns["id_reserva"].HeaderText = "ID";
                dgvReservas.Columns["precio_vuelo"].HeaderText = "Precio";
                dgvReservas.Columns["fecha_reserva"].HeaderText = "Fecha Reserva";
                dgvReservas.Columns["estado_reserva"].HeaderText = "Estado";
                dgvReservas.Columns["pasajero_nombre"].HeaderText = "Pasajero";
                dgvReservas.Columns["vuelo_numero"].HeaderText = "Vuelo";
                if (dgvReservas.Columns.Contains("id_pasajero"))
                    dgvReservas.Columns["id_pasajero"].Visible = false;
                if (dgvReservas.Columns.Contains("id_vuelo"))
                    dgvReservas.Columns["id_vuelo"].Visible = false;
                foreach (DataGridViewColumn col in dgvReservas.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void CargarCombosReserva()
        {
            try
            {
                string queryPasajeros = "SELECT id_pasajero, nombres || ' ' || apellidos as nombre_completo FROM pasajero ORDER BY nombre_completo";
                DataTable dtPasajeros = ExecuteQuery(queryPasajeros);
                cmbPasajeroReserva.DataSource = dtPasajeros;
                cmbPasajeroReserva.DisplayMember = "nombre_completo";
                cmbPasajeroReserva.ValueMember = "id_pasajero";

                string queryVuelos = "SELECT id_vuelo, numero_vuelo FROM vuelo ORDER BY numero_vuelo";
                DataTable dtVuelos = ExecuteQuery(queryVuelos);
                cmbVueloReserva.DataSource = dtVuelos;
                cmbVueloReserva.DisplayMember = "numero_vuelo";
                cmbVueloReserva.ValueMember = "id_vuelo";

                cmbPasajeroReserva.SelectedIndex = -1;
                cmbVueloReserva.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar combos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCamposReserva()
        {
            txtIdReserva.Clear();
            txtPrecioReserva.Clear();
            dtpFechaReserva.Value = DateTime.Now;
            cmbEstadoReserva.SelectedIndex = 0;
            cmbPasajeroReserva.SelectedIndex = -1;
            cmbVueloReserva.SelectedIndex = -1;
        }

        private void ConfigurarEstadoBotonesReserva(bool editMode)
        {
            btnNuevoReserva.Enabled = !editMode;
            btnGuardarReserva.Enabled = editMode;
            btnEditarReserva.Enabled = !editMode && dgvReservas.SelectedRows.Count > 0;
            btnEliminarReserva.Enabled = !editMode && dgvReservas.SelectedRows.Count > 0;
            btnCancelarReserva.Enabled = editMode;
            HabilitarCamposReserva(editMode);
        }

        private void HabilitarCamposReserva(bool enable)
        {
            txtPrecioReserva.Enabled = enable;
            dtpFechaReserva.Enabled = enable;
            cmbEstadoReserva.Enabled = enable;
            cmbPasajeroReserva.Enabled = enable;
            cmbVueloReserva.Enabled = enable;
        }

        private void btnNuevoReserva_Click(object sender, EventArgs e)
        {
            LimpiarCamposReserva();
            ConfigurarEstadoBotonesReserva(true);
            cmbPasajeroReserva.Focus();
        }

        private void btnGuardarReserva_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPasajeroReserva.SelectedValue == null || Convert.ToInt32(cmbPasajeroReserva.SelectedValue) == 0)
                    throw new Exception("Debe seleccionar un pasajero.");
                if (cmbVueloReserva.SelectedValue == null || Convert.ToInt32(cmbVueloReserva.SelectedValue) == 0)
                    throw new Exception("Debe seleccionar un vuelo.");
                if (!decimal.TryParse(txtPrecioReserva.Text, out decimal precio))
                    throw new Exception("El precio debe ser un número válido.");

                if (string.IsNullOrEmpty(txtIdReserva.Text))
                {
                    string query = @"
                        INSERT INTO reserva (id_pasajero, id_vuelo, precio_vuelo, fecha_reserva, estado_reserva)
                        VALUES (@idPasajero, @idVuelo, @precio, @fecha, @estado)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@idPasajero", Convert.ToInt32(cmbPasajeroReserva.SelectedValue)),
                        new NpgsqlParameter("@idVuelo", Convert.ToInt32(cmbVueloReserva.SelectedValue)),
                        new NpgsqlParameter("@precio", precio),
                        new NpgsqlParameter("@fecha", dtpFechaReserva.Value),
                        new NpgsqlParameter("@estado", cmbEstadoReserva.SelectedItem?.ToString() ?? "Pendiente")
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Reserva guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string query = @"
                        UPDATE reserva 
                        SET id_pasajero = @idPasajero, id_vuelo = @idVuelo, precio_vuelo = @precio,
                            fecha_reserva = @fecha, estado_reserva = @estado
                        WHERE id_reserva = @id";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", Convert.ToInt32(txtIdReserva.Text)),
                        new NpgsqlParameter("@idPasajero", Convert.ToInt32(cmbPasajeroReserva.SelectedValue)),
                        new NpgsqlParameter("@idVuelo", Convert.ToInt32(cmbVueloReserva.SelectedValue)),
                        new NpgsqlParameter("@precio", precio),
                        new NpgsqlParameter("@fecha", dtpFechaReserva.Value),
                        new NpgsqlParameter("@estado", cmbEstadoReserva.SelectedItem?.ToString() ?? "Pendiente")
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Reserva actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarReservas();
                LimpiarCamposReserva();
                ConfigurarEstadoBotonesReserva(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarReserva_Click(object sender, EventArgs e)
        {
            if (dgvReservas.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvReservas.SelectedRows[0];
                txtIdReserva.Text = row.Cells["id_reserva"].Value.ToString();
                txtPrecioReserva.Text = row.Cells["precio_vuelo"].Value.ToString();
                if (row.Cells["fecha_reserva"].Value != DBNull.Value)
                    dtpFechaReserva.Value = Convert.ToDateTime(row.Cells["fecha_reserva"].Value);
                cmbEstadoReserva.SelectedItem = row.Cells["estado_reserva"].Value?.ToString() ?? "Pendiente";

                if (row.Cells["id_pasajero"].Value != DBNull.Value)
                    cmbPasajeroReserva.SelectedValue = Convert.ToInt32(row.Cells["id_pasajero"].Value);
                if (row.Cells["id_vuelo"].Value != DBNull.Value)
                    cmbVueloReserva.SelectedValue = Convert.ToInt32(row.Cells["id_vuelo"].Value);

                ConfigurarEstadoBotonesReserva(true);
            }
        }

        private void btnEliminarReserva_Click(object sender, EventArgs e)
        {
            if (dgvReservas.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("¿Está seguro de eliminar esta reserva?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvReservas.SelectedRows[0].Cells["id_reserva"].Value);
                        string query = "DELETE FROM reserva WHERE id_reserva = @id";
                        NpgsqlParameter[] parameters = new NpgsqlParameter[] { new NpgsqlParameter("@id", id) };
                        ExecuteNonQuery(query, parameters);
                        MessageBox.Show("Reserva eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarReservas();
                        LimpiarCamposReserva();
                        ConfigurarEstadoBotonesReserva(false);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancelarReserva_Click(object sender, EventArgs e)
        {
            LimpiarCamposReserva();
            ConfigurarEstadoBotonesReserva(false);
        }

        private void dgvReservas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReservas.SelectedRows.Count > 0)
            {
                ConfigurarEstadoBotonesReserva(false);
            }
        }

        // ============================================================
        // CRUD - EMPLEADO_VUELO
        // ============================================================

        private void CargarEmpleadoVuelo()
        {
            try
            {
                string query = @"
                    SELECT ev.*, e.nombres || ' ' || e.apellidos as empleado_nombre,
                           v.numero_vuelo as vuelo_numero
                    FROM empleado_vuelo ev
                    LEFT JOIN empleados e ON ev.id_empleado = e.id_empleado
                    LEFT JOIN vuelo v ON ev.id_vuelo = v.id_vuelo
                    ORDER BY ev.id_empleado_vuelo";
                DataTable dt = ExecuteQuery(query);
                dgvEmpleadoVuelo.DataSource = dt;
                ConfigurarColumnasEmpleadoVuelo();
                CargarCombosEmpleadoVuelo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar asignaciones: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasEmpleadoVuelo()
        {
            if (dgvEmpleadoVuelo.Columns.Count > 0)
            {
                dgvEmpleadoVuelo.Columns["id_empleado_vuelo"].HeaderText = "ID";
                dgvEmpleadoVuelo.Columns["rol_en_vuelo"].HeaderText = "Rol";
                dgvEmpleadoVuelo.Columns["fecha_asignacion"].HeaderText = "Fecha Asignación";
                dgvEmpleadoVuelo.Columns["empleado_nombre"].HeaderText = "Empleado";
                dgvEmpleadoVuelo.Columns["vuelo_numero"].HeaderText = "Vuelo";
                if (dgvEmpleadoVuelo.Columns.Contains("id_empleado"))
                    dgvEmpleadoVuelo.Columns["id_empleado"].Visible = false;
                if (dgvEmpleadoVuelo.Columns.Contains("id_vuelo"))
                    dgvEmpleadoVuelo.Columns["id_vuelo"].Visible = false;
                foreach (DataGridViewColumn col in dgvEmpleadoVuelo.Columns)
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void CargarCombosEmpleadoVuelo()
        {
            try
            {
                string queryEmpleados = "SELECT id_empleado, nombres || ' ' || apellidos as nombre_completo FROM empleados ORDER BY nombre_completo";
                DataTable dtEmpleados = ExecuteQuery(queryEmpleados);
                cmbEmpleadoEV.DataSource = dtEmpleados;
                cmbEmpleadoEV.DisplayMember = "nombre_completo";
                cmbEmpleadoEV.ValueMember = "id_empleado";

                string queryVuelos = "SELECT id_vuelo, numero_vuelo FROM vuelo ORDER BY numero_vuelo";
                DataTable dtVuelos = ExecuteQuery(queryVuelos);
                cmbVueloEV.DataSource = dtVuelos;
                cmbVueloEV.DisplayMember = "numero_vuelo";
                cmbVueloEV.ValueMember = "id_vuelo";

                cmbEmpleadoEV.SelectedIndex = -1;
                cmbVueloEV.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar combos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCamposEmpleadoVuelo()
        {
            txtIdEV.Clear();
            txtRol.Clear();
            dtpFechaAsignacion.Value = DateTime.Now;
            cmbEmpleadoEV.SelectedIndex = -1;
            cmbVueloEV.SelectedIndex = -1;
        }

        private void ConfigurarEstadoBotonesEmpleadoVuelo(bool editMode)
        {
            btnNuevoEV.Enabled = !editMode;
            btnGuardarEV.Enabled = editMode;
            btnEditarEV.Enabled = !editMode && dgvEmpleadoVuelo.SelectedRows.Count > 0;
            btnEliminarEV.Enabled = !editMode && dgvEmpleadoVuelo.SelectedRows.Count > 0;
            btnCancelarEV.Enabled = editMode;
            HabilitarCamposEmpleadoVuelo(editMode);
        }

        private void HabilitarCamposEmpleadoVuelo(bool enable)
        {
            txtRol.Enabled = enable;
            dtpFechaAsignacion.Enabled = enable;
            cmbEmpleadoEV.Enabled = enable;
            cmbVueloEV.Enabled = enable;
        }

        private void btnNuevoEV_Click(object sender, EventArgs e)
        {
            LimpiarCamposEmpleadoVuelo();
            ConfigurarEstadoBotonesEmpleadoVuelo(true);
            cmbEmpleadoEV.Focus();
        }

        private void btnGuardarEV_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbEmpleadoEV.SelectedValue == null || Convert.ToInt32(cmbEmpleadoEV.SelectedValue) == 0)
                    throw new Exception("Debe seleccionar un empleado.");
                if (cmbVueloEV.SelectedValue == null || Convert.ToInt32(cmbVueloEV.SelectedValue) == 0)
                    throw new Exception("Debe seleccionar un vuelo.");
                if (string.IsNullOrWhiteSpace(txtRol.Text))
                    throw new Exception("El rol es obligatorio.");

                if (string.IsNullOrEmpty(txtIdEV.Text))
                {
                    string query = @"
                        INSERT INTO empleado_vuelo (id_empleado, id_vuelo, rol_en_vuelo, fecha_asignacion)
                        VALUES (@idEmpleado, @idVuelo, @rol, @fecha)";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@idEmpleado", Convert.ToInt32(cmbEmpleadoEV.SelectedValue)),
                        new NpgsqlParameter("@idVuelo", Convert.ToInt32(cmbVueloEV.SelectedValue)),
                        new NpgsqlParameter("@rol", txtRol.Text.Trim()),
                        new NpgsqlParameter("@fecha", dtpFechaAsignacion.Value)
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Asignación guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string query = @"
                        UPDATE empleado_vuelo 
                        SET id_empleado = @idEmpleado, id_vuelo = @idVuelo, 
                            rol_en_vuelo = @rol, fecha_asignacion = @fecha
                        WHERE id_empleado_vuelo = @id";

                    NpgsqlParameter[] parameters = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", Convert.ToInt32(txtIdEV.Text)),
                        new NpgsqlParameter("@idEmpleado", Convert.ToInt32(cmbEmpleadoEV.SelectedValue)),
                        new NpgsqlParameter("@idVuelo", Convert.ToInt32(cmbVueloEV.SelectedValue)),
                        new NpgsqlParameter("@rol", txtRol.Text.Trim()),
                        new NpgsqlParameter("@fecha", dtpFechaAsignacion.Value)
                    };

                    ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Asignación actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarEmpleadoVuelo();
                LimpiarCamposEmpleadoVuelo();
                ConfigurarEstadoBotonesEmpleadoVuelo(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarEV_Click(object sender, EventArgs e)
        {
            if (dgvEmpleadoVuelo.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvEmpleadoVuelo.SelectedRows[0];
                txtIdEV.Text = row.Cells["id_empleado_vuelo"].Value.ToString();
                txtRol.Text = row.Cells["rol_en_vuelo"].Value.ToString();
                if (row.Cells["fecha_asignacion"].Value != DBNull.Value)
                    dtpFechaAsignacion.Value = Convert.ToDateTime(row.Cells["fecha_asignacion"].Value);

                if (row.Cells["id_empleado"].Value != DBNull.Value)
                    cmbEmpleadoEV.SelectedValue = Convert.ToInt32(row.Cells["id_empleado"].Value);
                if (row.Cells["id_vuelo"].Value != DBNull.Value)
                    cmbVueloEV.SelectedValue = Convert.ToInt32(row.Cells["id_vuelo"].Value);

                ConfigurarEstadoBotonesEmpleadoVuelo(true);
            }
        }

        private void btnEliminarEV_Click(object sender, EventArgs e)
        {
            if (dgvEmpleadoVuelo.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("¿Está seguro de eliminar esta asignación?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvEmpleadoVuelo.SelectedRows[0].Cells["id_empleado_vuelo"].Value);
                        string query = "DELETE FROM empleado_vuelo WHERE id_empleado_vuelo = @id";
                        NpgsqlParameter[] parameters = new NpgsqlParameter[] { new NpgsqlParameter("@id", id) };
                        ExecuteNonQuery(query, parameters);
                        MessageBox.Show("Asignación eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarEmpleadoVuelo();
                        LimpiarCamposEmpleadoVuelo();
                        ConfigurarEstadoBotonesEmpleadoVuelo(false);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancelarEV_Click(object sender, EventArgs e)
        {
            LimpiarCamposEmpleadoVuelo();
            ConfigurarEstadoBotonesEmpleadoVuelo(false);
        }

        private void dgvEmpleadoVuelo_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmpleadoVuelo.SelectedRows.Count > 0)
            {
                ConfigurarEstadoBotonesEmpleadoVuelo(false);
            }
        }
    }
}