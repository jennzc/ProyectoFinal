using System;
using System.Globalization;
using System.Web.UI.WebControls;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class DetallesReparacion : System.Web.UI.Page
    {
        private readonly DetalleReparacionLogica logica = new DetalleReparacionLogica();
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
            ReparacionLogica reparaciones = new ReparacionLogica();
            ddlReparacion.DataSource = reparaciones.Listar();
            ddlReparacion.DataTextField = "DescripcionReparacion";
            ddlReparacion.DataValueField = "ReparacionID";
            ddlReparacion.DataBind();
            ddlReparacion.Items.Insert(0, new ListItem("Seleccione una reparación", ""));
        }

        private void Cargar()
        {
            gvDetallesReparacion.DataSource = logica.Listar();
            gvDetallesReparacion.DataBind();
        }

        private void Limpiar()
        {
            hfID.Value = "";
            if (ddlReparacion.Items.Count > 0) ddlReparacion.SelectedIndex = 0;
            txtDescripcion.Text = "";
            txtFechaInicio.Text = "";
            txtFechaFin.Text = "";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlReparacion.SelectedValue)) { lblMensaje.Text = "Por favor, seleccione reparación."; return; }
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || string.IsNullOrWhiteSpace(txtFechaInicio.Text)) { lblMensaje.Text = "Complete la descripción y la fecha de inicio."; return; }
                if (!string.IsNullOrWhiteSpace(txtFechaFin.Text) && DateTime.Parse(txtFechaFin.Text, CultureInfo.InvariantCulture) < DateTime.Parse(txtFechaInicio.Text, CultureInfo.InvariantCulture)) { lblMensaje.Text = "La fecha de finalización no puede ser anterior a la fecha de inicio."; return; }
                DetalleReparacion item = new DetalleReparacion();
                item.ReparacionID = int.Parse(ddlReparacion.SelectedValue);
                item.Descripcion = txtDescripcion.Text.Trim();
                item.FechaInicio = DateTime.Parse(txtFechaInicio.Text, CultureInfo.InvariantCulture);
                item.FechaFin = string.IsNullOrWhiteSpace(txtFechaFin.Text) ? (DateTime?)null : DateTime.Parse(txtFechaFin.Text, CultureInfo.InvariantCulture);
                bool correcto;
                if (string.IsNullOrEmpty(hfID.Value)) correcto = logica.Agregar(item);
                else { item.DetalleID = Convert.ToInt32(hfID.Value); correcto = logica.Modificar(item); }
                lblMensaje.Text = correcto ? "Los datos se guardaron correctamente." : "No se realizaron cambios. Revise la información e inténtelo de nuevo.";
                if (correcto) { Limpiar(); Cargar(); }
            }
            catch (FormatException) { lblMensaje.Text = "Revise las fechas y los datos ingresados."; }
            catch (Exception) { lblMensaje.Text = "Ocurrió un problema al guardar. Verifique los datos relacionados e inténtelo nuevamente."; }
        }

        protected void btnCancelar_Click(object sender, EventArgs e) { Limpiar(); lblMensaje.Text = ""; }

        protected void gvDetallesReparacion_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Editar" && e.CommandName != "Borrar") return;
            int fila = Convert.ToInt32(e.CommandArgument);
            int id = Convert.ToInt32(gvDetallesReparacion.DataKeys[fila].Value);
            if (e.CommandName == "Borrar")
            {
                bool eliminado = logica.Borrar(id);
                lblMensaje.Text = eliminado ? "El registro se eliminó correctamente." : "No se pudo eliminar porque tiene información relacionada o ya no existe.";
                Cargar();
                return;
            }
            DetalleReparacion item = logica.Consultar(id);
            if (item == null) { lblMensaje.Text = "No se encontró el registro seleccionado."; return; }
            hfID.Value = id.ToString();
            ddlReparacion.SelectedValue = item.ReparacionID.ToString();
            txtDescripcion.Text = item.Descripcion;
            txtFechaInicio.Text = item.FechaInicio.ToString("yyyy-MM-dd");
            txtFechaFin.Text = item.FechaFin.HasValue ? item.FechaFin.Value.ToString("yyyy-MM-dd") : "";
            lblMensaje.Text = "Puede modificar los datos de este registro.";
        }

        protected void btnSalir_Click(object sender, EventArgs e) { Session.Abandon(); Response.Redirect("Login.aspx"); }
    }
}
