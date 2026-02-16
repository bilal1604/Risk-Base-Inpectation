Public Class Cracking
    Private Sub year_built_TextChanged(sender As Object, e As EventArgs) Handles year_built.TextChanged
        Step1_Cracking(Me)
    End Sub

    Private Sub ut_thickness_TextChanged(sender As Object, e As EventArgs) Handles ut_thickness.TextChanged
        Step2_Cracking(Me)
    End Sub

    Private Sub DfBSCC_TextChanged(sender As Object, e As EventArgs) Handles DfBSCC.TextChanged
        Step3_Cracking(Me)
    End Sub

    Private Sub fms_TextChanged(sender As Object, e As EventArgs) Handles fms.TextChanged
        Step4_Cracking(Me)
        Step5_Cracking(Me)
    End Sub
End Class