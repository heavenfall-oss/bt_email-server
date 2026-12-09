using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace GmailWinForms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        layoutEmail = new TableLayoutPanel();
        lblFrom = new Label();
        txtFrom = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblTo = new Label();
        txtTo = new TextBox();
        lblSubject = new Label();
        txtSubject = new TextBox();
        lblBody = new Label();
        txtBody = new TextBox();
        lblFile = new Label();
        txtFile = new TextBox();
        btnChoose = new Button();
        lblStatus = new Label();
        btnSend = new Button();
        layoutEmail.SuspendLayout();
        SuspendLayout();

        layoutEmail.ColumnCount = 3;
        layoutEmail.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        layoutEmail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutEmail.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        layoutEmail.Controls.Add(lblFrom, 0, 0);
        layoutEmail.Controls.Add(txtFrom, 1, 0);
        layoutEmail.Controls.Add(lblPassword, 0, 1);
        layoutEmail.Controls.Add(txtPassword, 1, 1);
        layoutEmail.Controls.Add(lblTo, 0, 2);
        layoutEmail.Controls.Add(txtTo, 1, 2);
        layoutEmail.Controls.Add(lblSubject, 0, 3);
        layoutEmail.Controls.Add(txtSubject, 1, 3);
        layoutEmail.Controls.Add(lblBody, 0, 4);
        layoutEmail.Controls.Add(txtBody, 1, 4);
        layoutEmail.Controls.Add(lblFile, 0, 5);
        layoutEmail.Controls.Add(txtFile, 1, 5);
        layoutEmail.Controls.Add(btnChoose, 2, 5);
        layoutEmail.Controls.Add(lblStatus, 0, 6);
        layoutEmail.Controls.Add(btnSend, 2, 6);
        layoutEmail.Dock = DockStyle.Fill;
        layoutEmail.Location = new Point(0, 0);
        layoutEmail.Name = "layoutEmail";
        layoutEmail.Padding = new Padding(16);
        layoutEmail.RowCount = 7;
        layoutEmail.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layoutEmail.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layoutEmail.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layoutEmail.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layoutEmail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutEmail.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        layoutEmail.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        layoutEmail.SetColumnSpan(txtFrom, 2);
        layoutEmail.SetColumnSpan(txtPassword, 2);
        layoutEmail.SetColumnSpan(txtTo, 2);
        layoutEmail.SetColumnSpan(txtSubject, 2);
        layoutEmail.SetColumnSpan(txtBody, 2);
        layoutEmail.SetColumnSpan(lblStatus, 2);
        layoutEmail.Size = new Size(700, 440);
        layoutEmail.TabIndex = 0;

        lblFrom.Anchor = AnchorStyles.Left;
        lblFrom.AutoSize = true;
        lblFrom.Name = "lblFrom";
        lblFrom.TabIndex = 0;
        lblFrom.Text = "Gmail người gửi";

        txtFrom.AccessibleName = "Gmail người gửi";
        txtFrom.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFrom.Name = "txtFrom";
        txtFrom.TabIndex = 1;

        lblPassword.Anchor = AnchorStyles.Left;
        lblPassword.AutoSize = true;
        lblPassword.Name = "lblPassword";
        lblPassword.TabIndex = 2;
        lblPassword.Text = "App Password";

        txtPassword.AccessibleName = "App Password";
        txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.Name = "txtPassword";
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.TabIndex = 3;

        lblTo.Anchor = AnchorStyles.Left;
        lblTo.AutoSize = true;
        lblTo.Name = "lblTo";
        lblTo.TabIndex = 4;
        lblTo.Text = "Email người nhận";

        txtTo.AccessibleName = "Email người nhận";
        txtTo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtTo.Name = "txtTo";
        txtTo.TabIndex = 5;

        lblSubject.Anchor = AnchorStyles.Left;
        lblSubject.AutoSize = true;
        lblSubject.Name = "lblSubject";
        lblSubject.TabIndex = 6;
        lblSubject.Text = "Tiêu đề";

        txtSubject.AccessibleName = "Tiêu đề";
        txtSubject.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSubject.Name = "txtSubject";
        txtSubject.TabIndex = 7;

        lblBody.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBody.AutoSize = true;
        lblBody.Margin = new Padding(3, 8, 3, 3);
        lblBody.Name = "lblBody";
        lblBody.TabIndex = 8;
        lblBody.Text = "Nội dung";

        txtBody.AccessibleName = "Nội dung";
        txtBody.AcceptsReturn = true;
        txtBody.Dock = DockStyle.Fill;
        txtBody.Multiline = true;
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.Name = "txtBody";
        txtBody.TabIndex = 9;

        lblFile.Anchor = AnchorStyles.Left;
        lblFile.AutoSize = true;
        lblFile.Name = "lblFile";
        lblFile.TabIndex = 10;
        lblFile.Text = "Tệp đính kèm";

        txtFile.AccessibleName = "Tệp đính kèm";
        txtFile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFile.Name = "txtFile";
        txtFile.ReadOnly = true;
        txtFile.TabStop = false;
        txtFile.TabIndex = 11;

        btnChoose.Dock = DockStyle.Fill;
        btnChoose.Name = "btnChoose";
        btnChoose.TabIndex = 12;
        btnChoose.Text = "Chọn tệp…";
        btnChoose.UseVisualStyleBackColor = true;
        btnChoose.Click += btnChoose_Click;

        lblStatus.Anchor = AnchorStyles.Left;
        lblStatus.AutoSize = true;
        lblStatus.Name = "lblStatus";
        lblStatus.TabIndex = 13;
        lblStatus.Text = "Sẵn sàng";

        btnSend.Dock = DockStyle.Fill;
        btnSend.Name = "btnSend";
        btnSend.TabIndex = 14;
        btnSend.Text = "Gửi email";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += btnSend_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(700, 440);
        Controls.Add(layoutEmail);
        MinimumSize = new Size(540, 380);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gửi email bằng Gmail";
        layoutEmail.ResumeLayout(false);
        layoutEmail.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel layoutEmail;
    private Label lblFrom;
    private TextBox txtFrom;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblTo;
    private TextBox txtTo;
    private Label lblSubject;
    private TextBox txtSubject;
    private Label lblBody;
    private TextBox txtBody;
    private Label lblFile;
    private TextBox txtFile;
    private Button btnChoose;
    private Label lblStatus;
    private Button btnSend;
}
