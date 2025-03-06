<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GestorInformes.aspx.cs" Inherits="LabSystemPP3.Pantalla_Informes.Gestor_Informes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
   <link href="informes.css" rel="stylesheet" type="text/css" />

    <div class="container"> 
        <br />
        <table class="tabla-informes">
            <thead>
                <tr>
                    <th>Descripción</th>
                    <th>ver</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td><asp:Label ID="Label1" runat="server" Text="Cinco productos más vendidos"></asp:Label></td>
                    <td><asp:ImageButton ID="imgBtn1" runat="server" ToolTip="Ver informe" ImageUrl="~/iconos/Ver.png" OnClick="imgBtn1_Click" /></td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label2" runat="server" Text="Tres equipos que más requieren reparación"></asp:Label></td>
                    <td><asp:ImageButton ID="btnTop3Servicio" runat="server" ToolTip="Ver informe" ImageUrl="~/iconos/Ver.png" OnClick="btnTop3Servicio_Click" /></td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label3" runat="server" Text="Promedio de ventas mensuales"></asp:Label></td>
                    <td><asp:ImageButton ID="BtnPromedoVentasCli" runat="server" ToolTip="Ver informe" ImageUrl="~/iconos/Ver.png" OnClick="BtnPromedoVentasCli_Click" /></td>
                </tr>
                <tr>
                    <td><asp:Label ID="Label4" runat="server" Text="Promedio de servicios mensuales"></asp:Label></td>
                    <td><asp:ImageButton ID="btnServiciosMens" runat="server" ToolTip="Ver informe" ImageUrl="~/iconos/Ver.png" OnClick="btnServiciosMens_Click" /></td>
                </tr>
            </tbody>
        </table>
    </div>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
