using System;
using System.Globalization;
using System.Web.UI.WebControls;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class Reparaciones : System.Web.UI.Page
    {
        private readonly ReparacionLogica logica = new ReparacionLogica();
        private readonly EquipoLogica equipos = new EquipoLogica();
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
            ddlEquipo.DataSource = equipos.Listar();
            ddlEquipo.DataTextField = "TipoEquipo";
            ddlEquipo.DataValueField = "EquipoID";
            ddlEquipo.DataBind();
            ddlEquipo.Items.Insert(0, new ListItem("Seleccione un equipo", ""));
        }

        private void Cargar()
        {
            gvReparaciones.DataSource = logica.Listar();
            gvReparaciones.DataBind();
        }

        private void Limpiar()
        {
            hfID.Value = "";
            if (ddlEquipo.Items.Count > 0) ddlEquipo.SelectedIndex = 0;
            txtFechaSolicitud.Text = "";
            if (ddlEstado.Items.Count > 0) ddlEstado.SelectedIndex = 0;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlEquipo.SelectedValue)) { lblMensaje.Text = "Por favor, seleccione equipo."; return; }
                if (string.IsNullOrWhiteSpace(txtFechaSolicitud.Text)) { lblMensaje.Text = "Indique la fecha en que se solicitó la reparación."; return; }
                Reparacion item = new Reparacion();
                item.EquipoID = int.Parse(ddlEquipo.SelectedValue);
                item.FechaSolicitud = DateTime.Parse(txtFechaSolicitud.Text, CultureInfo.InvariantCulture);
                item.Estado = ddlEstado.SelectedValue;
                bool correcto;
                if (string.IsNullOrEmpty(hfID.Value)) correcto = logica.Agregar(item);
                else { item.ReparacionID = Convert.ToInt32(hfID.Value); correcto = logica.Modificar(item); }
                lblMensaje.Text = correcto ? "Los datos se guardaron correctamente." : "No se realizaron cambios. Revise la información e inténtelo de nuevo.";
                if (correcto) { Limpiar(); Cargar(); }
            }
            catch (FormatException) { lblMensaje.Text = "Revise las fechas y los datos ingresados."; }
            catch (Exception) { lblMensaje.Text = "Ocurrió un problema al guardar. Verifique los datos relacionados e inténtelo nuevamente."; }
        }

        protected void btnCancelar_Click(object sender, EventArgs e) { Limpiar(); lblMensaje.Text = ""; }

        protected void gvReparaciones_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Editar" && e.CommandName != "Borrar") return;
            int fila = Convert.ToInt32(e.CommandArgument);
            int id = Convert.ToInt32(gvReparaciones.DataKeys[fila].Value);
            if (e.CommandName == "Borrar")
            {
                bool eliminado = logica.Borrar(id);
                lblMensaje.Text = eliminado ? "El registro se eliminó correctamente." : "No se pudo eliminar porque tiene información relacionada o ya no existe.";
                Cargar();
                return;
            }
            Reparacion item = logica.Consultar(id);
            if (item == null) { lblMensaje.Text = "No se encontró el registro seleccionado."; return; }
            hfID.Value = id.ToString();
            ddlEquipo.SelectedValue = item.EquipoID.ToString();
            txtFechaSolicitud.Text = item.FechaSolicitud.ToString("yyyy-MM-dd");
            ddlEstado.SelectedValue = item.Estado;
            lblMensaje.Text = "Puede modificar los datos de este registro.";
        }

        protected void btnSalir_Click(object sender, EventArgs e) { Session.Abandon(); Response.Redirect("Login.aspx"); }
    }
}
