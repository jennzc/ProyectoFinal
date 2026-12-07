using System;
using System.Web.UI.WebControls;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class Equipos : System.Web.UI.Page
    {
        EquipoLogica logica = new EquipoLogica();
        UsuarioLogica usuarios = new UsuarioLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                lblBienvenida.Text = "Hola, " + Session["Nombre"];
                CargarUsuarios();
                Cargar();
            }
        }

        void CargarUsuarios()
        {
            ddlUsuario.DataSource = usuarios.Listar();
            ddlUsuario.DataTextField = "Nombre";
            ddlUsuario.DataValueField = "UsuarioID";
            ddlUsuario.DataBind();
        }

        void Cargar()
        {
            gvEquipos.DataSource = logica.Listar();
            gvEquipos.DataBind();
        }

        void Limpiar()
        {
            hfID.Value = "";
            txtTipo.Text = "";
            txtModelo.Text = "";
            if (ddlUsuario.Items.Count > 0) ddlUsuario.SelectedIndex = 0;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ddlUsuario.SelectedValue == "")
            {
                lblMensaje.Text = "Primero registra un usuario para asignarle el equipo.";
                return;
            }

            Equipo q = new Equipo();
            q.TipoEquipo = txtTipo.Text;
            q.Modelo = txtModelo.Text;
            q.UsuarioID = int.Parse(ddlUsuario.SelectedValue);

            if (hfID.Value == "")
                logica.Agregar(q);
            else
            {
                q.EquipoID = int.Parse(hfID.Value);
                logica.Modificar(q);
            }

            lblMensaje.Text = "Guardado correctamente.";
            Limpiar();
            Cargar();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        protected void gvEquipos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Editar" && e.CommandName != "Borrar") return;

            int fila = Convert.ToInt32(e.CommandArgument);
            int id = Convert.ToInt32(gvEquipos.DataKeys[fila].Value);

            if (e.CommandName == "Borrar")
            {
                if (logica.Borrar(id))
                    lblMensaje.Text = "Equipo borrado.";
                else
                    lblMensaje.Text = "No se pudo borrar: el equipo tiene reparaciones o no existe.";
                Cargar();
            }
            else
            {
                try
                {
                    Equipo q = logica.Consultar(id);
                    if (q == null)
                    {
                        lblMensaje.Text = "Consultar no devolvió el equipo " + id;
                        return;
                    }
                    hfID.Value = id.ToString();
                    txtTipo.Text = q.TipoEquipo;
                    txtModelo.Text = q.Modelo;
                    ddlUsuario.SelectedValue = q.UsuarioID.ToString();
                    lblMensaje.Text = "Editando equipo " + id;
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "Error al editar: " + ex.Message;
                }
            }
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}