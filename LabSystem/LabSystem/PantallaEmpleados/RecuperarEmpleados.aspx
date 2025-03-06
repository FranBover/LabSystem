<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RecuperarEmpleados.aspx.cs" Inherits="LabSystemPP3.PantallaEmpleados.RecuperarEmpleados" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link rel="stylesheet" href="VentanaModal.css" />




    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <asp:SqlDataSource ID="SqlEmpleado" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="SelectEmpleadoAllBorrado"
        DeleteCommandType="StoredProcedure" DeleteCommand="EliminarRecuperarEmpleado"
        UpdateCommandType="StoredProcedure" UpdateCommand="UpdateEmpleado"
        InsertCommandType="StoredProcedure" InsertCommand="InsertEmpleado">
        <DeleteParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idEmpleado" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="visible" Type="Int32"></asp:Parameter>
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="dni" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="nombre" Type="String"></asp:Parameter>
            <asp:Parameter Name="apellido" Type="String"></asp:Parameter>
            <asp:Parameter Name="telefono" Type="String"></asp:Parameter>
            <asp:Parameter Name="email" Type="String"></asp:Parameter>
            <asp:Parameter Name="idEmpleado" Type="Int32" Direction="Output" />
        </InsertParameters>
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idEmp" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="dni" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="nombre" Type="String"></asp:Parameter>
            <asp:Parameter Name="apellido" Type="String"></asp:Parameter>
            <asp:Parameter Name="telefono" Type="String"></asp:Parameter>
            <asp:Parameter Name="email" Type="String"></asp:Parameter>
        </UpdateParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlBuscarEmpleado" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="SelectEmpleadoBorrado">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="nom" Type="String"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqltipoEmp" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="SelectTipoEmpleado">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>


    <div class="contenido-central">

        <h1>Empleados</h1>

        <!-- Barra de búsqueda -->
        <div class="search-bar">
            <asp:TextBox CssClass="Inp" ID="txtBuscar" runat="server" onkeypress="Buscar(event)" placeholder="Ingrese Nombre"></asp:TextBox>
            <asp:Button CssClass="search-button" ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />

        </div>

        <asp:SqlDataSource ID="SqlAreas" runat="server"
            ConnectionString="<%$ ConnectionStrings:conexionBD %>"
            InsertCommandType="StoredProcedure" InsertCommand="InsertAreaEmpleado"
            SelectCommandType="StoredProcedure" SelectCommand="SelectAreaEmpleado"
            UpdateCommandType="StoredProcedure" UpdateCommand="ModificarAreaEmpleado">
            <InsertParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idEmp" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idArea" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="visible" Type="Int32"></asp:Parameter>
            </InsertParameters>
            <SelectParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idEmp" Type="Int32"></asp:Parameter>
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idEmp" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="idArea" Type="Int32"></asp:Parameter>
                <asp:Parameter Name="visible" Type="Int32"></asp:Parameter>
            </UpdateParameters>
        </asp:SqlDataSource>

        <!-- Contenedor de la grilla con scroll -->
        <div class="grid-container">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" EnablePartialRendering="true">
                <ContentTemplate>
                    <asp:GridView ID="GrillaEmpleado" CssClass="lista" runat="server" OnRowCommand="GrillaEmpleado_RowCommand" AutoGenerateColumns="False"
                        AllowPaging="true" PageSize="5" OnPageIndexChanging="GrillaEmpleado_PageIndexChanging"
                        DataKeyNames="ID_EMPLEADO_SERVICIO,ID_CONTACTO,DNI_EMP,NOMBRE_EMP,APELLIDO_EMP,Telefono,Email">
                        <Columns>
                            <asp:BoundField DataField="ID_EMPLEADO_SERVICIO" HeaderText="ID" ReadOnly="True" InsertVisible="False" SortExpression="ID_EMPLEADO_SERVICIO"></asp:BoundField>
                            <asp:BoundField DataField="DNI_EMP" HeaderText="Dni" SortExpression="DNI_EMP"></asp:BoundField>
                            <asp:BoundField DataField="NOMBRE_EMP" HeaderText="Nombre" SortExpression="NOMBRE_EMP"></asp:BoundField>
                            <asp:BoundField DataField="APELLIDO_EMP" HeaderText="Apellido" SortExpression="APELLIDO_EMP"></asp:BoundField>
                            <asp:BoundField DataField="Telefono" HeaderText="Telefono" SortExpression="Telefono"></asp:BoundField>
                            <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email"></asp:BoundField>
                            <asp:BoundField DataField="ID_CONTACTO" HeaderText="ID_CONTACTO" ReadOnly="True" InsertVisible="False" Visible="false" SortExpression="ID_CONTACTO"></asp:BoundField>

                            <asp:TemplateField HeaderText="Recuperar">
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgRecuperar" runat="server" ImageUrl="~/iconos/descargar.png"
                                        CommandName="Recuperar" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' ToolTip="Recuperar" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Areas">
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgAreas" runat="server" ImageUrl="~/iconos/Ver.png"
                                        ToolTip="Ver areas" CommandName="Areas" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <SelectedRowStyle BackColor="#8ed3e8"></SelectedRowStyle>
                    </asp:GridView>

                </ContentTemplate>
            </asp:UpdatePanel>

        </div>

        <!--**********************************************************************************-->

        <div class="modal-container" id="modal-containerVerAreas">
            <div class="modal-body-areas" id="VentanaVerAreas">
                <div class="modal-header">
                    <h4>Areas del empleado</h4>
                </div>

                <div class="modal-content">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Always">
                        <ContentTemplate>
                            <asp:GridView ID="GridViewAreas" CssClass="lista" runat="server" AutoGenerateColumns="False">
                                <Columns>
                                    <asp:BoundField DataField="idTipoEmp" HeaderText="idÁreas" Visible="false" />
                                    <asp:BoundField DataField="descTipoEmp" HeaderText="Áreas" />
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </div>


                <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                        <asp:Button ID="btnCerrarAreas" CssClass="upd-cerrar" runat="server" Text="&times;" OnClick="btnCerrarAreas_Click" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <script src="Empleado.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
