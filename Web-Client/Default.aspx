<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebApplication_Excersize03.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>My First Web Application</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Temperature Converter</h1>
            <!-- Fahrenheit to Celsius -->
            <label for="F2CInputTextBox">Fahrenheit to Celsius →</label>
            <asp:TextBox 
                ID="F2CInputTextBox" 
                runat="server" 
                AutoPostBack="true" 
                OnTextChanged="F2CInputTextBox_TextChanged" 
                Height="22px" Width="74px"></asp:TextBox>
            <asp:Button ID="F2CConfirm" runat="server" Height="23px" OnClick="Button1_Click" Text="Confirm" Width="64px" />
            <asp:Label ID="F2COutputLabel" runat="server" Text="Result →" Style="margin-left:15px;"></asp:Label>
            <br /><br />

            <!-- Celsius to Fahrenheit -->
            <label for="C2FInputTextBox">Celsius to Fahrenheit →</label>
            <asp:TextBox 
                ID="C2FInputTextBox"
                runat="server" 
                AutoPostBack="true"
                OnTextChanged="C2FInputTextBox_TextChanged" Width="74px"></asp:TextBox>
            <asp:Button ID="C2FConfirm" runat="server" Height="23px" OnClick="Button2_Click" Text="Confirm" Width="64px" />
            <asp:Label ID="C2FOutputLabel" runat="server" Text="Result →" Style="margin-left:15px;"></asp:Label>
            <br /><br />


            <!-- Sorting Service -->
            <h1>Numebers Sorting: Least to Greatest</h1>
            <label for="NumbersInputTextBox">Input Numbers Seperated by Commas (eg. 4,5,1) →</label>
            <asp:TextBox 
                ID="NumbersInputTextBox" 
                runat="server" 
                OnTextChanged="NumbersInputTextBox_TextChanged" Width="200px" style="margin-bottom: 0px"></asp:TextBox>
            <asp:Button ID="SortConfirmButton" runat="server" Text="Confirm" OnClick="SortConfirmButton_Click" />
            <br /><br />
            <asp:Label ID="SortingOutputLabel" runat="server" Text="Result →"></asp:Label>
         </div>

        <p>
            
            </p>

    </form>
</body>
</html>
