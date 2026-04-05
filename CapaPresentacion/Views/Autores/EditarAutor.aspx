<%@ Page Title="Editar Autor" Language="C#" 
    MasterPageFile="~/CapaPresentacion/Site.Master" 
    AutoEventWireup="true" 
    CodeBehind="EditarAutor.aspx.cs" 
    Inherits="PeriodicoDigital.CapaPresentacion.Views.Autores.EditarAutor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="titulo-pagina">Editar Autor</h2>

    <asp:HiddenField ID="hfAutorId" runat="server" />

    <div class="form-container">

        <div class="form-row-dos">
            <div class="form-group">
                <label>Nombre</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvNombre" runat="server"
                    ControlToValidate="txtNombre"
                    ErrorMessage="El nombre es requerido"
                    CssClass="error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label>Apellidos</label>
                <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvApellidos" runat="server"
                    ControlToValidate="txtApellidos"
                    ErrorMessage="Los apellidos son requeridos"
                    CssClass="error" Display="Dynamic" />
            </div>
        </div>

        <div class="form-group">
            <label>Correo Electrónico</label>
            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvCorreo" runat="server"
                ControlToValidate="txtCorreo"
                ErrorMessage="El correo es requerido"
                CssClass="error" Display="Dynamic" />
            <asp:RegularExpressionValidator ID="revCorreo" runat="server"
                ControlToValidate="txtCorreo"
                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                ErrorMessage="Ingrese un correo válido (ejemplo@dominio.com)"
                CssClass="error" Display="Dynamic" />
        </div>

        <div class="form-group">
            <label>Biografía</label>
            <asp:TextBox ID="txtBiografia" runat="server"
                TextMode="MultiLine" Rows="4"
                CssClass="form-control" />
        </div>

        <div class="form-botones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar Cambios"
                OnClick="btnGuardar_Click" CssClass="btn btn-primary" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar"
                OnClick="btnCancelar_Click" CssClass="btn btn-secondary"
                CausesValidation="false" />
        </div>

    </div>

</asp:Content>
