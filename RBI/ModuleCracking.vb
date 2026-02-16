Module ModuleCracking


    Public Sub Step1_Cracking(form As Cracking)
        ' Ambil teks dari kontrol di form ini (gunakan Me atau langsung nama)
        Dim inputText As String = form.year_built.Text?.Trim()

        ' Jika kosong, kosongkan output
        If String.IsNullOrEmpty(inputText) Then
            form.age_output_year_built.Text = ""
            Return
        End If

        ' Parsing angka
        Dim yearBuild As Integer
        If Integer.TryParse(inputText, yearBuild) Then
            Dim currentYear As Integer = Date.Today.Year
            Dim age As Integer = currentYear - yearBuild

            ' Hindari usia negatif
            If age < 0 Then age = 0

            ' Tampilkan hasil
            form.age_output_year_built.Text = age.ToString()
        Else
            form.age_output_year_built.Text = "" ' opsional: kosongkan jika input bukan angka
        End If
    End Sub


    Public Sub Step2_Cracking(form As Cracking)
        ' Ambil teks dari kontrol di form ini (gunakan Me atau langsung nama)
        Dim inputText As String = form.ut_thickness.Text?.Trim()

        ' Jika kosong, kosongkan output
        If String.IsNullOrEmpty(inputText) Then
            form.age_output_thickness_ut.Text = ""
            Return
        End If

        ' Parsing angka
        Dim yearBuild As Integer
        If Integer.TryParse(inputText, yearBuild) Then
            Dim currentYear As Integer = Date.Today.Year
            Dim age As Integer = currentYear - yearBuild

            ' Hindari usia negatif
            If age < 0 Then age = 0

            ' Tampilkan hasil
            form.age_output_thickness_ut.Text = age.ToString()
        Else
            form.age_output_thickness_ut.Text = "" ' opsional: kosongkan jika input bukan angka
        End If
    End Sub



    Public Sub Step3_Cracking(form As Cracking)
        Try
            Dim baseDF As Double ' Variabel D33 di Excel
            Dim output_age_thickness As Double    ' Variabel D27 di Excel
            Dim finalDfbSCC As Double

            Double.TryParse(form.DfBSCC.Text, baseDF)
            Double.TryParse(form.age_output_thickness_ut.Text, output_age_thickness)


            finalDfbSCC = baseDF * Math.Pow(Math.Max(output_age_thickness, 1), 1.1)
            form.DfSCC.Text = finalDfbSCC.ToString("0.00")

        Catch ex As Exception
            MessageBox.Show("Error dalam perhitungan Cracking: " & ex.Message)
        End Try

    End Sub

    Public dfbthin_DF_Cracking As String

    ' Bisa ditempatkan di Module, form Cracking, atau di mana saja
    Public Sub Step4_Cracking(form As Cracking)

        Try
            Dim dfThin As Double = 0
            Double.TryParse(dfbthin_DF_Cracking, dfThin)

            Dim dfSCC As Double = 0
            Double.TryParse(form.DfSCC?.Text?.Trim(), dfSCC)

            Dim totalDF As Double = dfThin + dfSCC
            form.total_df.Text = totalDF.ToString("N2")
            form.gff.Text = "0,0000306"
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub




    Public Sub Step5_Cracking(form As Cracking)
        Try
            ' 1. Gunakan Double.Parse agar lebih akurat membaca koma/titik sesuai sistem
            Dim fms As Double = Val(form.fms.Text.Replace(",", "."))
            Dim gff As Double = Val(form.gff.Text.Replace(",", "."))
            Dim dfTotal As Double = Val(form.total_df.Text.Replace(",", "."))

            ' 2. Rumus POF
            Dim pofValue As Double = gff * dfTotal * fms

            ' 3. PERBAIKAN: Pilih salah satu saja. 
            ' Gunakan "E2" untuk mendapatkan hasil 1,72E-04
            form.pof.Text = pofValue.ToString("E2")

            ' PENENTUAN KATEGORI YANG SESUAI TABEL API 581
            Dim category As Integer
            If pofValue <= 0.0000306 Then         ' 3.06E-05
                category = 1
            ElseIf pofValue <= 0.000306 Then      ' 3.06E-04
                category = 2
            ElseIf pofValue <= 0.00306 Then       ' 3.06E-03
                category = 3
            ElseIf pofValue <= 0.0306 Then        ' 3.06E-02
                category = 4
            Else
                category = 5
            End If

            form.category_pof.Text = category.ToString()

            pof_risk = form.pof.Text

            pof_catagory_risk = form.category_pof.Text

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub


End Module
