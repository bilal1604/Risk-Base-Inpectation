Public Class Thinning
    Private Sub Thinning_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub build_years_TextChanged(sender As Object, e As EventArgs) Handles build_years.TextChanged
        Step1_Thinning(Me)
    End Sub

    Private Sub thickness_privious_TextChanged(sender As Object, e As EventArgs) Handles thickness_privious.TextChanged
        Step2_Thinning(Me)
    End Sub

    Private Sub YS_TextChanged(sender As Object, e As EventArgs) Handles YS.TextChanged
        Step3_Thinning(Me)
    End Sub

    Private Sub weld_joint_TextChanged(sender As Object, e As EventArgs) Handles weld_joint.TextChanged
        Step4_Thinning(Me)
    End Sub

    Private Sub prp3_TextChanged(sender As Object, e As EventArgs) Handles prp3.TextChanged
        Step5_Thinning(Me)
    End Sub

    Private Sub Ds3_TextChanged(sender As Object, e As EventArgs) Handles Ds3.TextChanged
        Step7_Thinning(Me)
        dfbthin_DF_Cracking = dfbthin_DF.Text
    End Sub

    Private Sub dfbthin_DF_TextChanged(sender As Object, e As EventArgs) Handles dfbthin_DF.TextChanged
        dfbthin_DF_Cracking = dfbthin_DF.Text
    End Sub
End Class