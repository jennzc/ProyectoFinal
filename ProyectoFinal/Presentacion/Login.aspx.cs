using System;
using System.Web.UI;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class Login : System.Web.UI.Page
    {
        UsuarioLogica logica = new UsuarioLogica();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string clave = txtClave.Text;

            if (correo == "" || clave == "")
            {
                lblMensaje.Text = "Escriba el correo y la contraseña";
                return;
            }

            Usuario u = logica.Validar(correo, clave);

            if (u == null)
            {
                lblMensaje.Text = "Correo o contraseña incorrectos";
                return;
            }

            // se guarda el usuario en la sesion
            Session["UsuarioID"] = u.UsuarioID;
            Session["Nombre"] = u.Nombre;
            Response.Redirect("Usuarios.aspx");
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string correo = txtCorreoReg.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string clave = txtClaveReg.Text;

            if (nombre == "" || correo == "" || clave == "")
            {
                lblMensajeReg.Text = "Nombre, correo y contraseña son obligatorios";
                return;
            }

            if (logica.ExisteCorreo(correo))
            {
                lblMensajeReg.Text = "Ese correo ya está registrado";
                return;
            }

            Usuario u = new Usuario();
            u.Nombre = nombre;
            u.CorreoElectronico = correo;
            u.Telefono = telefono;
            u.Clave = clave;
            logica.Agregar(u);

            // pasa a la parte de iniciar sesion
            chk.Checked = true;
            lblMensaje.CssClass = "mensaje ok";
            lblMensaje.Text = "Registro listo, ya puede iniciar sesión";
        }
    }
}