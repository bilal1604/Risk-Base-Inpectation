Public Class CoF2


    Private Sub ReductionFactor_7_KeyDown(sender As Object, e As KeyEventArgs) Handles ReductionFactor_7.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True ' cegah bunyi beep
            step10_COF(Me)
        End If
    End Sub



    Private Sub Component_mass_4_KeyDown(sender As Object, e As KeyEventArgs) Handles Component_mass_4.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True ' cegah bunyi beep
            step6_COF(Me)

        End If
    End Sub


    Private Sub Component_mass_4_TextChanged(sender As Object, e As EventArgs) Handles Component_mass_4.TextChanged
        step6_COF(Me)

    End Sub

    Private Sub ReductionFactor_7_TextChanged(sender As Object, e As EventArgs) Handles ReductionFactor_7.TextChanged
        step10_COF(Me)

    End Sub
End Class