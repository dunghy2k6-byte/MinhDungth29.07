Namespace My
    Partial Friend Class MyApplication

        Private Sub MyApplication_Startup(sender As Object, e As Microsoft.VisualBasic.ApplicationServices.StartupEventArgs) Handles Me.Startup
            ' Mở FormLogin từ project WinFormsApp1
            Dim login As New WinFormsApp1.FormLogin()
            If login.ShowDialog() <> DialogResult.OK Then
                ' Nếu không login thành công -> hủy start
                e.Cancel = True
            End If
        End Sub

    End Class
End Namespace
