
using System;
using System.Collections.Generic;
using Microsoft.Reporting.WebForms;

namespace Documentation
{
    public partial class TestReport : System.Web.UI.Page
    {

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            string selectedCertificate = ddlLetterType.SelectedValue;

            if (string.IsNullOrEmpty(selectedCertificate))
            {
                lblError.Text = "Please select a certificate type.";
                return;
            }

            ReportViewer1.Reset();
            ReportViewer1.ProcessingMode = ProcessingMode.Local;

            var parameters = new List<ReportParameter>();
            string reportName;
            string pdfFileName;

            if (selectedCertificate == "ServiceCertificate")
            {
                reportName = "Documentation.Reports.ServiceCertificate.rdlc";
                pdfFileName = "ServiceCertificate.pdf";

                parameters = new List<ReportParameter>
        {
            new ReportParameter("EmployeeName", "John Mathew"),
            new ReportParameter("Country", "India"),
            new ReportParameter("CivilIDPassportNo", "P1234567"),
            new ReportParameter("StartDate", "2022-01-10"),
            new ReportParameter("LastWorkingDate", "2026-10-23"),
            new ReportParameter("Designation", "Software Engineer"),
            new ReportParameter("DocumentRef", "VEC/HR/2026/001"),
            new ReportParameter("DocumentDate", "2026-10-25"),
            new ReportParameter("GenderPronoun", "He/She")
        };
            }
            else if (selectedCertificate == "ConfirmationOfEmployment")
            {
                reportName = "Documentation.Reports.ConfirmationOfEmployment.rdlc";
                pdfFileName = "ConfirmationOfEmployment.pdf";

                parameters = new List<ReportParameter>
        {
            new ReportParameter("EmployeeName", "John Mathew"),
            new ReportParameter("EmploymentContractRef", "VEC/HR/2025/001"),
            new ReportParameter("EmploymentContractDate", "2025-01-01"),
            new ReportParameter("ConfirmationDate", "2025-04-01"),
            new ReportParameter("DocumentRef", "VEC/HR/2025/001"),
            new ReportParameter("DocumentDate", "2025-04-04")
        };
            }
            else if (selectedCertificate == "BankIntimationLetter")
            {
                reportName = "Documentation.Reports.BankIntimationLetter.rdlc";
                pdfFileName = "BankIntimationLetter.pdf";

                parameters = new List<ReportParameter>
    {
            new ReportParameter("DocumentRef", "VEC/HR/2026/003"),
            new ReportParameter("DocumentDate", "2026-12-20"),
            new ReportParameter("BankName", "Bank Muscat"),
            new ReportParameter("EmployeeName", "John Mathew"),
            new ReportParameter("BankAccountNumber", "1234567890"),
            new ReportParameter("LastWorkingDate", "2026-12-20"),
            new ReportParameter("SignatoryName", "Authorised Signatory"),
            new ReportParameter("SignatoryDesignation", "Director")
    };
            }

            else if (selectedCertificate == "EndOfEmploymentContract")
            {
                reportName = "Documentation.Reports.EndOfEmploymentContract.rdlc";
                pdfFileName = "EndOfEmploymentContract.pdf";

                parameters = new List<ReportParameter>
    {
        new ReportParameter("DocumentRef", "VEC/HR/2026/004"),
        new ReportParameter("DocumentDate", "2026-12-20"),
        new ReportParameter("EmployeeName", "John Mathew"),
        new ReportParameter("EmploymentContractRef", "VEC/HR/2025/001"),
        new ReportParameter("EmploymentContractDate", "2025-01-01"),
        new ReportParameter("LastWorkingDate", "2026-12-20"),
        new ReportParameter("SignatoryName", "Authorised Signatory"),
        new ReportParameter("SignatoryDesignation", "Director")
    };
            }


