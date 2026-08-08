<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Student.aspx.cs"
    Inherits="StudentWebFormsCRUD.Student" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>Student Management</title>

    <style>
        body {
            font-family: Arial;
            margin: 40px;
        }

        .container {
            width: 500px;
            margin: auto;
        }

        .form-control {
            width: 100%;
            padding: 8px;
            margin-bottom: 10px;
        }

        .btn {
            padding: 8px 15px;
            margin-right: 5px;
        }

        .message {
            color: green;
            font-weight: bold;
        }
    </style>
</head>

<body>

<form id="form1" runat="server">

    <div class="container">

        <h2>Student Management</h2>

        <asp:Label ID="lblId" runat="server"
            Text="ID"></asp:Label>

        <asp:TextBox ID="txtId"
            runat="server"
            CssClass="form-control">
        </asp:TextBox>


        <asp:Label ID="lblFirstName"
            runat="server"
            Text="First Name">
        </asp:Label>

        <asp:TextBox ID="txtFirstName"
            runat="server"
            CssClass="form-control">
        </asp:TextBox>


        <asp:Label ID="lblLastName"
            runat="server"
            Text="Last Name">
        </asp:Label>

        <asp:TextBox ID="txtLastName"
            runat="server"
            CssClass="form-control">
        </asp:TextBox>


        <asp:Label ID="lblAge"
            runat="server"
            Text="Age">
        </asp:Label>

        <asp:TextBox ID="txtAge"
            runat="server"
            CssClass="form-control">
        </asp:TextBox>


        <br />

        <asp:Button ID="btnInsert"
            runat="server"
            Text="Insert"
            CssClass="btn"
            OnClick="btnInsert_Click" />

        <asp:Button ID="btnUpdate"
            runat="server"
            Text="Update"
            CssClass="btn"
            OnClick="btnUpdate_Click" />

        <asp:Button ID="btnDelete"
            runat="server"
            Text="Delete"
            CssClass="btn"
            OnClick="btnDelete_Click" />

        <asp:Button ID="btnFind"
            runat="server"
            Text="Find"
            CssClass="btn"
            OnClick="btnFind_Click" />

        <br />
        <br />

        <asp:Label ID="lblMessage"
            runat="server"
            CssClass="message">
        </asp:Label>

    </div>

</form>

</body>
</html>
