Public Class CoF3
    Private Sub CoF3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        step13_ComponentDamage_AutoIgnitionNotLikely(Me)
    End Sub

    Private Sub factmit_TextChanged(sender As Object, e As EventArgs) Handles factmit.TextChanged
        step15_CACMD(Me)
    End Sub
End Class