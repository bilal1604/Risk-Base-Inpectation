Public Class login
    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Application.Exit()
    End Sub

    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click

        ' Validasi input
        If String.IsNullOrWhiteSpace(txt_username.Text) OrElse
           String.IsNullOrWhiteSpace(txt_password.Text) Then

            MessageBox.Show(
                "Please enter both username and password.",
                "Login Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Exit Sub
        End If

        ' Autentikasi
        If txt_username.Text = "admin" AndAlso txt_password.Text = "admin" Then

            Dim frm As New Dashbord
            frm.Show()

            Me.Hide() ' PENTING: jangan Hide

        Else
            MessageBox.Show(
                "Invalid username or password.",
                "Authentication Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            txt_password.Clear()
            txt_password.Focus()
        End If

    End Sub


End Class