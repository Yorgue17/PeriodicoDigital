<%@ Page Title="Crear Noticia" Language="C#" 
    MasterPageFile="~/CapaPresentacion/Site.Master" 
    AutoEventWireup="true" 
    CodeBehind="CrearNoticia.aspx.cs" 
    Inherits="PeriodicoDigital.CapaPresentacion.Views.Noticias.CrearNoticia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="titulo-pagina">Nueva Noticia</h2>

    <div class="form-container">

        <div class="form-group">
            <label>Título</label>
            <asp:TextBox ID="txtTitulo" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvTitulo" runat="server"
                ControlToValidate="txtTitulo"
                ErrorMessage="El título es requerido"
                CssClass="error" Display="Dynamic" />
        </div>

        <div class="form-group">
            <label>Contenido</label>
            <asp:TextBox ID="txtContenido" runat="server"
                TextMode="MultiLine" Rows="6"
                CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvContenido" runat="server"
                ControlToValidate="txtContenido"
                ErrorMessage="El contenido es requerido"
                CssClass="error" Display="Dynamic" />
        </div>

        <div class="form-row-dos">
            <div class="form-group">
                <label>Autor</label>
                <asp:DropDownList ID="ddlAutor" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvAutor" runat="server"
                    ControlToValidate="ddlAutor"
                    InitialValue=""
                    ErrorMessage="Seleccione un autor"
                    CssClass="error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label>Categoría</label>
                <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-control" />
                <asp:RequiredFieldValidator ID="rfvCategoria" runat="server"
                    ControlToValidate="ddlCategoria"
                    InitialValue=""
                    ErrorMessage="Seleccione una categoría"
                    CssClass="error" Display="Dynamic" />
            </div>
        </div>

        <div class="form-group">
            <label>Estado</label>
            <asp:RadioButtonList ID="rblEstado" runat="server"
                RepeatDirection="Horizontal" CssClass="d-flex gap-4">
                <asp:ListItem Value="Publicada">Publicada</asp:ListItem>
                <asp:ListItem Value="Borrador" Selected="True">Borrador</asp:ListItem>
                <asp:ListItem Value="Archivada">Archivada</asp:ListItem>
            </asp:RadioButtonList>
            <asp:RequiredFieldValidator ID="rfvEstado" runat="server"
                ControlToValidate="rblEstado"
                InitialValue=""
                ErrorMessage="Seleccione un estado"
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