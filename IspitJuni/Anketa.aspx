<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Anketa.aspx.cs" Inherits="IspitJuni.Anketa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <asp:Image ID="Image1" runat="server" />
    </div>
    <div class="d-flex flex-row">
        <div>
            <asp:ListBox ID="lbServices" runat="server" AutoPostBack="True" OnSelectedIndexChanged="lbServices_SelectedIndexChanged"></asp:ListBox>
        </div>
        <div>
            <asp:ListBox ID="lbGrades" runat="server" AutoPostBack="True" OnSelectedIndexChanged="lbGrades_SelectedIndexChanged" ></asp:ListBox>
        </div>
    </div>
    <div>
        Grade:
        <asp:TextBox ID="tbGrade" runat="server"></asp:TextBox>
    </div>
    <asp:Label ID="lblError" runat="server" Text=""></asp:Label>
    <asp:Button ID="btnAddGrade" runat="server" Text="Add Grade" OnClick="btnAddGrade_Click" />
    <asp:Button ID="btnConfirm" runat="server" Text="Confirm" OnClick="btnConfirm_Click" />
</asp:Content>
