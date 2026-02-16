Public Module ModuleReset

    Private _isResetRequested As Boolean = False

    Public ReadOnly Property IsResetRequested As Boolean
        Get
            Return _isResetRequested
        End Get
    End Property

    Public Sub ResetAllForm()
        _isResetRequested = True
        For Each frm As Form In Application.OpenForms
            ClearAllTextBox(frm)
        Next
    End Sub

    Public Sub ApplyResetIfNeeded(frm As Form)
        If _isResetRequested Then
            ClearAllTextBox(frm)
        End If
    End Sub

    ' 🔥 WAJIB ADA
    Public Sub EndReset()
        _isResetRequested = False
    End Sub

    Private Sub ClearAllTextBox(parent As Control)
        For Each ctrl As Control In parent.Controls

            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Text = String.Empty
            End If

            If TypeOf ctrl Is ComboBox Then
                Dim cb As ComboBox = DirectCast(ctrl, ComboBox)
                cb.SelectedIndex = -1
                cb.Text = String.Empty
            End If

            If ctrl.HasChildren Then
                ClearAllTextBox(ctrl)
            End If

        Next
    End Sub

End Module
