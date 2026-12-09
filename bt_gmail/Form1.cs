using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace GmailWinForms;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnChoose_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn tệp đính kèm",
            Filter = "Tất cả tệp (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
            txtFile.Text = dialog.FileName;
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        string password = txtPassword.Text.Replace(" ", "").Trim();
        if (!MailAddress.TryCreate(txtFrom.Text.Trim(), out var from) ||
            !MailAddress.TryCreate(txtTo.Text.Trim(), out var to))
        {
            MessageBox.Show(this, "Hãy nhập địa chỉ email gửi và nhận hợp lệ.");
            return;
        }

        if (password.Length == 0)
        {
            MessageBox.Show(this, "Hãy nhập App Password của tài khoản gửi.");
            return;
        }

        btnSend.Enabled = false;
        lblStatus.Text = "Đang gửi…";

        try
        {
            using var message = new MailMessage(from, to)
            {
                Subject = txtSubject.Text.Trim(),
                SubjectEncoding = Encoding.UTF8,
                Body = txtBody.Text,
                BodyEncoding = Encoding.UTF8
            };

            if (txtFile.Text.Length > 0)
            {
                message.Attachments.Add(new Attachment(txtFile.Text)
                {
                    NameEncoding = Encoding.UTF8
                });
            }

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(from.Address, password)
            };
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));

            await smtp.SendMailAsync(message, timeout.Token);
            lblStatus.Text = "Gmail đã chấp nhận email.";
        }
        catch (OperationCanceledException)
        {
            lblStatus.Text = "Hết thời gian chờ. Kiểm tra thư đã gửi trước khi thử lại.";
        }
        catch (SmtpException ex)
        {
            lblStatus.Text = "Không thể gửi email.";
            MessageBox.Show(this, ex.GetBaseException().Message, "Lỗi SMTP");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            lblStatus.Text = "Không đọc được tệp đính kèm.";
            MessageBox.Show(this, ex.Message, "Lỗi tệp");
        }
        finally
        {
            btnSend.Enabled = true;
        }
    }
}
