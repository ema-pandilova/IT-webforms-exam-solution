<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Najava.aspx.cs" Inherits="IspitJuni.Najava" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="center-row">
        <div>
            <asp:Label ID="lblName" runat="server" Text="Name"></asp:Label>
            <asp:TextBox ID="tbName" runat="server"></asp:TextBox>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="The name format is invalid" ControlToValidate="tbName" ValidationExpression="^[A-Za-z]+"></asp:RegularExpressionValidator>
        </div>
        <div>
            <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
            <asp:TextBox ID="tbPassword" runat="server"></asp:TextBox>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="The password should contain only letters and digits" ControlToValidate="tbPassword" ValidationExpression="\w+"></asp:RegularExpressionValidator>
        </div>
        <div>
            <asp:Label ID="lblEmail" runat="server" Text="Email"></asp:Label>
            <asp:TextBox ID="tbEmail" runat="server"></asp:TextBox>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="The email is in invalid format" ControlToValidate="tbEmail" ValidationExpression=".+@.+\..+"></asp:RegularExpressionValidator>
        </div>
        <div>
            <asp:Label ID="lblNajava" runat="server" Text="Najavi se:"></asp:Label>
        </div>
        <div class="d-flex flex-row">
            <asp:Button ID="btnMon" runat="server" Text="Ministerstvo za obrazovanie" OnClick="btnMon_Click" />
            <asp:Button ID="btnMer" runat="server" Text="Ministerstvo za energitika" OnClick="btnMer_Click" />
            <asp:Button ID="btnMz" runat="server" Text="Ministerstvo za zdravstvo" OnClick="btnMz_Click" />
        </div>
    </div>
</asp:Content>
