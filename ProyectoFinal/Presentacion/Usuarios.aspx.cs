using System;
using System.Web.UI.WebControls;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class Usuarios : System.Web.UI.Page
    {
        UsuarioLogica logica = new UsuarioLogica();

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
                Cargar();
            }
        }

        void Cargar()
        {
            gvUsuarios.DataSource = logica.Listar();
            gvUsuarios.DataBind();
        }

        void Limpiar()
        {
            hfID.Value = "";
            txtNombre.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtClave.Text = "";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Usuario u = new Usuario();
            u.Nombre = txtNombre.Text;
            u.CorreoElectronico = txtCorreo.Text;
            u.Telefono = txtTelefono.Text;
            u.Clave = txtClave.Text;

            if (hfID.Value == "")
                logica.Agregar(u);
            else
            {
                u.UsuarioID = int.Parse(hfID.Value);
                logica.Modificar(u);
            }

            lblMensaje.Text = "Guardado correctamente.";
            Limpiar();
            Cargar();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Editar" && e.CommandName != "Borrar") return;

            int fila = Convert.ToInt32(e.CommandArgument);
            int id = Convert.ToInt32(gvUsuarios.DataKeys[fila].Value);

            if (e.CommandName == "Borrar")
            {
                if (logica.Borrar(id))
                    lblMensaje.Text = "Usuario borrado.";
                else
                    lblMensaje.Text = "No se pudo borrar: el usuario tiene equipos o no existe.";
                Cargar();
            }
            else
            {
                Usuario u = logica.Consultar(id);
                if (u != null)
                {
                    hfID.Value = id.ToString();
                    txtNombre.Text = u.Nombre;
                    txtCorreo.Text = u.CorreoElectronico;
                    txtTelefono.Text = u.Telefono;
                    txtClave.Text = u.Clave;
                    lblMensaje.Text = "Editando usuario " + id;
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