Module ModuleRisk

    Public pof_risk As String = ""
    Public ca_risk As String = ""
    Public pof_catagory_risk As String = ""
    Public cof_catagory_risk As String = ""

    Public Sub step1_Risk(formRisk As Risk)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Parse PoF =====
        Dim pof As Double
        If Not Double.TryParse(pof_risk.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, pof) Then Exit Sub

        ' ===== Parse CA =====
        Dim CA As Double
        If Not Double.TryParse(ca_risk.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, CA) Then Exit Sub

        ' ===== Risk = PoF + CA =====
        Dim risk As Double = pof + CA

        ' ===== Output =====
        formRisk.risk_1.Text = risk.ToString("0.00E+00", inv).Replace(".", ",")


    End Sub


    Public Sub step2_Risk_category(formRisk As Risk)

        ' ===== Ambil PoF Category (angka, string) =====
        Dim pofCat As String = pof_catagory_risk.Trim()
        If pofCat = "" Then Exit Sub
        If Not IsNumeric(pofCat) Then Exit Sub

        ' ===== Ambil CoF Category (huruf, string) =====
        Dim cofCat As String = cof_catagory_risk.Trim().ToUpper()
        If cofCat = "" Then Exit Sub
        If cofCat.Length <> 1 OrElse cofCat < "A" OrElse cofCat > "E" Then Exit Sub

        ' ===== Risk Category = GABUNG =====
        Dim riskCategory As String = pofCat & cofCat

        ' ===== Output =====
        formRisk.risk_2.Text = riskCategory


    End Sub


    Public Sub step3_Risk_Level(formRisk As Risk)

        Dim rc As String = formRisk.risk_2.Text.Trim().ToUpper()
        If rc.Length < 2 Then Exit Sub

        ' ===== Ambil Probability & Consequence =====
        Dim prob As Integer
        If Not Integer.TryParse(rc.Substring(0, 1), prob) Then Exit Sub

        Dim cons As Char = rc.Substring(1, 1)

        Dim level As String = ""

        Select Case prob
            Case 1
                Select Case cons
                    Case "A", "B" : level = "Low"
                    Case "C", "D", "E" : level = "Medium"
                End Select

            Case 2
                Select Case cons
                    Case "A", "B" : level = "Low"
                    Case "C", "D" : level = "Medium"
                    Case "E" : level = "Medium High"
                End Select

            Case 3
                Select Case cons
                    Case "A" : level = "Low"
                    Case "B", "C" : level = "Medium"
                    Case "D", "E" : level = "Medium High"
                End Select

            Case 4
                Select Case cons
                    Case "A", "B" : level = "Medium"
                    Case "C" : level = "Medium High"
                    Case "D", "E" : level = "High"
                End Select

            Case 5
                Select Case cons
                    Case "A" : level = "Medium"
                    Case "B" : level = "Medium High"
                    Case "C", "D", "E" : level = "High"
                End Select
        End Select

        ' ===== Output =====
        formRisk.risk_3.Text = level

    End Sub


End Module
