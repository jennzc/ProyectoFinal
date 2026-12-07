using System;
using System.Globalization;
using System.Web.UI.WebControls;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class Tecnicos : System.Web.UI.Page
    {
        private readonly TecnicoLogica logica = new TecnicoLogica();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioID"] == null) { Response.Redirect("Login.aspx"); return; }
            if (!IsPostBack)
            {
                if (lblMensaje != null) lblMensaje.Text = "";
                CargarListas();
                Cargar();
            }
        }

        private void CargarListas()
        {
        }

        private void Cargar()
        {
            gvTecnicos.DataSource = logica.Listar();
            gvTecnicos.DataBind();
        }

        private void Limpiar()
        {
            hfID.Value = "";
            txtNombre.Text = "";
            txtEspecialidad.Text = "";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEspecialidad.Text)) { lblMensaje.Text = "Complete el nombre y la especialidad del técnico."; return; }
                Tecnico item = new Tecnico();
                item.Nombre = txtNombre.Text.Trim();
                item.Especialidad = txtEspecialidad.Text.Trim();
                bool correcto;
                if (string.IsNullOrEmpty(hfID.Value)) correcto = logica.Agregar(item);
                else { item.TecnicoID = Convert.ToInt32(hfID.Value); correcto = logica.Modificar(item); }
                lblMensaje.Text = correcto ? "Los datos se guardaron correctamente." : "No se realizaron cambios. Revise la información e inténtelo de nuevo.";
                if (correcto) { Limpiar(); Cargar(); }
            }
            catch (FormatException) { lblMensaje.Text = "Revise las fechas y los datos ingresados."; }
            catch (Exception) { lblMensaje.Text = "Ocurrió un problema al guardar. Verifique los datos relacionados e inténtelo nuevamente."; }
        }

        protected void btnCancelar_Click(object sender, EventArgs e) { Limpiar(); lblMensaje.Text = ""; }

        protected void gvTecnicos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Editar" && e.CommandName != "Borrar") return;
            int fila = Convert.ToInt32(e.CommandArgument);
            int id = Convert.ToInt32(gvTecnicos.DataKeys[fila].Value);
            if (e.CommandName == "Borrar")
            {
                bool eliminado = logica.Borrar(id);
                lblMensaje.Text = eliminado ? "El registro se eliminó correctamente." : "No se pudo eliminar porque tiene información relacionada o ya no existe.";
                Cargar();
                return;
            }
            Tecnico item = logica.Consultar(id);
            if (item == null) { lblMensaje.Text = "No se encontró el registro seleccionado."; return; }
            hfID.Value = id.ToString();
            txtNombre.Text = item.Nombre;
            txtEspecialidad.Text = item.Especialidad;
            lblMensaje.Text = "Puede modificar los datos de este registro.";
        }

        protected void btnSalir_Click(object sender, EventArgs e) { Session.Abandon(); Response.Redirect("Login.aspx"); }
    }
}
