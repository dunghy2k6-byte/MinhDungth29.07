Public Class FormLogin
    Inherits System.Windows.Forms.Form

    Friend WithEvents txtUser As TextBox
    Friend WithEvents txtPass As TextBox
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblUser As Label
    Friend WithEvents lblPass As Label
    Friend WithEvents lblTitle As Label

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.txtUser = New System.Windows.Forms.TextBox()
        Me.txtPass = New System.Windows.Forms.TextBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.lblPass = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()

        ' --- Label Tiêu đề ---
        Me.lblTitle.Text = "Đăng Nhập"
        Me.lblTitle.Font = New Font("Arial", 14, FontStyle.Bold)
        Me.lblTitle.Location = New Point(120, 20)
        Me.lblTitle.AutoSize = True

        ' --- Label User ---
        Me.lblUser.Text = "User"
        Me.lblUser.Location = New Point(40, 70)
        Me.lblUser.AutoSize = True

        ' --- Label Pass ---
        Me.lblPass.Text = "Pass"
        Me.lblPass.Location = New Point(40, 110)
        Me.lblPass.AutoSize = True

        ' --- TextBox User ---
        Me.txtUser.Location = New Point(100, 70)
        Me.txtUser.Size = New Size(150, 20)

        ' --- TextBox Pass ---
        Me.txtPass.Location = New Point(100, 110)
        Me.txtPass.Size = New Size(150, 20)
        Me.txtPass.PasswordChar = "*"c

        ' --- Button Login ---
        Me.btnLogin.Text = "Login"
        Me.btnLogin.Location = New Point(70, 160)

        ' --- Button Cancel ---
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.Location = New Point(160, 160)

        ' --- Form ---
        Me.Text = "Form Login"
        Me.ClientSize = New Size(320, 240)

        ' Add controls vào form
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.lblPass)
        Me.Controls.Add(Me.txtUser)
        Me.Controls.Add(Me.txtPass)
        Me.Controls.Add(Me.btnLogin)
        Me.Controls.Add(Me.btnCancel)
    End Sub

    ' === Sự kiện ===
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim user As String = txtUser.Text.Trim()
        Dim pass As String = txtPass.Text.Trim()

        If user = "admin" AndAlso pass = "123" Then
            Me.Hide()
            Dim frm As New Form1()
            frm.ShowDialog()
            Application.Exit()
        Else
            MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        txtUser.Clear()
        txtPass.Clear()
        txtUser.Focus()
    End Sub
End Class
