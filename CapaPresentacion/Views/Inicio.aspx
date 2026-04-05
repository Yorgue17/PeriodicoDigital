<%@ Page Title="Inicio" Language="C#" 
    MasterPageFile="~/CapaPresentacion/Site.Master" 
    AutoEventWireup="true" 
    CodeBehind="Inicio.aspx.cs" 
    Inherits="PeriodicoDigital.CapaPresentacion.Views.Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="titulo-pagina">📰 Últimas Noticias</h2>

    <%-- FILTROS --%>
    <div class="contenedor-seccion mb-3">
        <div class="form-row-dos">
            <div class="form-group">
                <label>Filtrar por Autor</label>
                <asp:DropDownList ID="ddlAutor" runat="server" 
                    CssClass="form-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlAutor_SelectedIndexChanged" />
            </div>
            <div class="form-group">
                <label>Filtrar por Categoría</label>
                <asp:DropDownList ID="ddlCategoria" runat="server"
                    CssClass="form-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlCategoria_SelectedIndexChanged" />
            </div>
        </div>
        <asp:Button ID="btnLimpiar" runat="server" Text="🔄 Ver Todas"
            OnClick="btnLimpiar_Click" CssClass="btn btn-secondary mt-2"
            CausesValidation="false" />
    </div>

    <%-- CONTADOR --%>
    <asp:Label ID="lblConteo" runat="server" CssClass="text-muted mb-3 d-block" />

    <%-- LISTADO DE NOTICIAS --%>
    <asp:Repeater ID="rptNoticias" runat="server">
        <ItemTemplate>
            <div class="noticia-card">
                <div class="noticia-titulo"><%# Eval("Titulo") %></div>
                <div class="noticia-meta">
                    ✍️ <strong><%# Eval("Autor.Nombre") %> <%# Eval("Autor.Apellidos") %></strong>
                    &nbsp;|&nbsp;
                    🗂️ <strong><%# Eval("Categoria.Nombre") %></strong>
                    &nbsp;|&nbsp;
                    📅 <%# Eval("FechaPublicacion", "{0:dd/MM/yyyy}") %>
                </div>
                <p class="mt-2"><%# Eval("Contenido") %></p>
            </div>
        </ItemTemplate>
       
    </asp:Repeater>

    <%-- Mensaje cuando no hay resultados --%>
    <asp:Label ID="lblSinResultados" runat="server" Visible="false"
        Text="No se encontraron noticias con ese filtro."
        CssClass="alert alert-info d-block" />

</asp:Content>
