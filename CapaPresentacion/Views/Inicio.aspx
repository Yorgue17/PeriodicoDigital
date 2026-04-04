<%@ Page Title="" Page Language="C#" MasterPageFile="~/CapaPresentacion/Views/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="PeriodicoDigital.CapaPresentacion.Views.Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="contenido-wrapper">
    <h2>Inicio</h2>
        <br />
        <div class="ddl-group">
            <asp:DropDownList ID="ddlAutor" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlAutor_SelectedIndexChanged" Height="28px" Width="172px">
            </asp:DropDownList>
            <asp:DropDownList ID="ddlCategoria" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCategoria_SelectedIndexChanged" Height="37px" Width="188px">
            </asp:DropDownList>
        </div>
        <div class="contenedor-seccion">
            <asp:GridView ID="gvNoticias" runat="server" AutoGenerateColumns="false" CssClass="tabla-inventario" Height="176px" Width="289px">
                <HeaderStyle CssClass="tabla-header" />
                <AlternatingRowStyle CssClass="tabla-row-alt" />
                <Columns>
                    <asp:BoundField DataField="Titulo" HeaderText="Título" />
                    <asp:BoundField DataField="Autor.Nombre" HeaderText="Autor" />
                    <asp:BoundField DataField="Categoria.Descripcion" HeaderText="Categoría" />
                    <asp:BoundField DataField="FechaPublicacion" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
