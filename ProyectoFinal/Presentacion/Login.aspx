<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProyectoFinal.Presentacion.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login - Proyecto Final</title>
    <link href="../css/login.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Jost:wght@500&display=swap" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="main">
            <input type="checkbox" id="chk" runat="server" aria-hidden="true" />

            <div class="signup">
                <label for="chk" aria-hidden="true">Registrarse</label>
                <asp:TextBox ID="txtNombre" runat="server" MaxLength="100" placeholder="Nombre completo"></asp:TextBox>
                <asp:TextBox ID="txtCorreoReg" runat="server" MaxLength="50" TextMode="Email" placeholder="Correo electrónico"></asp:TextBox>
                <asp:TextBox ID="txtTelefono" runat="server" MaxLength="15" placeholder="Teléfono"></asp:TextBox>
                <asp:TextBox ID="txtClaveReg" runat="server" MaxLength="20" TextMode="Password" placeholder="Contraseña"></asp:TextBox>
                <asp:Button ID="btnRegistrar" runat="server" Text="Registrarse" CssClass="btn-form" OnClick="btnRegistrar_Click" />
                <asp:Label ID="lblMensajeReg" runat="server" CssClass="mensaje"></asp:Label>
            </div>

            <div class="login">
                <label for="chk" aria-hidden="true">Iniciar Sesión</label>
                <asp:TextBox ID="txtCorreo" runat="server" MaxLength="50" TextMode="Email" placeholder="Correo electrónico"></asp:TextBox>
                <asp:TextBox ID="txtClave" runat="server" MaxLength="20" TextMode="Password" placeholder="Contraseña"></asp:TextBox>
                <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn-form" OnClick="btnIngresar_Click" />
                <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>