<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VerVenta.aspx.cs" Inherits="LabSystemPP3.PantallaVenta.VerModificarVenta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="ventas2.css" rel="stylesheet" type="text/css" />
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <!--hago el update en este sql-->
    <asp:SqlDataSource ID="SqlPedido" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="SelectPedidoID"
        UpdateCommandType="StoredProcedure" UpdateCommand="UpdateVenta">
        <SelectParameters>
            <asp:Parameter DefaultValue="0" Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idPedido" Type="Int32"></asp:Parameter>
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="ID_VENTA" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="Fecha_Pago" Type="DateTime"></asp:Parameter>
            <asp:Parameter Name="ID_Pago" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="id_estado_ven" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idEmp" Type="Int32"></asp:Parameter>
        </UpdateParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlProductos" runat="server" ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>" SelectCommandType="StoredProcedure" SelectCommand="SelectDetallePedido">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="ID" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>


    <asp:SqlDataSource ID="SqlMediodPago" runat="server" ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>" SelectCommand="SELECT ID_PAGO, DESC_MP FROM MEDIODEPAGO"></asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlFactura" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        InsertCommandType="StoredProcedure" InsertCommand="InsertFactura" SelectCommandType="StoredProcedure" SelectCommand="selectFacturasVenta"
        DeleteCommandType="StoredProcedure" DeleteCommand="DeleteFacturaVenta">
        <DeleteParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idVenta" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idFactura" Type="Int32"></asp:Parameter>
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="id_venta" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="ID_CLIENTE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="url_ubicacion" Type="String"></asp:Parameter>
            <asp:Parameter Name="nombre" Type="String"></asp:Parameter>
        </InsertParameters>
        <SelectParameters>
            <asp:Parameter Name="idVenta" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlEmpleado" runat="server" ConnectionString="<%$ ConnectionStrings:conexionBD %>" ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="SelectEmpleadoVenta">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SqlVerMedioPago" runat="server"
        ConnectionString="<%$ ConnectionStrings:conexionBD %>"
        ProviderName="<%$ ConnectionStrings:conexionBD.ProviderName %>"
        SelectCommandType="StoredProcedure" SelectCommand="selectMediosDepagodelaVenta">
        <SelectParameters>
            <asp:Parameter Direction="ReturnValue" Name="RETURN_VALUE" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="idVenta" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:SqlDataSource>
    <div class="contenido-central">
        <div class="encabezado">
            <h1>Registrar Venta</h1>
        </div>
        <div class="datos-venta">
            <!-- Detalles de la Venta -->
            <h3>Detalles de la Venta</h3>
            <asp:Label ID="lblIdVenta" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblEstadoVen" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblIdPed" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblIdCli" runat="server" Visible="false"></asp:Label>

            <br />
            <asp:Label ID="Label5" runat="server" Text="Fecha " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblFecha" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label1" runat="server" Text="Cliente " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblNom" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label20" runat="server" Text="Razón social " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblrs" runat="server" Text="" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Ambito " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblAmbito" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label12" runat="server" Text="Total pedido" CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblTotalPedido" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label16" runat="server" Text="Instalacion" CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblInstalacionVenta" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label17" runat="server" Text="Viatico" CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblViaticoVenta" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label18" runat="server" Text="IVA" CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblIvaVenta" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label19" runat="server" Text="Monto de IVA" CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblPrecioConIva" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label6" runat="server" Text="Total " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblTotal" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <asp:Label ID="Label8" runat="server" Text="Descripcion: " CssClass="lblDetalle"></asp:Label>
            <asp:Label ID="lblDesc" runat="server" Text="Label" CssClass="lblDetalle"></asp:Label>
            <br />
            <div id="empleadoVenta">
                <h3>Empleado de venta</h3>
                <asp:DropDownList ID="ddlEmpleado" CssClass="dp Deshabilitar" runat="server" DataTextField="empleado" DataValueField="ID_EMPLEADO_SERVICIO" DataSourceID="SqlEmpleado"></asp:DropDownList>
            </div>

            <!-- Productos -->
            <div class="grid-container">
                <h3>Productos</h3>
                <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" EnableViewState="true" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="GrillaProductos" CssClass="lista" runat="server" DataSourceID="SqlProductos"
                            AutoGenerateColumns="False" AllowPaging="true" PageSize="5" OnPageIndexChanging="GrillaProductos_PageIndexChanging" DataKeyNames="ID_DETALLE_PEDIDO,IdProd">
                            <Columns>
                                <asp:BoundField DataField="ID_DETALLE_PEDIDO" HeaderText="ID_DETALLE_PEDIDO" ReadOnly="True" InsertVisible="False" SortExpression="ID_DETALLE_PEDIDO" Visible="False"></asp:BoundField>
                                <asp:BoundField DataField="IdProd" HeaderText="IdProd" SortExpression="IdProd" Visible="False"></asp:BoundField>
                                <asp:BoundField DataField="ID_STOCK" HeaderText="ID_STOCK" ReadOnly="True" InsertVisible="False" SortExpression="ID_STOCK" Visible="False"></asp:BoundField>
                                <asp:BoundField DataField="DESCRIPCION" HeaderText="Nombre" SortExpression="DESCRIPCION"></asp:BoundField>
                                <asp:BoundField DataField="precio" HeaderText="Precio" SortExpression="precio"></asp:BoundField>
                                <asp:BoundField DataField="CANTIDAD" HeaderText="Cantidad" SortExpression="CANTIDAD"></asp:BoundField>
                                <asp:BoundField DataField="SubTotal" HeaderText="Subtotal" SortExpression="SubTotal"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>


            <!-- Medio de Pago -->
            <div id="mediosPago">
                <h3>Medio de Pago</h3>
                <asp:DropDownList ID="DropDownList1" CssClass="dp Ocultar" runat="server" DataTextField="DESC_MP" DataValueField="ID_PAGO" DataSourceID="SqlMediodPago"></asp:DropDownList>
                <br />
                <asp:FileUpload ID="FileUpload1" CssClass="file-upload Ocultar" runat="server" />
                <asp:Button ID="btnSubirFacturas" CssClass="btnAgregarFacturas Ocultar" runat="server" Text="Agregar Facturas" OnClick="btnSubirFacturas_Click" />

                <div class="grid-container-1">
                    <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" EnableViewState="true" runat="server">
                        <ContentTemplate>

                            <asp:GridView ID="GrillaMedioPago" CssClass="lista" runat="server" AutoGenerateColumns="False"
                                AllowPaging="true" PageSize="3" OnRowCommand="GrillaMedioPago_RowCommand" OnRowDeleting="GrillaMedioPago_RowDeleting" DataKeyNames="ID_PAGO,DESC_MP"
                                OnPageIndexChanging="GrillaMedioPago_PageIndexChanging">
                                <Columns>
                                    <asp:BoundField DataField="ID_PAGO" HeaderText="ID_PAGO" ReadOnly="True" InsertVisible="False" SortExpression="ID_PAGO" Visible="False"></asp:BoundField>
                                    <asp:BoundField DataField="DESC_MP" HeaderText="Medio de pago" SortExpression="medio de pago"></asp:BoundField>

                                </Columns>
                            </asp:GridView>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

            </div>
            <div class="grid-container-1">
                <h3>Facturas</h3>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="GrillaFacturas" runat="server" CssClass="lista" AutoGenerateColumns="False" AllowPaging="true" DataKeyNames="Url,NombreFactura"
                            OnRowCommand="GrillaFacturas_RowCommand" PageSize="3"
                            OnRowDeleting="GrillaFacturas_RowDeleting" OnPageIndexChanging="GrillaFacturas_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="Url" HeaderText="Url" ReadOnly="True" SortExpression="Url"></asp:BoundField>
                                <asp:BoundField DataField="NombreFactura" HeaderText="Nombre" ReadOnly="True" SortExpression="Nombre"></asp:BoundField>
                                <asp:TemplateField HeaderText="Ver">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="verFactura" runat="server" ImageUrl="~/iconos/Ver.png"
                                            ToolTip="Ver factura" CommandName="Select" CommandArgument='<%# Eval("Ver") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        <asp:Label ID="Label7" runat="server" Text=""></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>

            <!-- Fecha de Pago -->
            <div class="contenido-inferior">
                <div class="datos-registro">
                    <h3>Fecha de Pago</h3>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:CheckBox ID="CbFecha" CssClass="lbldatos Ocultar" Visible="false" Enabled="false" runat="server" Text="Agregar fecha" AutoPostBack="true" Checked="false" OnCheckedChanged="CbFecha_CheckedChanged" />
                            <asp:TextBox ID="TbFecha" CssClass="textbox-fecha Deshabilitar" runat="server" TextMode="Date" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </div>
                <div class="section">
                    <asp:UpdatePanel ID="updpLblResOpe" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Label ID="lblResultadoOperacion" runat="server" Text=""></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
            <div>
                <!--Separe este div donde va todo lo relacionado al precio de intalacion, viatico y venta-->
                <!-- viatico de aca -->
                <asp:UpdatePanel ID="udpCBViatico" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div style="display: flex;">
                            <asp:CheckBox ID="CBviatico" runat="server" CssClass="Ocultar" AutoPostBack="true" OnCheckedChanged="CBviatico_CheckedChanged" />
                            <asp:Label ID="Label11" CssClass="Ocultar" runat="server" Text="Viatico"></asp:Label>


                        </div>
                        <asp:TextBox ID="TbViatico" runat="server" CssClass="Ocultar" Text="0" Enabled="false" onkeypress="return isNumberKey(event)"></asp:TextBox>

                        <asp:RangeValidator ID="RangeValidator2" runat="server" ErrorMessage="Coloque 0 si no se sumaran los viaticos" Text="*" ControlToValidate="TbViatico"
                            MinimumValue="0" MaximumValue="2147483647" Type="Integer"></asp:RangeValidator>
                        <br />

                        <asp:Button ID="btnSumar" runat="server" CssClass="Ocultar" Enabled="false" Text="Sumar al precio" OnClick="btnSumar_Click" />
                        <br />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <!-- a aca -->

                <!-- instalacion de aca -->
                <asp:UpdatePanel ID="udpCBInstalacion" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div style="display: flex;">
                            <asp:CheckBox ID="CBinstalacion" runat="server" CssClass="Ocultar" AutoPostBack="true" OnCheckedChanged="CBinstalacion_CheckedChanged" />
                            <asp:Label ID="Label3" CssClass="datosCli Ocultar" runat="server" Text="Instalacion"></asp:Label>


                        </div>
                        <asp:TextBox ID="TbInstalacion" runat="server" CssClass="Ocultar" Text="0" Enabled="false" onkeypress="return isNumberKey(event)"></asp:TextBox>

                        <asp:RangeValidator ID="RangeValidator1" runat="server" ErrorMessage="Coloque 0 si no se sumaran la instalacion" Text="*" ControlToValidate="TbInstalacion"
                            MinimumValue="0" MaximumValue="2147483647" Type="Integer"></asp:RangeValidator>
                        <br />

                        <asp:Button ID="btnSumarInstalacion" runat="server" CssClass="Ocultar" Enabled="false" Text="Sumar al precio" OnClick="btnInstalacion_Click" />
                        <br />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <!-- a aca -->

                <!--iva de aca-->
                <asp:UpdatePanel ID="UdpIva" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <div>
                            <asp:CheckBox ID="cbIva" CssClass="Ocultar" AutoPostBack="true" runat="server" OnCheckedChanged="cbIva_CheckedChanged" />
                            <asp:Label ID="Label10" CssClass="Ocultar" runat="server" Text="Iva"></asp:Label>


                        </div>
                        <asp:TextBox ID="TbIva" TextMode="Number" CssClass="Ocultar" Text="0" Enabled="false" runat="server"></asp:TextBox>
                        <br />
                        <asp:Button ID="btnIva" runat="server" CssClass="Ocultar" Enabled="false" Text="Agregar iva" OnClick="btnIva_Click" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <!-- a aca-->

                <asp:UpdatePanel ID="udpPrecioViatico" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="Label13" CssClass="datosCli Ocultar" runat="server" Text="Total Viatico: $ "></asp:Label>
                        <asp:Label ID="LblViatico" CssClass="datosCli Ocultar" runat="server" Text="0"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <asp:UpdatePanel ID="udpPrecioInstalacion" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="Label9" CssClass="datosCli Ocultar" runat="server" Text="Total Instalacion: $ "></asp:Label>
                        <asp:Label ID="LblInstalacion" CssClass="datosCli Ocultar" runat="server" Text="0"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <asp:UpdatePanel ID="UpdPrecioIva" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="Label21" CssClass="datosCli Ocultar" runat="server" Text="Iva: $ "></asp:Label>
                        <asp:Label ID="lblIva" CssClass="datosCli Ocultar" runat="server" Text="0"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <div>
                    <asp:Label ID="Label4" runat="server" Text="Total pedido: $" CssClass="datosCli Ocultar"></asp:Label>
                    <asp:Label ID="lblMostrarTotalPedido" runat="server" Text="" CssClass="datosCli Ocultar"></asp:Label>
                </div>

                <asp:UpdatePanel ID="udpLblTotal" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="Label14" CssClass="datosCli Ocultar" runat="server" Text="Total: $ "></asp:Label>
                        <asp:Label ID="Label15" CssClass="datosCli Ocultar" runat="server" Text="0"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <div class="boton-agregar">
                    <!--el boton de agregar tambien esta aca, lo podes sacar si queres-->
                    <div class="boton-agregar">
                        <asp:Button ID="btnUpdate" runat="server" CssClass="Ocultar" Text="Modificar Venta" OnClick="btnVenta_Click" />
                    </div>

                </div>
                <!--Separe este div donde va todo lo relacionado al precio de intalacion, viatico y venta-->
            </div>
        </div>
    </div>
    <script src="VentasJS.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
