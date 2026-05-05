using System;
using System.Windows.Forms;

namespace ACCESO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        // =========================
        // ⚙ CONFIGURACIÓN INICIAL
        // =========================
        private void ConfigurarFormulario()
        {
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            cmbCargo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCargo.SelectedIndex = -1;

            txtUsuario.Focus();
        }

        // =========================
        // 🔐 BOTÓN INGRESAR
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!ValidarFormulario())
                return;

            string usuario = txtUsuario.Text.Trim();
            string cargo = cmbCargo.SelectedItem.ToString();

            MessageBox.Show(
                $"Bienvenido al sistema\n\nUsuario: {usuario}\nCargo: {cargo}",
                "ACCESO CONCEDIDO",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // =========================
        // 🧪 VALIDACIONES
        // =========================
        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                return MostrarError(txtUsuario, "Ingrese el usuario");

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
                return MostrarError(txtPassword, "Ingrese la contraseña");

            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
                return MostrarError(txtConfirmPassword, "Confirme la contraseña");

            if (txtPassword.Text != txtConfirmPassword.Text)
                return MostrarError(txtConfirmPassword, "Las contraseñas no coinciden");

            if (cmbCargo.SelectedIndex == -1)
                return MostrarError(cmbCargo, "Seleccione un cargo");

            return true;
        }

        // =========================
        // ❗ MOSTRAR ERROR
        // =========================
        private bool MostrarError(Control control, string mensaje)
        {
            errorProvider1.SetError(control, mensaje);
            control.Focus();
            return false;
        }

        // =========================
        // 🧹 LIMPIAR
        // =========================
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "¿Deseas limpiar el formulario?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (r == DialogResult.No) return;

            txtUsuario.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            cmbCargo.SelectedIndex = -1;

            errorProvider1.Clear();
            txtUsuario.Focus();
        }

        // =========================
        // ❌ SALIR
        // =========================
        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "¿Deseas salir del sistema?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (r == DialogResult.Yes)
                Application.Exit();
        }

        // =========================
        // 👁 OJOS (MOSTRAR / OCULTAR CONTRASEÑA)
        // =========================
        private void btnOjoPassword_Click(object sender, EventArgs e)
        {
            AlternarPassword(txtPassword);
        }

        private void btnOjoConfirm_Click(object sender, EventArgs e)
        {
            AlternarPassword(txtConfirmPassword);
        }

        // 🔁 MÉTODO REUTILIZABLE
        private void AlternarPassword(TextBox txt)
        {
            txt.UseSystemPasswordChar = !txt.UseSystemPasswordChar;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}