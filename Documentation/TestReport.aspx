
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="TestReport.aspx.cs"
    Inherits="Documentation.TestReport" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms"
    Namespace="Microsoft.Reporting.WebForms"
    TagPrefix="rsweb" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>HR Letter Generator</title>

    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            padding: 35px 20px;
            font-family: Arial, sans-serif;
            background: #f3f5f4;
            color: #252b28;
        }

        .page {
            max-width: 1000px;
            margin: auto;
        }

        .page-header {
            margin-bottom: 25px;
        }

        .page-header h1 {
            margin: 0 0 8px;
            font-size: 27px;
            color: #176b45;
        }

        .page-header p {
            margin: 0;
            color: #6b7280;
            font-size: 14px;
        }

        .card {
            background: #ffffff;
            border: 1px solid #e0e5e1;
            border-radius: 10px;
            padding: 28px;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.04);
        }

        .section-title {
            margin: 0 0 22px;
            padding-bottom: 12px;
            border-bottom: 1px solid #e5e9e6;
            font-size: 17px;
            color: #176b45;
        }

        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px 24px;
        }

        .field {
            display: flex;
            flex-direction: column;
            gap: 8px;
            min-width: 0;
        }

        .field label {
            font-size: 13px;
            font-weight: 600;
            color: #37413b;
        }

        .control {
            width: 100%;
            min-height: 42px;
            padding: 10px 12px;
            border: 1px solid #cfd7d1;
            border-radius: 6px;
            background: #fff;
            color: #252b28;
            font-family: inherit;
            font-size: 14px;
        }

        .control:focus {
            outline: none;
            border-color: #198754;
            box-shadow: 0 0 0 3px rgba(25, 135, 84, 0.12);
        }

        .hint {
            font-size: 12px;
            color: #7b827d;
        }

        .gender-options {
            display: flex;
            gap: 22px;
            align-items: center;
            min-height: 42px;
        }

        .gender-options label {
            display: inline-flex;
            align-items: center;
            gap: 7px;
            font-weight: normal;
            cursor: pointer;
        }

        .actions {
            display: flex;
            justify-content: flex-end;
            margin-top: 28px;
            padding-top: 22px;
            border-top: 1px solid #e5e9e6;
        }

        .primary-button {
            min-height: 44px;
            padding: 0 22px;
            border: none;
            border-radius: 6px;
            background: #198754;
            color: #fff;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
        }

        .primary-button:hover {
            background: #146c43;
        }

        .error-message {
            display: block;
            margin-top: 16px;
            color: #c62828;
            font-size: 13px;
        }

        @media (max-width: 650px) {
            body {
                padding: 20px 12px;
            }

            .card {
                padding: 20px;
            }

            .form-grid {
                grid-template-columns: 1fr;
            }

            .actions .primary-button {
                width: 100%;
            }
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

    <div class="page">

        <div class="page-header">
            <h1>HR Letter Generator</h1>
            <h2 class="section-title">Certificate Details</h2>
        </div>

        <div class="card">

            <h2 class="section-title">Service Certificate Details</h2>

            <div class="form-grid">
    <div class="field">
        <label for="ddlLetterType">Certificate Type *</label>

        <asp:DropDownList ID="ddlLetterType"
    runat="server"
    CssClass="control">
    <asp:ListItem Text="-- Select Certificate --" Value="" />
    <asp:ListItem Text="Service Certificate"
        Value="ServiceCertificate" />
    <asp:ListItem Text="Confirmation of Employment"
        Value="ConfirmationOfEmployment" />
    <asp:ListItem Text="Bank Intimation Letter"
        Value="BankIntimationLetter" />
    <asp:ListItem Text="End of Employment Contract"
        Value="EndOfEmploymentContract" />
    <asp:ListItem Text="Resignation Acceptance Letter"
        Value="ResignationAcceptanceLetter" />
    <asp:ListItem Text="Salary Transfer Letter - Expatriate Employee"
        Value="SalaryTransferLetterExpatriate" />
    <asp:ListItem Text="Salary Transfer Letter - Omani"
        Value="SalaryTransferLetterOmani" />
</asp:DropDownList>
    </div>
</div>

            <div class="actions">
                <asp:Button ID="btnGenerate"
                    runat="server"
                    Text="Generate PDF"
                    CssClass="primary-button"
                    OnClick="btnGenerate_Click" />
            </div>

            <asp:Label ID="lblError"
                runat="server"
                CssClass="error-message"
                EnableViewState="false" />
            <rsweb:ReportViewer ID="ReportViewer1"
                runat="server"
                ProcessingMode="Local"
                Visible="false">
            </rsweb:ReportViewer>

        </div>

    </div>

</form>
</body>
</html>
