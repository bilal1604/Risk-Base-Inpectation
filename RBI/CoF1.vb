Public Class CoF1


    Private Sub rep_fluid_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rep_fluid.SelectedIndexChanged
        step1_COF(Me)
    End Sub



    Private Sub pipe_diameter_2_TextChanged(sender As Object, e As EventArgs) Handles pipe_diameter_2.TextChanged
        step3_COF(Me)
    End Sub

    Private Sub model_release_3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles model_release_3.SelectedIndexChanged
        step4_COF(Me)
    End Sub

    Private Sub operating_press_3_TextChanged(sender As Object, e As EventArgs) Handles operating_press_3.TextChanged
        step5_COF(Me)
    End Sub

    Private Sub CoF1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModuleReset.ApplyResetIfNeeded(Me)
    End Sub

    Private Sub op_temp_KeyDown(sender As Object, e As KeyEventArgs) Handles op_temp.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True ' cegah bunyi beep
            step2_COF(Me)
            pipe_diameter_2.Focus()
        End If
    End Sub

    Private Sub op_temp_TextChanged(sender As Object, e As EventArgs) Handles op_temp.TextChanged
        step2_COF(Me)

    End Sub
End Class