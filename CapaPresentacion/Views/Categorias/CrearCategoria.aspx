<%@ Page Title="Crear Categoría" Language="C#" 
    MasterPageFile="~/CapaPresentacion/Site.Master" 
    AutoEventWireup="true" 
    CodeBehind="CrearCategoria.aspx.cs" 
    Inherits="PeriodicoDigital.CapaPresentacion.Views.Categorias.CrearCategoria" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="titulo-pagina">Nueva Categoría</h2>

    <div class="form-container">

        <div class="form-group">
            <label>Nombre</label>
            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvNombre" runat="server"
                ControlToValidate="txtNombre"
                ErrorMessage="El nombre es requerido"
                CssClass="error" Display="Dynamic" />
        </div>

        <div class="form-group">
            <label>Descripción</label>
            <asp:TextBox ID="txtDescripcion" runat="server"
                TextMode="MultiLine" Rows="4"
                CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvDescripcion" runat="server"
                ControlToValidate="txtDescripcion"
                ErrorMessage="La descripción es requerida"
                CssClass="error" Display="Dynamic" />
        </div>

        <div class="form-botones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar"
                OnClick="btnGuardar_Click" CssClass="btn btn-primary" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar"
                OnClick="btnCancelar_Click" CssClass="btn btn-secondary"
                CausesValidation="false" />
        </div>

    </div>

</asp:Content>
