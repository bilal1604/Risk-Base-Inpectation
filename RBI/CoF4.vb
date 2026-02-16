Public Class CoF4
    Private Sub CoF4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModuleReset.ApplyResetIfNeeded(Me)
    End Sub

    Private Sub ComponentType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComponentType.SelectedIndexChanged
        step23_GFF(Me)
    End Sub

End Class