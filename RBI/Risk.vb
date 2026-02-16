Public Class Risk
    Private Sub Risk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        step1_Risk(Me)
        step2_Risk_category(Me)
        step3_Risk_Level(Me)
    End Sub

    Private Sub btn_reset_Click(sender As Object, e As EventArgs) Handles btn_reset.Click
        ModuleReset.ResetAllForm()
    End Sub
End Class