            else if (selectedCertificate == "ResignationAcceptanceLetter")
            {
                reportName = "Documentation.Reports.ResignationAcceptanceLetter.rdlc";
                pdfFileName = "ResignationAcceptanceLetter.pdf";

                parameters = new List<ReportParameter>
    {
        new ReportParameter("DocumentRef", "VEC/HR/2026/005"),
        new ReportParameter("DocumentDate", "2026-12-20"),
        new ReportParameter("EmployeeName", "John Mathew"),
        new ReportParameter("ResignationDate", "2026-12-15"),
        new ReportParameter("JobTitle", "Software Engineer"),
        new ReportParameter("LastWorkingDate", "2027-01-15")
    };
            }

            else if (selectedCertificate == "SalaryTransferLetterExpatriate")
            {
                reportName = "Documentation.Reports.SalaryTransferLetter_Expatriate.rdlc";
                pdfFileName = "SalaryTransferLetter_Expatriate.pdf";

                parameters = new List<ReportParameter>
    {
        new ReportParameter("DocumentRef", "VEC/HR/2026/006"),
        new ReportParameter("DocumentDate", "2026-12-20"),

        new ReportParameter("BankName", "Bank Muscat"),
        new ReportParameter("BankAddress", "Muscat, Sultanate of Oman"),

        new ReportParameter("EmployeeName", "John Mathew"),
        new ReportParameter("Designation", "Software Engineer"),
        new ReportParameter("DateOfJoining", "2022-01-10"),

        new ReportParameter("EmploymentConfirmed", "Confirmed"),

        new ReportParameter("MonthlyRemuneration", "OMR 1,200"),
        new ReportParameter("EndOfServiceBenefit", "OMR 3,500"),
        new ReportParameter("EOSAsOfDate", "2026-12-20"),

        new ReportParameter("BankAccountNumber", "1234567890"),
        new ReportParameter("GenderPronoun", "He"),

        new ReportParameter("SignatoryName", "Authorised Signatory")
    };
            }


            else if (selectedCertificate == "SalaryTransferLetterOmani")
            {
                reportName = "Documentation.Reports.SalaryTransferLetter_Omani.rdlc";
                pdfFileName = "SalaryTransferLetter_Omani.pdf";

                parameters = new List<ReportParameter>
    {
        new ReportParameter("DocumentRef", "VEC/HR/2026/007"),
        new ReportParameter("DocumentDate", "2026-12-20"),

        new ReportParameter("BankName", "Bank Muscat"),
        new ReportParameter("BankAddress", "Muscat, Sultanate of Oman"),

        new ReportParameter("EmployeeName", "Ahmed Said"),
        new ReportParameter("Designation", "Software Engineer"),
        new ReportParameter("DateOfJoining", "2022-01-10"),

        new ReportParameter("EmploymentConfirmed", "Yes"),

        new ReportParameter("MonthlyRemuneration", "OMR 1,200 (One Thousand Two Hundred Omani Rials only)"),

        new ReportParameter("BankAccountNumber", "1234567890"),

        new ReportParameter("GenderPronoun", "his"),
        new ReportParameter("SignatoryName", "Authorised Signatory")
    };
            }

            else
            {
                lblError.Text = "Invalid certificate selection.";
                return;
            }


            ReportViewer1.LocalReport.ReportEmbeddedResource = reportName;

            ReportViewer1.LocalReport.SetParameters(parameters);
            ReportViewer1.LocalReport.Refresh();

            string mimeType;
            string encoding;
            string fileNameExtension;
            string[] streams;
            Warning[] warnings;

            byte[] pdfBytes = ReportViewer1.LocalReport.Render(
                "PDF",
                null,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);

            Response.Clear();
            Response.ContentType = "application/pdf";

            Response.AddHeader(
                "Content-Disposition",
                "inline; filename=" + pdfFileName);

            Response.BinaryWrite(pdfBytes);
            Response.Flush();

            Context.ApplicationInstance.CompleteRequest();
        }

    }
}
