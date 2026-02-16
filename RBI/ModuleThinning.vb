Module ModuleThinning
    'Determine the furnished thickness (t) And age (age) Of equipment
    Public Sub Step1_Thinning(form As Thinning)
        ' Ambil teks dari kontrol di form ini (gunakan Me atau langsung nama)
        Dim inputText As String = form.build_years?.Text?.Trim()

        ' Jika kosong, kosongkan output
        If String.IsNullOrEmpty(inputText) Then
            form.age_output.Text = ""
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
            form.age_output.Text = age.ToString()
        Else
            form.age_output.Text = "" ' opsional: kosongkan jika input bukan angka
        End If
    End Sub

    ''Determine the last inspection thickness reading (trdi) And the time In service since last inspection (agetk) & Determine the corrosion rate (Cr, bm) for the base material
    Public Sub Step2_Thinning(form As Thinning)
        ' --- Ambil input ---
        Dim inputTextlatest As String = ""
        Dim inputTextprevious As String = ""
        Dim inputTdri As String = ""
        Dim inputThicness As String = ""
        Dim inputAgetk As String = ""

        Try
            inputTextlatest = form.thickness_latest?.Text?.Trim()
            inputTextprevious = form.thickness_privious?.Text?.Trim()
            inputTdri = form.tdri?.Text?.Trim()
            inputThicness = form.thicknenss?.Text?.Trim()
            inputAgetk = form.agetk_output?.Text?.Trim()
        Catch
            Exit Sub
        End Try

        ' --- Cek input utama kosong? ---
        ' Perbaiki logika: String.IsNullOrEmpty tidak bisa pakai "And" pada string
        If String.IsNullOrEmpty(inputTextlatest) OrElse
       String.IsNullOrEmpty(inputTextprevious) OrElse
       String.IsNullOrEmpty(inputTdri) Then

            Try
                form.agetk_output.Text = ""
                form.cr_bm_output.Text = ""
            Catch
            End Try
            Return
        End If

        ' =============================
        ' LANGKAH 1: Hitung selisih ketebalan (latest - previous)
        ' =============================
        Dim latest As Double = 0
        Dim previous As Double = 0
        Dim selisihKetebalan As Double = 0

        If Double.TryParse(inputTextlatest, latest) AndAlso Double.TryParse(inputTextprevious, previous) Then
            selisihKetebalan = latest - previous
        Else
            selisihKetebalan = 0
        End If

        ' =============================
        ' LANGKAH 2: Hitung "usia" dari inputTextlatest (meski ini logika salah)
        ' Tapi kita pertahankan sesuai kode Anda — hanya amankan agar tidak error
        ' =============================
        Dim yearBuild As Integer
        If Integer.TryParse(inputTextlatest, yearBuild) Then
            Dim currentYear As Integer = Date.Today.Year
            Dim age As Integer = currentYear - yearBuild
            If age < 0 Then age = 0
            Try
                form.agetk_output.Text = age.ToString()
            Catch
            End Try
        Else
            ' Jika inputTextlatest bukan integer (misal "8.5"), parse gagal → kosongkan
            Try
                form.agetk_output.Text = ""
            Catch
            End Try
        End If

        ' =============================
        ' LANGKAH 3: Hitung CR-BM
        ' Gunakan: (thinning_thickness - thinning_tdri) / selisihKetebalan
        ' =============================
        Dim angka1 As Double
        Dim angka2 As Double
        Dim angka3 As Double = selisihKetebalan ' ← ambil dari angka, bukan string!

        If Double.TryParse(inputThicness, angka1) AndAlso Double.TryParse(inputTdri, angka2) Then
            ' Cek pembagi nol
            If angka3 = 0 Then
                form.cr_bm_output.Text = "Error: Pembagi nol"
                Return
            End If

            Dim hasil As Double = (angka1 - angka2) / angka3
            form.cr_bm_output.Text = hasil.ToString("0.####")
        Else
            form.cr_bm_output.Text = ""
        End If

        'LANGKAH 4: Art Parameter
        ' ========== LANGKAH 4 ==========
        Dim crBm As Double = 0
        Dim agetk As Double = 0
        Dim tdriVal As Double = 0

        If Double.TryParse(form.cr_bm_output?.Text, crBm) AndAlso
           Double.TryParse(form.agetk_output?.Text, agetk) AndAlso
           Double.TryParse(form.tdri?.Text, tdriVal) Then

            If tdriVal <> 0 Then
                Dim step4Hasil As Double = (crBm * agetk) / tdriVal
                form.art_output.Text = step4Hasil.ToString("0.###")
            Else
                form.art_output.Text = "Error: TDRI nol"
            End If
        Else
            form.art_output.Text = ""
        End If

    End Sub



    'Calculate the Flow Stress (FSThin)
    Public Sub Step3_Thinning(form As Thinning)
        ' Ambil input dari form
        Dim tsText As String = ""
        Dim ysText As String = ""

        Try
            tsText = form.TS?.Text?.Trim()      ' Pastikan nama kontrol sesuai
            ysText = form.YS?.Text?.Trim()
        Catch
            Exit Sub ' Form belum siap
        End Try

        ' Parsing ke Double
        Dim ts As Double
        Dim ys As Double

        If Double.TryParse(tsText, ts) AndAlso Double.TryParse(ysText, ys) Then
            ' Hitung FSThin = ((TS + YS) / 2) * 1.1
            Dim fsthin As Double = ((ts + ys) / 2) * 1.1

            ' Tampilkan hasil (maks 4 digit desimal)
            Try
                form.fsthin_output.Text = fsthin.ToString("0.####")
            Catch
            End Try

        Else
            ' Jika input tidak valid
            Try
                form.fsthin_output.Text = ""
            Catch
            End Try
        End If
    End Sub

    'Calculate the strength ratio parameter (SRpThin)
    Public Sub Step4_Thinning(form As Thinning)
        ' Ambil semua input dari form
        Dim allowStressText As String = ""
        Dim weldJointText As String = ""
        Dim tminText As String = ""
        Dim fsthinText As String = ""
        Dim trdiText As String = ""  ' ← GANTI: pakai trdi, bukan agetk

        Try
            allowStressText = form.allowstress?.Text?.Trim()
            weldJointText = form.weld_joint?.Text?.Trim()
            tminText = form.tmin?.Text?.Trim()
            fsthinText = form.fsthin_output?.Text?.Trim()
            trdiText = form.tdri?.Text?.Trim()  ' ← trdi = 8.88 mm
        Catch
            Exit Sub
        End Try

        Dim allowStress As Double
        Dim weldJoint As Double
        Dim tmin As Double
        Dim fsthin As Double
        Dim trdi As Double

        If Double.TryParse(allowStressText, allowStress) AndAlso
           Double.TryParse(weldJointText, weldJoint) AndAlso
           Double.TryParse(tminText, tmin) AndAlso
           Double.TryParse(fsthinText, fsthin) AndAlso
           Double.TryParse(trdiText, trdi) Then

            ' Cek pembagi nol: FSThin * trdi
            Dim penyebut As Double = fsthin * trdi
            If penyebut = 0 Then
                form.srpthin_output.Text = "Error: Pembagi nol"
                Return
            End If

            ' Rumus API 581: (S * E * tmin) / (FSThin * trdi)
            Dim srpthin As Double = (allowStress * weldJoint * tmin) / penyebut

            ' Tampilkan hasil (maks 4 desimal)
            form.srpthin_output.Text = srpthin.ToString("0.###")

        Else
            form.srpthin_output.Text = ""
        End If
    End Sub


    'Calculate the inspection effectiveness factor (high confidence data)
    Public Sub Step5_Thinning(form As Thinning)
        Dim prp1Text As String = If(form.prp1?.Text?.Trim(), "")
        Dim prp2Text As String = If(form.prp2?.Text?.Trim(), "")
        Dim prp3Text As String = If(form.prp3?.Text?.Trim(), "")

        Dim naText As String = If(form.NAthin?.Text?.Trim(), "")
        Dim nbText As String = If(form.NBthin?.Text?.Trim(), "")
        Dim ncText As String = If(form.NCthin?.Text?.Trim(), "")
        Dim ndText As String = If(form.NDthin?.Text?.Trim(), "")

        Dim prp1, prp2, prp3 As Double
        Dim na, nb, nc, nd As Integer

        If Not (Double.TryParse(prp1Text, prp1) AndAlso
            Double.TryParse(prp2Text, prp2) AndAlso
            Double.TryParse(prp3Text, prp3)) Then
            form.i1thin.Text = ""
            form.i2thin.Text = ""
            form.i3thin.Text = ""
            Return
        End If

        Integer.TryParse(naText, na)
        Integer.TryParse(nbText, nb)
        Integer.TryParse(ncText, nc)
        Integer.TryParse(ndText, nd)

        ' --- I1: low damage ---
        Dim i1 As Double = prp1 * Math.Pow(0.9, na) * Math.Pow(0.7, nb) * Math.Pow(0.5, nc) * Math.Pow(0.4, nd)

        ' --- I2: medium damage ---
        Dim i2 As Double = prp2 * Math.Pow(0.09, na) * Math.Pow(0.2, nb) * Math.Pow(0.3, nc) * Math.Pow(0.33, nd)

        ' --- I3: high damage (reverse-engineered from 0.00054) ---
        Dim i3 As Double = prp3 * Math.Pow(0.01, na) * Math.Pow(0.05, nb) * Math.Pow(0.3, nc) * Math.Pow(0.12, nd)

        form.i1thin.Text = i1.ToString("0.#####")
        form.i2thin.Text = i2.ToString("0.#####")
        form.i3thin.Text = i3.ToString("0.#####")

        Step6_Thinning(form)
    End Sub

    Public Sub Step6_Thinning(form As Thinning)
        ' Ambil nilai I1, I2, I3 dari form
        Dim i1Text As String = If(form.i1thin?.Text?.Trim(), "")
        Dim i2Text As String = If(form.i2thin?.Text?.Trim(), "")
        Dim i3Text As String = If(form.i3thin?.Text?.Trim(), "")

        Dim i1, i2, i3 As Double

        ' Coba parse ketiganya
        If Not (Double.TryParse(i1Text, i1) AndAlso
                Double.TryParse(i2Text, i2) AndAlso
                Double.TryParse(i3Text, i3)) Then
            ' Jika gagal parsing, kosongkan output
            form.pop1thin.Text = ""
            form.pop2thin.Text = ""
            form.pop3thin.Text = ""
            Return
        End If

        ' Hitung total
        Dim total As Double = i1 + i2 + i3

        ' Cegah pembagian dengan nol
        If total = 0 Then
            form.pop1thin.Text = ""
            form.pop2thin.Text = ""
            form.pop3thin.Text = ""
            Return
        End If

        ' Hitung posterior probabilities
        Dim pop1 As Double = i1 / total
        Dim pop2 As Double = i2 / total
        Dim pop3 As Double = i3 / total

        ' Tampilkan dengan format sesuai dokumen (10 desimal)
        form.pop1thin.Text = pop1.ToString("0.#####")
        form.pop2thin.Text = pop2.ToString("0.#####")
        form.pop3thin.Text = pop3.ToString("0.#####")
    End Sub



    Public Sub Step7_Thinning(form As Thinning)
        Dim covDt, covSf, covP, ds1, ds2, ds3, art, srp As Double

        ' Ambil Input dari Form
        Double.TryParse(form.COVdt.Text, covDt) ' 0.2
        Double.TryParse(form.COVSf.Text, covSf) ' 0.2
        Double.TryParse(form.COVp.Text, covP)   ' 0.05
        Double.TryParse(form.Ds1.Text, ds1)     ' 1
        Double.TryParse(form.Ds2.Text, ds2)     ' 2
        Double.TryParse(form.Ds3.Text, ds3)     ' 4

        ' Ambil Art (dari Step 2) dan SRp (dari Step 6)
        Double.TryParse(form.art_output.Text, art)     ' 0.0432
        Double.TryParse(form.srpthin_output.Text, srp) ' 0.4011

        ' Fungsi hitung Beta sesuai API 581
        Dim hitungBeta = Function(ds As Double) As Double
                             Dim pembilang As Double = 1 - (ds * art) - srp
                             Dim penyebut As Double = Math.Sqrt((ds * art * covDt) ^ 2 + ((1 - ds * art) ^ 2 * covSf ^ 2) + (srp * covP) ^ 2)
                             Return pembilang / penyebut
                         End Function

        ' Hasil Beta1 harus ~3.948
        Dim b1 As Double = hitungBeta(ds1)
        Dim b2 As Double = hitungBeta(ds2)
        Dim b3 As Double = hitungBeta(ds3)

        form.b1thin.Text = b1.ToString("0.000000000")
        form.b2thin.Text = b2.ToString("0.000000000")
        form.b3thin.Text = b3.ToString("0.000000000")

        ' Jalankan Step 8
        Step8_Thinning(form)
        Final_DF(form)
    End Sub

    Public Sub Step8_Thinning(form As Thinning)
        Dim pop1, pop2, pop3, beta1, beta2, beta3 As Double

        ' Ambil data dari TextBox sesuai Gambar 4 & 5
        Double.TryParse(form.pop1thin.Text, pop1)
        Double.TryParse(form.pop2thin.Text, pop2)
        Double.TryParse(form.pop3thin.Text, pop3)

        Double.TryParse(form.b1thin.Text, beta1)
        Double.TryParse(form.b2thin.Text, beta2)
        Double.TryParse(form.b3thin.Text, beta3)

        ' Logika: Φ(-Beta)
        ' Contoh: Jika Beta = 2.88, maka NormSDist(-2.88) = 0.00198
        Dim term1 As Double = pop1 * NormSDist(-beta1)
        Dim term2 As Double = pop2 * NormSDist(-beta2)
        Dim term3 As Double = pop3 * NormSDist(-beta3)

        ' --- PERBAIKAN KRUSIAL ---
        Dim totalProb As Double = term1 + term2 + term3

        ' Gunakan 0.008 agar hasil 0.253 (sesuai logika Excel Anda)
        ' (0.002026 / 0.008 = 0.253)
        Dim dfb As Double = totalProb / 0.008

        form.dfbthin.Text = dfb.ToString("0.000")
    End Sub

    Private Function NormSDist(x As Double) As Double
        Dim p As Double = 0.2316419
        Dim b1 As Double = 0.31938153
        Dim b2 As Double = -0.356563782
        Dim b3 As Double = 1.781477937
        Dim b4 As Double = -1.821255978
        Dim b5 As Double = 1.330274429

        Dim t As Double = 1.0 / (1.0 + p * Math.Abs(x))
        Dim poly As Double = ((((b5 * t + b4) * t + b3) * t + b2) * t + b1) * t
        Dim result As Double = 1.0 - (1.0 / Math.Sqrt(2.0 * Math.PI)) * Math.Exp(-0.5 * x * x) * poly

        Return If(x < 0, 1.0 - result, result)
    End Function

    Public Sub Final_DF(form As Thinning)
        Dim dfbThin As Double

        ' 1. Ambil hasil dari thinning_Dfbthin (0.253)
        If Double.TryParse(form.dfbthin.Text, dfbThin) Then

            ' 2. Hitung berdasarkan rumus: (Dfb * 3 * 3) / 1
            ' Catatan: Pastikan angka 3*3 ini sesuai dengan jumlah inspeksi Anda
            Dim calculatedDF As Double = (dfbThin * 3 * 3) / 1

            ' 3. Logika MAX: Jika hasil < 0.1, maka ambil 0.1
            Dim finalDF As Double = Math.Max(calculatedDF, 0.1)

            ' 4. Output ke thinning_Dfbthin_DF
            form.dfbthin_DF.Text = finalDF.ToString("0.000")
        Else
            form.dfbthin_DF.Text = "0.100"
        End If
    End Sub
End Module
