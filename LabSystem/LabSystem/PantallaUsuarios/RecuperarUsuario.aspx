<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RecuperarUsuario.aspx.cs" Inherits="LabSystemPP3.PantallaUsuarios.RecuperarUsuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link rel="stylesheet" href="VentanaModal.css" />

    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <asp:SqlDataSource ID="SqlUsuarios" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectUsuariosEliminado"
        DeleteCommandType="StoredProcedure" DeleteCommand="EliminarRecuperarUsuario"
        UpdateCommandType="StoredProcedure" UpdateCommand="ModificarUsuario"
        InsertCommandType="StoredProcedure" InsertCommand="CrearUsuario">
        <DeleteParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idUsuario" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="visible" Type="Int32"></asp:Parameter>
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="usuario" Type="String"></asp:Parameter>
            <asp:Parameter Name="clave" Type="String"></asp:Parameter>
            <asp:Parameter Name="idTipo" Type="Int32"></asp:Parameter>
        </InsertParameters>
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idUsuario" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="usuario" Type="String"></asp:Parameter>
            <asp:Parameter Name="clave" Type="String"></asp:Parameter>
            <asp:Parameter Name="idTipo" Type="Int32"></asp:Parameter>
        </UpdateParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlTipoUsuario" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectTipoUsuarios">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </SelectParameters>

    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlBuscarUsuario" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectUsuariosNombreEliminado">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="Nombre" Type="String"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlBuscarUsuarioTipo" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectUsuariosTipoEliminado">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idTipo" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>


    <div class="contenido-central">

        <h1>Usuarios</h1>


        <asp:UpdatePanel ID="udpBtnBuscUsu" UpdateMode="Always" EnableViewState="true" runat="server">
            <ContentTemplate>
                <div class="search-bar">
                    <div class="search-bar">
                        <asp:Button CssClass="search-button" ID="BtnLimp" runat="server" Text="Limpiar busquedas" OnClick="BtnLimp_Click" />
                        <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true" DataTextField="descTipoUsu" DataValueField="idTipoUsu" DataSourceID="SqlTipoUsuario"></asp:DropDownList>
                        <asp:Button CssClass="search-button" ID="btnBuscarPorTipo" runat="server" Text="Buscar tipo" OnClick="btnBuscarPorTipo_Click" />
                    </div>
                    <div class="search-bar">
                        <asp:TextBox CssClass="Inp" ID="tbBuscaNom" runat="server" placeholder="Ingrese el usuario"></asp:TextBox>
                        <asp:Button CssClass="search-button" ID="btnBuscarNom" runat="server" Text="Buscar" OnClick="btnBuscarNom_Click" />
                    </div>
                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

        <!-- Contenedor de la grilla con scroll -->
        <div class="grid-container">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" EnablePartialRendering="true">
                <ContentTemplate>
                    <asp:GridView ID="GrillaUsuarios" CssClass="lista" OnRowCommand="GrillaUsuarios_RowCommand" runat="server" AutoGenerateColumns="False"
                        AllowPaging="true" PageSize="3" DataKeyNames="ID_USUARIO" OnPageIndexChanging="GrillaUsuarios_PageIndexChanging">
                        <Columns>
                            <asp:BoundField DataField="ID_USUARIO" Visible="false" HeaderText="ID usuario" ReadOnly="True" InsertVisible="False" SortExpression="ID_USUARIO"></asp:BoundField>
                            <asp:BoundField DataField="USUARIO" HeaderText="Usuario" SortExpression="USUARIO"></asp:BoundField>
                            <asp:BoundField DataField="CLAVE" HeaderText="Clave" Visible="false" SortExpression="CLAVE"></asp:BoundField>
                            <asp:BoundField DataField="idTipoUsu" HeaderText="idTipoUsu" Visible="false" SortExpression="idTipoUsu"></asp:BoundField>
                            <asp:BoundField DataField="descTipoUsu" HeaderText="Area" SortExpression="descTipoUsu"></asp:BoundField>

                          <asp:TemplateField HeaderText="Recuperar">
                              <ItemTemplate>
                                  <asp:ImageButton ID="imgRecuperar" runat="server" ImageUrl="~/iconos/descargar.png"
                                      CommandName="Recuperar" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' ToolTip="Recuperar" />
                              </ItemTemplate>
                          </asp:TemplateField>
                        </Columns>
                        <SelectedRowStyle BackColor="#8ed3e8"></SelectedRowStyle>
                    </asp:GridView>

                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </div>

    <script src="Empleado.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script src="sweetalert2.all.min.js"></script>

</asp:Content>
