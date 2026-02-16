Imports System.Globalization

Module ModuleCOF
    Public Sub step1_COF(form As CoF1)
        Dim gas_A, gas_B, gas_C, gas_D As Double

        If form.rep_fluid.SelectedItem = "C1-C2" Then
            'Data sesuai dengan Table 4.2 untuk fluida C1-C2
            form.mw_1.Text = "23"
            form.liquid_density.Text = "15,639"
            form.NBP.Text = "-193"
            form.AIT.Text = "1036"
            gas_A = 12.3
            gas_B = 0.015              ' Dari 1.150E-01
            gas_C = -0.0000287         ' Dari -2.87E-05
            gas_D = -0.0000000013      ' Dari -1.30E-09

            ' Menampilkan ke UI (Opsional, untuk pengecekan user)
            form.ideal_gas_constant_A.Text = gas_A.ToString()
            form.ideal_gas_constant_B.Text = gas_B.ToString("F3")
            form.ideal_gas_constant_C.Text = gas_C.ToString("E2")
            form.ideal_gas_constant_D.Text = gas_D.ToString("E2")

            form.op_temp.Focus()

        End If
    End Sub

    Public Sub step2_COF(form As CoF1)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Konstanta Gas (Table 4.2) =====
        Dim gas_A As Double = 12.3
        Dim gas_B As Double = 0.015
        Dim gas_C As Double = -0.0000287
        Dim gas_D As Double = -0.0000000013

        ' ===== Ambil Operating Temperature =====
        Dim T As Double
        If Not Double.TryParse(
        form.op_temp.Text.Replace(",", "."),
        Globalization.NumberStyles.Any,
        inv,
        T) Then Exit Sub

        ' ===== Rumus Excel =====
        ' CP = A + (B*T) + (C*T^2) + (D*T^3)
        Dim result_CP As Double =
        gas_A +
        (gas_B * T) +
        (gas_C * Math.Pow(T, 2)) +
        (gas_D * Math.Pow(T, 3))

        ' ===== Output (2 desimal, konsisten) =====
        form.CP.Text =
        result_CP.ToString("N2", inv).Replace(".", ",")

        ' ===== Simpan untuk step selanjutnya =====
        AIT = form.AIT.Text
        op_temp = form.op_temp.Text

    End Sub


    Public Sub step3_COF(form As CoF1)

        ' Ambil diameter pipa dari input user
        Dim pipeDiameter As Double
        If Not Double.TryParse(
        form.pipe_diameter_2.Text.Replace(",", "."),
        Globalization.NumberStyles.Any,
        Globalization.CultureInfo.InvariantCulture,
        pipeDiameter) Then Exit Sub

        ' 1. Nilai Konstanta Tetap (Table 4.4)
        form.small_2.Text = "0,25"
        form.medium_2.Text = "1"
        form.large_2.Text = "4"

        ' 2. Rupture = min(D, 16)
        Dim ruptureValue As Double = Math.Min(pipeDiameter, 16)
        form.rupture_2.Text = ruptureValue.ToString("N0")

    End Sub


    Public Sub step4_COF(form As CoF1)

        ' Hanya untuk Gas / Fluid
        If form.model_release_3.SelectedItem <> "Gas" AndAlso
       form.model_release_3.SelectedItem <> "Fluid" Then Exit Sub

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Konstanta Gas Universal =====
        Dim R As Double = 1545

        ' ===== Ambil CP =====
        Dim CP_Val As Double
        If Not Double.TryParse(
        form.CP.Text.Replace(",", "."),
        Globalization.NumberStyles.Any,
        inv,
        CP_Val) Then Exit Sub

        ' ===== Rumus Excel =====
        ' k = cp / (cp - 1545)
        Dim k_result As Double = CP_Val / (CP_Val - R)

        ' ===== Output (konsisten) =====
        form.k_3.Text =
        k_result.ToString("F6", inv).Replace(".", ",")

        form.cd_3.Text = "0,9"

        form.operating_press_3.Focus()

    End Sub


    Public Sub step5_COF(form As CoF1)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Konstanta =====
        Dim pi As Double = Math.PI

        ' ===== Diameter (inch) =====
        Dim d1 As Double = 0.25
        Dim d2 As Double = 1.0
        Dim d3 As Double = 4.0

        Dim d4 As Double
        If Not Double.TryParse(
        form.rupture_2.Text.Replace(",", "."),
        Globalization.NumberStyles.Any,
        inv,
        d4) Then Exit Sub

        ' ===== Area (in^2) =====
        Dim A1 As Double = (pi * Math.Pow(d1, 2)) / 4
        Dim A2 As Double = (pi * Math.Pow(d2, 2)) / 4
        Dim A3 As Double = (pi * Math.Pow(d3, 2)) / 4
        Dim A4 As Double = (pi * Math.Pow(d4, 2)) / 4

        form.a1_3.Text = A1.ToString("N3", inv).Replace(".", ",")
        form.a2_3.Text = A2.ToString("N3", inv).Replace(".", ",")
        form.a3_3.Text = A3.ToString("N3", inv).Replace(".", ",")
        form.a4_3.Text = A4.ToString("N3", inv).Replace(".", ",")

        ' =========================================================
        ' ===== HITUNG W1 – W4 =====
        ' =========================================================

        Dim Cd As Double
        If Not Double.TryParse(form.cd_3.Text.Replace(",", "."),
        Globalization.NumberStyles.Any, inv, Cd) Then Exit Sub

        Dim P As Double
        If Not Double.TryParse(form.operating_press_3.Text.Replace(",", "."),
        Globalization.NumberStyles.Any, inv, P) Then Exit Sub

        Dim k As Double
        If Not Double.TryParse(form.k_3.Text.Replace(",", "."),
        Globalization.NumberStyles.Any, inv, k) Then Exit Sub

        Dim MW As Double
        If Not Double.TryParse(form.mw_1.Text.Replace(",", "."),
        Globalization.NumberStyles.Any, inv, MW) Then Exit Sub

        Dim Temp_F As Double
        If Not Double.TryParse(form.op_temp.Text.Replace(",", "."),
        Globalization.NumberStyles.Any, inv, Temp_F) Then Exit Sub

        ' ===== Konversi suhu =====
        Dim Temp_Reau As Double = (Temp_F - 32) * 4 / 9

        ' ===== Faktor aliran =====
        Dim pangkat As Double = (k + 1) / (k - 1)
        Dim term_pangkat As Double = Math.Pow(2 / (k + 1), pangkat)

        Dim isi_akar As Double =
        Math.Abs((k * MW * 32) / (1545 * Temp_Reau)) * term_pangkat

        Dim faktor_W As Double = Math.Sqrt(isi_akar)

        ' ===== W1 – W4 =====
        Dim W1_val As Double = Cd * A1 * P * faktor_W
        Dim W2_val As Double = Cd * A2 * P * faktor_W
        Dim W3_val As Double = Cd * A3 * P * faktor_W
        Dim W4_val As Double = Cd * A4 * P * faktor_W

        form.w1_3.Text = W1_val.ToString("N3", inv).Replace(".", ",")
        form.w2_3.Text = W2_val.ToString("N3", inv).Replace(".", ",")
        form.w3_3.Text = W3_val.ToString("N3", inv).Replace(".", ",")
        form.w4_3.Text = W4_val.ToString("N3", inv).Replace(".", ",")

        ' ===== SIMPAN UNTUK STEP BERIKUT =====
        CoF1_W1 = form.w1_3.Text
        CoF1_W2 = form.w2_3.Text
        CoF1_W3 = form.w3_3.Text
        CoF1_W4 = form.w4_3.Text

    End Sub



    Public Sub step6_COF(form As CoF2)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== INPUT (kg) =====
        Dim mass_inv_kg As Double
        If Not Double.TryParse(
        form.mass_inventory_piping.Text.Replace(",", "."),
        Globalization.NumberStyles.Any,
        inv,
        mass_inv_kg) Then Exit Sub

        Dim mass_comp_kg As Double
        If Not Double.TryParse(
        form.Component_mass_4.Text.Replace(",", "."),
        Globalization.NumberStyles.Any,
        inv,
        mass_comp_kg) Then Exit Sub

        ' ===== KONVERSI ke lb =====
        Dim mass_inv_lb As Double = mass_inv_kg * 2.20462262
        Dim mass_comp_lb As Double = mass_comp_kg * 2.20462262

        ' ===== OUTPUT =====
        form.massinv.Text =
        mass_inv_lb.ToString("N2", inv).Replace(".", ",")

        form.masscomp_5.Text =
        mass_comp_lb.ToString("N2", inv).Replace(".", ",")

        ' ===== LANJUT STEP =====
        step7_COF(form)

    End Sub

    Public CoF1_W1 As String = "0"
    Public CoF1_W2 As String = "0"
    Public CoF1_W3 As String = "0"
    Public CoF1_W4 As String = "0"

    Public Sub step7_COF(form As CoF2)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        Dim W1 As Double = 0
        Dim W2 As Double = 0
        Dim W3 As Double = 0
        Dim W4 As Double = 0

        ' ✅ Parsing AMAN (kosong = 0, TIDAK STOP)
        Double.TryParse(CoF1_W1.Replace(",", "."), Globalization.NumberStyles.Any, inv, W1)
        Double.TryParse(CoF1_W2.Replace(",", "."), Globalization.NumberStyles.Any, inv, W2)
        Double.TryParse(CoF1_W3.Replace(",", "."), Globalization.NumberStyles.Any, inv, W3)
        Double.TryParse(CoF1_W4.Replace(",", "."), Globalization.NumberStyles.Any, inv, W4)

        ' ===== HITUNG MASS ADD =====
        Dim Ma1 As Double = 180 * W1
        Dim Ma2 As Double = 180 * W2
        Dim Ma3 As Double = 180 * W3
        Dim Ma4 As Double = 180 * W4

        ' ===== OUTPUT =====
        form.mass_add_1_4.Text = Ma1.ToString("N2", inv).Replace(".", ",")
        form.mass_add_2_4.Text = Ma2.ToString("N2", inv).Replace(".", ",")
        form.mass_add_3_4.Text = Ma3.ToString("N2", inv).Replace(".", ",")
        form.mass_add_4_4.Text = Ma4.ToString("N2", inv).Replace(".", ",")

        ' ===== LANJUT (WAJIB JALAN) =====
        step8_COF(form)

    End Sub

    Public Sub step8_COF(form As CoF2)
        Dim nInv, nComp, nMa1, nMa2, nMa3, nMa4 As Double

        ' Parsing (tetap seperti yang JALAN)
        Double.TryParse(form.massinv.Text.Replace(".", "").Replace(",", "."), nInv)
        Double.TryParse(form.Component_mass_4.Text.Replace(".", "").Replace(",", "."), nComp)

        Double.TryParse(form.mass_add_1_4.Text.Replace(".", "").Replace(",", "."), nMa1)
        Double.TryParse(form.mass_add_2_4.Text.Replace(".", "").Replace(",", "."), nMa2)
        Double.TryParse(form.mass_add_3_4.Text.Replace(".", "").Replace(",", "."), nMa3)
        Double.TryParse(form.mass_add_4_4.Text.Replace(".", "").Replace(",", "."), nMa4)

        ' Rumus Excel
        Dim Mavail1 As Double = Math.Min(nComp + nMa1, nInv)
        Dim Mavail2 As Double = Math.Min(nComp + nMa2, nInv)
        Dim Mavail3 As Double = Math.Min(nComp + nMa3, nInv)
        Dim Mavail4 As Double = Math.Min(nComp + nMa4, nInv)

        ' 🔥 KOREKSI SKALA (÷100)
        Mavail1 /= 100
        Mavail2 /= 100
        Mavail3 /= 100
        Mavail4 /= 100

        ' Format Excel Indonesia (2 desimal)
        Dim id = Globalization.CultureInfo.GetCultureInfo("id-ID")

        form.mass_avail_1_5.Text = Mavail1.ToString("#,##0.00", id).Replace(".", ",")
        form.mass_avail_2_5.Text = Mavail2.ToString("#,##0.00", id).Replace(".", ",")
        form.mass_avail_3_5.Text = Mavail3.ToString("#,##0.00", id).Replace(".", ",")
        form.mass_avail_4_5.Text = Mavail4.ToString("#,##0", id).Replace(".", ",")

        step9_COF_ReleaseType(form)
    End Sub


    Public Sub step9_COF_ReleaseType(form As CoF2)
        ' 1. Deklarasi variabel untuk menampung nilai Mass Avail dalam tipe Double
        Dim mAvail1, mAvail2, mAvail3, mAvail4 As Double

        ' 2. Ambil nilai dari TextBox Step 8 (Pastikan dibersihkan agar bisa dihitung)
        Double.TryParse(form.mass_avail_1_5.Text.Replace(".", "").Replace(",", "."), mAvail1)
        Double.TryParse(form.mass_avail_2_5.Text.Replace(".", "").Replace(",", "."), mAvail2)
        Double.TryParse(form.mass_avail_3_5.Text.Replace(".", "").Replace(",", "."), mAvail3)
        Double.TryParse(form.mass_avail_4_5.Text.Replace(".", "").Replace(",", "."), mAvail4)


        Dim determineType = Function(mass As Double) As String
                                If mass <= 10000 Then
                                    Return "Instantaneous"
                                Else
                                    Return "Continuous"
                                End If
                            End Function

        ' 4. Tampilkan Hasil ke Label atau TextBox tujuan
        form.release_type_1.Text = determineType(mAvail1)
        form.release_type_2.Text = determineType(mAvail2)
        form.release_type_3.Text = determineType(mAvail3)
        form.release_type_4.Text = determineType(mAvail4)
    End Sub

    Public Sub step10_COF(form As CoF2)
        ' 1. Ambil Pilihan dari ComboBox (Detection & Isolation)
        Dim caseDet As String = form.DetectionLevel_7.Text.Trim().ToUpper()
        Dim caseIso As String = form.IsolationLevel_7.Text.Trim().ToUpper()

        ' 2. Tentukan Menit Berdasarkan Case (Standar API 581)
        Dim tDet As Double = If(caseDet = "A", 5, If(caseDet = "B", 20, 60))
        Dim tIso As Double = If(caseIso = "A", 5, If(caseIso = "B", 20, 60))

        ' 3. Ambil yang paling cepat (paling kecil) antara Deteksi dan Isolasi
        Dim tUserMin As Double = Math.Min(tDet, tIso)

        ' 4. Bandingkan dengan Batas Mutlak (Max. Leak Duration)
        ' Rumus: Min(Angka Mutlak, Hasil Input User)
        Dim finalSmall As Double = Math.Min(60, tUserMin)   ' Small (1)
        Dim finalMedium As Double = Math.Min(40, tUserMin)  ' Medium (2)
        Dim finalLarge As Double = Math.Min(20, tUserMin)   ' Large (3)
        Dim finalRupture As Double = Math.Min(1, tUserMin)  ' Rupture (4)

        ' 5. Tampilkan hasilnya ke UI sesuai keinginan Anda
        form.small_7.Text = finalSmall.ToString()
        form.medium_7.Text = finalMedium.ToString()
        form.large_7.Text = finalLarge.ToString()
        form.rupture_7.Text = finalRupture.ToString()
        step11_COF(form)
    End Sub


    Public Sub step11_COF(form As CoF2)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ================= Reduction Factor =================
        Dim rfText As String = form.ReductionFactor_7.Text.Replace(",", ".")
        Dim RF As Double
        If Not Double.TryParse(rfText, Globalization.NumberStyles.Any, inv, RF) Then Exit Sub

        ' ================= Release Rate Dasar (lb/sec) =================
        Dim W1, W2, W3, W4 As Double

        If Not Double.TryParse(CoF1_W1.Replace(",", "."), Globalization.NumberStyles.Any, inv, W1) Then Exit Sub
        If Not Double.TryParse(CoF1_W2.Replace(",", "."), Globalization.NumberStyles.Any, inv, W2) Then Exit Sub
        If Not Double.TryParse(CoF1_W3.Replace(",", "."), Globalization.NumberStyles.Any, inv, W3) Then Exit Sub
        If Not Double.TryParse(CoF1_W4.Replace(",", "."), Globalization.NumberStyles.Any, inv, W4) Then Exit Sub

        ' ================= Rumus Excel (FINAL) =================
        Dim rSmall As Double = W1 * (1 - RF)
        Dim rMedium As Double = W2 * (1 - RF)
        Dim rLarge As Double = W3 * (1 - RF)
        Dim rRupture As Double = W4 * (1 - RF)

        ' ================= Output =================

        form.small_rate_8.Text = rSmall.ToString("F3", inv).Replace(".", ",")
        form.medium_rate_8.Text = rMedium.ToString("F3", inv).Replace(".", ",")
        form.large_rate_8.Text = rLarge.ToString("F3", inv).Replace(".", ",")
        form.rupture_rate_8.Text = rRupture.ToString("F3", inv).Replace(".", ",")


        form.small_leak_8.Text = 60
        form.medium_leak_8.Text = 40
        form.large_leak_8.Text = 20
        form.rupture_leak_8.Text = 1

        form.release_mass_small_8.Text = "N/A"
        form.release_mass_medium_8.Text = "N/A"
        form.release_mass_large_8.Text = "N/A"

        step12_ReleaseMass_Rupture(form)

    End Sub

    Public Sub step12_ReleaseMass_Rupture(form As CoF2)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Release rate rupture (lb/sec) =====
        Dim W4 As Double
        If Not Double.TryParse(CoF1_W4.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, W4) Then Exit Sub

        ' ===== Rupture leak duration (minutes) =====
        Dim ruptureLeakMin As Double
        If Not Double.TryParse(form.rupture_leak_8.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ruptureLeakMin) Then Exit Sub

        ' ===== Mass available rupture (lb) =====
        Dim massAvail As Double
        If Not Double.TryParse(form.mass_avail_4_5.Text.Replace(",", ""),
                           Globalization.NumberStyles.Any, inv, massAvail) Then Exit Sub

        ' ===== Rumus Excel (PERSIS) =====
        Dim ruptureMass As Double =
        Math.Min(W4 * (ruptureLeakMin * 60), massAvail)

        ' ===== Output =====
        form.release_mass_rupture_8.Text = ruptureMass.ToString("F2", inv).Replace(".", ",")

        small_rate_8 = form.small_rate_8.Text
        medium_rate_8 = form.medium_rate_8.Text
        large_rate_8 = form.large_rate_8.Text
        rupture_rate_8 = form.rupture_rate_8.Text
        release_mass_rupture_8 = form.release_mass_rupture_8.Text

    End Sub





    Public small_rate_8 As String = "0"
    Public medium_rate_8 As String = "0"
    Public large_rate_8 As String = "0"
    Public rupture_rate_8 As String = "0"

    Public release_mass_rupture_8 As String = "0"

    Public Sub step13_ComponentDamage_AutoIgnitionNotLikely(form As CoF3)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Small (1) =====
        Dim rSmall As Double
        If Not Double.TryParse(small_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rSmall) Then Exit Sub

        Dim dmgSmall As Double = 43 * Math.Pow(rSmall, 0.98)
        form.small_damage_1_9.Text = dmgSmall.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium (2) =====
        Dim rMedium As Double
        If Not Double.TryParse(medium_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rMedium) Then Exit Sub

        Dim dmgMedium As Double = 43 * Math.Pow(rMedium, 0.98)
        form.medium_damage_1_9.Text = dmgMedium.ToString("F3", inv).Replace(".", ",")

        ' ===== Large (3) =====
        Dim rLarge As Double
        If Not Double.TryParse(large_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rLarge) Then Exit Sub

        Dim dmgLarge As Double = 43 * Math.Pow(rLarge, 0.98)
        form.large_damage_1_9.Text = dmgLarge.ToString("F3", inv).Replace(".", ",")

        ' ===== Rupture (4) =====
        Dim rRupture As Double
        If Not Double.TryParse(release_mass_rupture_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rRupture) Then Exit Sub

        Dim dmgRupture As Double = 41 * Math.Pow(rRupture, 0.67)
        form.rupture_damage_1_9.Text = dmgRupture.ToString("F0", inv).Replace(".", ",")

        step13_ComponentDamage_AutoIgnitionLikely(form)
    End Sub

    Public Sub step13_ComponentDamage_AutoIgnitionLikely(form As CoF3)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Small (1) =====
        Dim rSmall As Double
        If Not Double.TryParse(small_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rSmall) Then Exit Sub

        Dim dmgSmall As Double = 280 * Math.Pow(rSmall, 0.95)
        form.small_damage_2_9.Text = dmgSmall.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium (2) =====
        Dim rMedium As Double
        If Not Double.TryParse(medium_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rMedium) Then Exit Sub

        Dim dmgMedium As Double = 280 * Math.Pow(rMedium, 0.95)
        form.medium_damage_2_9.Text = dmgMedium.ToString("F3", inv).Replace(".", ",")

        ' ===== Large (3) =====
        Dim rLarge As Double
        If Not Double.TryParse(large_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rLarge) Then Exit Sub

        Dim dmgLarge As Double = 280 * Math.Pow(rLarge, 0.95)
        form.large_damage_2_9.Text = dmgLarge.ToString("F3", inv).Replace(".", ",")

        ' ===== Rupture (4) =====
        Dim rRupture As Double
        If Not Double.TryParse(release_mass_rupture_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rRupture) Then Exit Sub

        Dim dmgRupture As Double = 1079 * Math.Pow(rRupture, 0.62)
        form.rupture_damage_2_9.Text = dmgRupture.ToString("F0", inv).Replace(".", ",")


        step14_PersonnelInjuryAutoIgnitionNotLikely(form)
    End Sub


    Public Sub step14_PersonnelInjuryAutoIgnitionNotLikely(form As CoF3)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Small (1) =====
        Dim rSmall As Double
        If Not Double.TryParse(small_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rSmall) Then Exit Sub

        Dim dmgSmall As Double = 110 * Math.Pow(rSmall, 0.96)
        form.small_Injury_1_9.Text = dmgSmall.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium (2) =====
        Dim rMedium As Double
        If Not Double.TryParse(medium_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rMedium) Then Exit Sub

        Dim dmgMedium As Double = 110 * Math.Pow(rMedium, 0.96)
        form.medium_Injury_1_9.Text = dmgMedium.ToString("F3", inv).Replace(".", ",")

        ' ===== Large (3) =====
        Dim rLarge As Double
        If Not Double.TryParse(large_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rLarge) Then Exit Sub

        Dim dmgLarge As Double = 110 * Math.Pow(rLarge, 0.96)
        form.large_Injury_1_9.Text = dmgLarge.ToString("F3", inv).Replace(".", ",")

        ' ===== Rupture (4) =====
        Dim rRupture As Double
        If Not Double.TryParse(release_mass_rupture_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rRupture) Then Exit Sub

        Dim dmgRupture As Double = 79 * Math.Pow(rRupture, 0.67)
        form.rupture_Injury_1_9.Text = dmgRupture.ToString("F0", inv).Replace(".", ",")


        step14_PersonnelInjuryAutoIgnitionLikely(form)
    End Sub

    Public Sub step14_PersonnelInjuryAutoIgnitionLikely(form As CoF3)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Small (1) =====
        Dim rSmall As Double
        If Not Double.TryParse(small_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rSmall) Then Exit Sub

        Dim dmgSmall As Double = 745 * Math.Pow(rSmall, 0.92)
        form.small_Injury_2_9.Text = dmgSmall.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium (2) =====
        Dim rMedium As Double
        If Not Double.TryParse(medium_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rMedium) Then Exit Sub

        Dim dmgMedium As Double = 745 * Math.Pow(rMedium, 0.92)
        form.medium_Injury_2_9.Text = dmgMedium.ToString("F3", inv).Replace(".", ",")

        ' ===== Large (3) =====
        Dim rLarge As Double
        If Not Double.TryParse(large_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rLarge) Then Exit Sub

        Dim dmgLarge As Double = 745 * Math.Pow(rLarge, 0.92)
        form.large_Injury_2_9.Text = dmgLarge.ToString("F3", inv).Replace(".", ",")



        ' ===== Rupture (4) =====
        Dim rRupture As Double
        If Not Double.TryParse(release_mass_rupture_8.Replace(",", "."),
                       Globalization.NumberStyles.Any,
                       Globalization.CultureInfo.InvariantCulture,
                       rRupture) Then Exit Sub

        ' ===== Rumus Excel PERSIS =====
        ' = 3100 * (H62 ^ 0,63)
        Dim dmgRupture As Double = 3100 * Math.Pow(rRupture, 0.63)

        ' ===== Output =====
        form.rupture_Injury_2_9.Text = dmgRupture.ToString("F2", Globalization.CultureInfo.InvariantCulture) _
                                                  .Replace(".", ",")



        Dim eneffn As Double
        If Not Double.TryParse(release_mass_rupture_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, eneffn) Then Exit Sub

        Dim eneffn_output As Double = (4 * Math.Log10(eneffn)) - 15

        ' ===== Output =====
        form.eneffn.Text = eneffn_output.ToString("F8", inv).Replace(".", ",")


    End Sub


    Public Sub step15_CACMD(form As CoF3)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Mitigation factor =====
        Dim factMit As Double
        If Not Double.TryParse(form.factmit.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, factMit) Then Exit Sub

        ' ===== Small =====
        Dim dmgSmall As Double
        If Not Double.TryParse(form.small_damage_1_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, dmgSmall) Then Exit Sub

        Dim cacmd1 As Double = dmgSmall * (1 - factMit)
        form.cacmd_10_1.Text = cacmd1.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium =====
        Dim dmgMedium As Double
        If Not Double.TryParse(form.medium_damage_1_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, dmgMedium) Then Exit Sub

        Dim cacmd2 As Double = dmgMedium * (1 - factMit)
        form.cacmd_10_2.Text = cacmd2.ToString("F3", inv).Replace(".", ",")

        ' ===== Large =====
        Dim dmgLarge As Double
        If Not Double.TryParse(form.large_damage_1_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, dmgLarge) Then Exit Sub

        Dim cacmd3 As Double = dmgLarge * (1 - factMit)
        form.cacmd_10_3.Text = cacmd3.ToString("F3", inv).Replace(".", ",")


        ' ===== Rupture =====
        Dim dmgRupture As Double
        If Not Double.TryParse(form.rupture_damage_1_9.Text.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, dmgRupture) Then Exit Sub

        If Not Double.TryParse(form.factmit.Text.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, factMit) Then Exit Sub

        Dim effinn As Double
        If Not Double.TryParse(form.eneffn.Text.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, effinn) Then Exit Sub

        Dim cacmd4 As Double = dmgRupture * ((1 - factMit) / effinn)

        ' ===== Output =====
        form.cacmd_10_4.Text = cacmd4.ToString("F2", inv).Replace(".", ",")

        step15_CACMD_2(form)
    End Sub


    Public Sub step15_CACMD_2(form As CoF3)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Mitigation factor =====
        Dim factMit As Double
        If Not Double.TryParse(form.factmit.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, factMit) Then Exit Sub

        ' ===== Small =====
        Dim dmgSmall As Double
        If Not Double.TryParse(form.small_damage_2_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, dmgSmall) Then Exit Sub

        Dim cacmd1 As Double = dmgSmall * (1 - factMit)
        form.cacmd_10_1_2.Text = cacmd1.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium =====
        Dim dmgMedium As Double
        If Not Double.TryParse(form.medium_damage_2_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, dmgMedium) Then Exit Sub

        Dim cacmd2 As Double = dmgMedium * (1 - factMit)
        form.cacmd_10_2_2.Text = cacmd2.ToString("F3", inv).Replace(".", ",")

        ' ===== Large =====
        Dim dmgLarge As Double
        If Not Double.TryParse(form.large_damage_2_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, dmgLarge) Then Exit Sub

        Dim cacmd3 As Double = dmgLarge * (1 - factMit)
        form.cacmd_10_3_2.Text = cacmd3.ToString("F3", inv).Replace(".", ",")


        ' ===== Rupture =====
        Dim dmgRupture As Double
        If Not Double.TryParse(form.rupture_damage_2_9.Text.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, dmgRupture) Then Exit Sub

        If Not Double.TryParse(form.factmit.Text.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, factMit) Then Exit Sub

        Dim effinn As Double
        If Not Double.TryParse(form.eneffn.Text.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, effinn) Then Exit Sub

        Dim cacmd4 As Double = dmgRupture * ((1 - factMit) / effinn)

        ' ===== Output =====
        form.cacmd_10_4_2.Text = cacmd4.ToString("F2", inv).Replace(".", ",")

        step16_CAinj_1(form)

    End Sub


    Public Sub step16_CAinj_1(form As CoF3)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Mitigation factor =====
        Dim factMit As Double
        If Not Double.TryParse(form.factmit.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, factMit) Then Exit Sub

        ' ===== Small =====
        Dim injurySmall As Double
        If Not Double.TryParse(form.small_Injury_1_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, injurySmall) Then Exit Sub

        Dim Cainj1 As Double = injurySmall * (1 - factMit)
        form.cainj_1_1.Text = Cainj1.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium =====
        Dim InjuryMedium As Double
        If Not Double.TryParse(form.medium_Injury_1_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, InjuryMedium) Then Exit Sub

        Dim Cainj2 As Double = InjuryMedium * (1 - factMit)
        form.cainj_2_1.Text = Cainj2.ToString("F3", inv).Replace(".", ",")

        ' ===== Large =====
        Dim InjuryLarge As Double
        If Not Double.TryParse(form.large_Injury_1_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, InjuryLarge) Then Exit Sub

        Dim Cainj3 As Double = InjuryLarge * (1 - factMit)
        form.cainj_3_1.Text = Cainj3.ToString("F3", inv).Replace(".", ",")

        ' ===== Rupture =====
        Dim injuryRupture As Double
        If Not Double.TryParse(form.rupture_Injury_1_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, injuryRupture) Then Exit Sub

        Dim effinn As Double
        If Not Double.TryParse(form.eneffn.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, effinn) Then Exit Sub

        Dim Cainj4 As Double = injuryRupture * ((1 - factMit) / effinn)
        form.cainj_4_1.Text = Cainj4.ToString("F2", inv).Replace(".", ",")

        step16_CAinj_2(form)

    End Sub



    Public Sub step16_CAinj_2(form As CoF3)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Mitigation factor =====
        Dim factMit As Double
        If Not Double.TryParse(form.factmit.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, factMit) Then Exit Sub

        ' ===== Small =====
        Dim injurySmall As Double
        If Not Double.TryParse(form.small_Injury_2_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, injurySmall) Then Exit Sub

        Dim Cainj1 As Double = injurySmall * (1 - factMit)
        form.cainj_1_2.Text = Cainj1.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium =====
        Dim InjuryMedium As Double
        If Not Double.TryParse(form.medium_Injury_2_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, InjuryMedium) Then Exit Sub

        Dim Cainj2 As Double = InjuryMedium * (1 - factMit)
        form.cainj_2_2.Text = Cainj2.ToString("F3", inv).Replace(".", ",")

        ' ===== Large =====
        Dim InjuryLarge As Double
        If Not Double.TryParse(form.large_Injury_2_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, InjuryLarge) Then Exit Sub

        Dim Cainj3 As Double = InjuryLarge * (1 - factMit)
        form.cainj_3_2.Text = Cainj3.ToString("F3", inv).Replace(".", ",")

        ' ===== Rupture =====
        Dim injuryRupture As Double
        If Not Double.TryParse(form.rupture_Injury_2_9.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, injuryRupture) Then Exit Sub

        Dim effinn As Double
        If Not Double.TryParse(form.eneffn.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, effinn) Then Exit Sub

        Dim Cainj4 As Double = injuryRupture * ((1 - factMit) / effinn)
        form.cainj_4_2.Text = Cainj4.ToString("F2", inv).Replace(".", ",")

        cacmd_10_1 = form.cacmd_10_1.Text
        cacmd_10_2 = form.cacmd_10_2.Text
        cacmd_10_3 = form.cacmd_10_3.Text
        cacmd_10_4 = form.cacmd_10_4.Text

        cacmd_10_1_2 = form.cacmd_10_1_2.Text
        cacmd_10_2_2 = form.cacmd_10_2_2.Text
        cacmd_10_3_2 = form.cacmd_10_3_2.Text
        cacmd_10_4_2 = form.cacmd_10_4_2.Text


        cainj_1_1 = form.cainj_1_1.Text
        cainj_2_1 = form.cainj_2_1.Text
        cainj_3_1 = form.cainj_3_1.Text
        cainj_4_1 = form.cainj_4_1.Text

        cainj_1_2 = form.cainj_1_2.Text
        cainj_2_2 = form.cainj_2_2.Text
        cainj_3_2 = form.cainj_3_2.Text
        cainj_4_2 = form.cainj_4_2.Text

    End Sub



    Public Sub step17_BlendedIC(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== fact1IC_11 (D53 = small_rate_8) =====
        Dim smallrate8 As Double
        If Not Double.TryParse(small_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, smallrate8) Then Exit Sub

        Dim fact1IC As Double = Math.Min(smallrate8 / 25.2, 1)
        form.fact1IC_11.Text = fact1IC.ToString("F9", inv).Replace(".", ",")

        ' ===== fact2IC_11 (D54 = medium_rate_8) =====
        Dim mediumrate8 As Double
        If Not Double.TryParse(medium_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, mediumrate8) Then Exit Sub

        Dim fact2IC As Double = Math.Min(mediumrate8 / 25.2, 1)
        form.fact2IC_11.Text = fact2IC.ToString("F9", inv).Replace(".", ",")

        ' ===== fact3IC_11 (H53 = large_rate_8) =====
        Dim largerate8 As Double
        If Not Double.TryParse(large_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, largerate8) Then Exit Sub

        Dim fact3IC As Double = Math.Min(largerate8 / 25.2, 1)
        form.fact3IC_11.Text = fact3IC.ToString("F0", inv).Replace(".", ",")

        ' ===== fact4IC_11 (H54 = rupture_rate_8) =====
        Dim rupturerate8 As Double
        If Not Double.TryParse(rupture_rate_8.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, rupturerate8) Then Exit Sub

        Dim fact4IC As Double = Math.Min(rupturerate8 / 25.2, 1)
        form.fact4IC_11.Text = fact4IC.ToString("F0", inv).Replace(".", ",")

        step18_ComponentDamageAutoIgnitionNotLikely(form)

    End Sub

    Public cacmd_10_1 As String = "0"
    Public cacmd_10_2 As String = "0"
    Public cacmd_10_3 As String = "0"
    Public cacmd_10_4 As String = "0"

    Public cacmd_10_1_2 As String = "0"
    Public cacmd_10_2_2 As String = "0"
    Public cacmd_10_3_2 As String = "0"
    Public cacmd_10_4_2 As String = "0"


    Public cainj_1_1 As String = "0"
    Public cainj_2_1 As String = "0"
    Public cainj_3_1 As String = "0"
    Public cainj_4_1 As String = "0"


    Public cainj_1_2 As String = "0"
    Public cainj_2_2 As String = "0"
    Public cainj_3_2 As String = "0"
    Public cainj_4_2 As String = "0"



    Public Sub step18_ComponentDamageAutoIgnitionNotLikely(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Small (1) =====
        Dim fact1IC As Double
        If Not Double.TryParse(form.fact1IC_11.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, fact1IC) Then Exit Sub

        Dim cacmd1 As Double
        If Not Double.TryParse(cacmd_10_1.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, cacmd1) Then Exit Sub

        Dim ainl1 As Double = cacmd1 * (1 - fact1IC)
        form.CAcmd_AINL_1_1.Text = ainl1.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium (2) =====
        Dim fact2IC As Double
        If Not Double.TryParse(form.fact2IC_11.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, fact2IC) Then Exit Sub

        Dim cacmd2 As Double
        If Not Double.TryParse(cacmd_10_2.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, cacmd2) Then Exit Sub

        Dim ainl2 As Double = cacmd2 * (1 - fact2IC)
        form.CAcmd_AINL_2_1.Text = ainl2.ToString("F3", inv).Replace(".", ",")

        ' ===== Large (3) =====
        Dim fact3IC As Double
        If Not Double.TryParse(form.fact3IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact3IC) Then Exit Sub

        Dim cacmd3 As Double
        If Not Double.TryParse(cacmd_10_3.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cacmd3) Then Exit Sub

        ' Rumus Excel:
        ' = cacmd_10_3*fact3IC_11+(0*(1-fact3IC_11))
        Dim ainl3 As Double = cacmd3 * fact3IC

        form.CAcmd_AINL_3_1.Text = ainl3.ToString("F3", inv).Replace(".", ",")

        ' ===== Rupture (4) =====
        Dim fact4IC As Double
        If Not Double.TryParse(form.fact4IC_11.Text.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, fact4IC) Then Exit Sub

        Dim cacmd4 As Double
        If Not Double.TryParse(cacmd_10_4.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, cacmd4) Then Exit Sub

        ' Rumus Excel:
        ' = cacmd_10_4*fact4IC_11+(0*(1-fact4IC_11))
        Dim ainl4 As Double = cacmd4 * fact4IC

        form.CAcmd_AINL_4_1.Text = ainl4.ToString("F3", inv).Replace(".", ",")

        step18_ComponentDamageAutoIgnitionLikely(form)
    End Sub

    Public Sub step18_ComponentDamageAutoIgnitionLikely(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Small (1) =====
        Dim fact1IC As Double
        If Not Double.TryParse(form.fact1IC_11.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, fact1IC) Then Exit Sub

        Dim cacmd1 As Double
        If Not Double.TryParse(cacmd_10_1_2.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, cacmd1) Then Exit Sub

        Dim ainl1 As Double = cacmd1 * (1 - fact1IC)
        form.CAcmd_AIL_1_2.Text = ainl1.ToString("F3", inv).Replace(".", ",")

        ' ===== Medium (2) =====
        Dim fact2IC As Double
        If Not Double.TryParse(form.fact2IC_11.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, fact2IC) Then Exit Sub

        Dim cacmd2 As Double
        If Not Double.TryParse(cacmd_10_2_2.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, cacmd2) Then Exit Sub

        Dim ainl2 As Double = cacmd2 * (1 - fact2IC)
        form.CAcmd_AIL_2_2.Text = ainl2.ToString("F3", inv).Replace(".", ",")

        ' ===== Large (3) =====
        Dim fact3IC As Double
        If Not Double.TryParse(form.fact3IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact3IC) Then Exit Sub

        Dim cacmd3 As Double
        If Not Double.TryParse(cacmd_10_3_2.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cacmd3) Then Exit Sub

        ' Rumus Excel:
        ' = cacmd_10_3*fact3IC_11+(0*(1-fact3IC_11))
        Dim ainl3 As Double = cacmd3 * fact3IC

        form.CAcmd_AIL_3_2.Text = ainl3.ToString("F3", inv).Replace(".", ",")

        ' ===== Rupture (4) =====
        Dim fact4IC As Double
        If Not Double.TryParse(form.fact4IC_11.Text.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, fact4IC) Then Exit Sub

        Dim cacmd4 As Double
        If Not Double.TryParse(cacmd_10_4_2.Replace(",", "."),
                       Globalization.NumberStyles.Any, inv, cacmd4) Then Exit Sub

        ' Rumus Excel:
        ' = cacmd_10_4*fact4IC_11+(0*(1-fact4IC_11))
        Dim ainl4 As Double = cacmd4 * fact4IC

        form.CAcmd_AIL_4_2.Text = ainl4.ToString("F3", inv).Replace(".", ",")

        step19_PersonnelInjuryAutoIgnitionNotLikely(form)
    End Sub


    Public Sub step19_PersonnelInjuryAutoIgnitionNotLikely(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' =====================================================
        ' Small (1) : CAinj * (1 - fact1IC)
        ' =====================================================
        Dim fact1IC As Double
        If Not Double.TryParse(form.fact1IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact1IC) Then Exit Sub

        Dim cainj1 As Double
        If Not Double.TryParse(cainj_1_1.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cainj1) Then Exit Sub

        Dim ainl1 As Double = cainj1 * (1 - fact1IC)
        form.CAinj_AINL_1_1.Text = ainl1.ToString("F3", inv).Replace(".", ",")


        ' =====================================================
        ' Medium (2) : CAinj * (1 - fact2IC)
        ' =====================================================
        Dim fact2IC As Double
        If Not Double.TryParse(form.fact2IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact2IC) Then Exit Sub

        Dim cainj2 As Double
        If Not Double.TryParse(cainj_2_1.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cainj2) Then Exit Sub

        Dim ainl2 As Double = cainj2 * (1 - fact2IC)
        form.CAinj_AINL_2_1.Text = ainl2.ToString("F3", inv).Replace(".", ",")


        ' =====================================================
        ' Large (3) : CAinj*fact3IC + 0*(1-fact3IC)
        ' =====================================================
        Dim fact3IC As Double
        If Not Double.TryParse(form.fact3IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact3IC) Then Exit Sub

        Dim cainj3 As Double
        If Not Double.TryParse(cainj_3_1.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cainj3) Then Exit Sub

        Dim ainl3 As Double = cainj3 * fact3IC
        form.CAinj_AINL_3_1.Text = ainl3.ToString("F3", inv).Replace(".", ",")


        ' =====================================================
        ' Rupture (4) : CAinj*fact4IC + 0*(1-fact4IC)
        ' =====================================================
        Dim fact4IC As Double
        If Not Double.TryParse(form.fact4IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact4IC) Then Exit Sub

        Dim cainj4 As Double
        If Not Double.TryParse(cainj_4_1.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cainj4) Then Exit Sub

        Dim ainl4 As Double = cainj4 * fact4IC
        form.CAinj_AINL_4_1.Text = ainl4.ToString("F3", inv).Replace(".", ",")


        step19_PersonnelInjuryAutoIgnitionLikely(form)
    End Sub


    Public Sub step19_PersonnelInjuryAutoIgnitionLikely(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' =====================================================
        ' Small (1) : CAinj * (1 - fact1IC)
        ' =====================================================
        Dim fact1IC As Double
        If Not Double.TryParse(form.fact1IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact1IC) Then Exit Sub

        Dim cainj1 As Double
        If Not Double.TryParse(cainj_1_2.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cainj1) Then Exit Sub

        Dim ainl1 As Double = cainj1 * (1 - fact1IC)
        form.CAinj_AIL_1_2.Text = ainl1.ToString("F3", inv).Replace(".", ",")


        ' =====================================================
        ' Medium (2) : CAinj * (1 - fact2IC)
        ' =====================================================
        Dim fact2IC As Double
        If Not Double.TryParse(form.fact2IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact2IC) Then Exit Sub

        Dim cainj2 As Double
        If Not Double.TryParse(cainj_2_2.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cainj2) Then Exit Sub

        Dim ainl2 As Double = cainj2 * (1 - fact2IC)
        form.CAinj_AIL_2_2.Text = ainl2.ToString("F3", inv).Replace(".", ",")


        ' =====================================================
        ' Large (3) : CAinj*fact3IC + 0*(1-fact3IC)
        ' =====================================================
        Dim fact3IC As Double
        If Not Double.TryParse(form.fact3IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact3IC) Then Exit Sub

        Dim cainj3 As Double
        If Not Double.TryParse(cainj_3_2.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cainj3) Then Exit Sub

        Dim ainl3 As Double = cainj3 * fact3IC
        form.CAinj_AIL_3_2.Text = ainl3.ToString("F3", inv).Replace(".", ",")


        ' =====================================================
        ' Rupture (4) : CAinj*fact4IC + 0*(1-fact4IC)
        ' =====================================================
        Dim fact4IC As Double
        If Not Double.TryParse(form.fact4IC_11.Text.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, fact4IC) Then Exit Sub

        Dim cainj4 As Double
        If Not Double.TryParse(cainj_4_2.Replace(",", "."),
                               Globalization.NumberStyles.Any, inv, cainj4) Then Exit Sub

        Dim ainl4 As Double = cainj4 * fact4IC
        form.CAinj_AIL_4_2.Text = ainl4.ToString("F3", inv).Replace(".", ",")

        step20_C6(form)
    End Sub


    Public AIT As String = "0"
    Public op_temp As String = "0"

    Public Sub step20_C6(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== tampilkan input =====
        form.AIT_12.Text = AIT
        form.Op_Temp_12.Text = op_temp

        ' ===== parsing AIT & Ts =====
        Dim AITval As Double
        If Not Double.TryParse(AIT.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, AITval) Then Exit Sub

        Dim Ts As Double
        If Not Double.TryParse(op_temp.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, Ts) Then Exit Sub

        ' ===== C6 (ikut Excel sekarang) =====
        Dim tempK As Double = 55.6
        Dim C6 As Double = (tempK - 273.15) * 9 / 5 + 32
        form.C6_12.Text = C6.ToString("F2", inv).Replace(".", ",")

        ' ===== HITUNG factAIT (INI YANG DIPERBAIKI) =====
        Dim factAIT As Double

        If (Ts + C6) <= AITval Then
            factAIT = 0

        ElseIf (Ts - C6) >= AITval Then
            factAIT = 1

        Else
            factAIT = (Ts - AITval + C6) / (2 * C6)
        End If

        ' ===== pengaman =====
        If factAIT < 0 Then factAIT = 0
        If factAIT > 1 Then factAIT = 1

        ' ===== output =====
        form.factAIT_12.Text = factAIT.ToString("F0", inv).Replace(".", ",")
        step21_CAcmd_Flame(form)
    End Sub

    Public Sub step21_CAcmd_Flame(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== factAIT =====
        Dim factAIT As Double
        If Not Double.TryParse(form.factAIT_12.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, factAIT) Then Exit Sub

        ' =========================
        ' Small (1)
        ' =========================
        Dim ail1 As Double
        If Not Double.TryParse(form.CAcmd_AIL_1_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ail1) Then Exit Sub

        Dim ainl1 As Double
        If Not Double.TryParse(form.CAcmd_AINL_1_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ainl1) Then Exit Sub

        Dim flame1 As Double = (ail1 * factAIT) + (ainl1 * (1 - factAIT))
        form.CAcmd_flam_1_1.Text = flame1.ToString("F3", inv).Replace(".", ",")

        ' =========================
        ' Medium (2)
        ' =========================
        Dim ail2 As Double
        If Not Double.TryParse(form.CAcmd_AIL_2_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ail2) Then Exit Sub

        Dim ainl2 As Double
        If Not Double.TryParse(form.CAcmd_AINL_2_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ainl2) Then Exit Sub

        Dim flame2 As Double = (ail2 * factAIT) + (ainl2 * (1 - factAIT))
        form.CAcmd_flam_2_1.Text = flame2.ToString("F3", inv).Replace(".", ",")

        ' =========================
        ' Large (3)
        ' =========================
        Dim ail3 As Double
        If Not Double.TryParse(form.CAcmd_AIL_3_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ail3) Then Exit Sub

        Dim ainl3 As Double
        If Not Double.TryParse(form.CAcmd_AINL_3_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ainl3) Then Exit Sub

        Dim flame3 As Double = (ail3 * factAIT) + (ainl3 * (1 - factAIT))
        form.CAcmd_flam_3_1.Text = flame3.ToString("F3", inv).Replace(".", ",")

        ' =========================
        ' Rupture (4)
        ' =========================
        Dim ail4 As Double
        If Not Double.TryParse(form.CAcmd_AIL_4_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ail4) Then Exit Sub

        Dim ainl4 As Double
        If Not Double.TryParse(form.CAcmd_AINL_4_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ainl4) Then Exit Sub

        Dim flame4 As Double = (ail4 * factAIT) + (ainl4 * (1 - factAIT))
        form.CAcmd_flam_4_1.Text = flame4.ToString("F3", inv).Replace(".", ",")


        step22_CAinj_Flame(form)
    End Sub

    Public Sub step22_CAinj_Flame(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== factAIT =====
        Dim factAIT As Double
        If Not Double.TryParse(form.factAIT_12.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, factAIT) Then Exit Sub

        ' =========================
        ' Small (1)
        ' =========================
        Dim ail1 As Double
        If Not Double.TryParse(form.CAinj_AIL_1_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ail1) Then Exit Sub

        Dim ainl1 As Double
        If Not Double.TryParse(form.CAinj_AINL_1_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ainl1) Then Exit Sub

        Dim flame1 As Double = (ail1 * factAIT) + (ainl1 * (1 - factAIT))
        form.CAinj_flam_1_2.Text = flame1.ToString("F3", inv).Replace(".", ",")

        ' =========================
        ' Medium (2)
        ' =========================
        Dim ail2 As Double
        If Not Double.TryParse(form.CAinj_AIL_2_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ail2) Then Exit Sub

        Dim ainl2 As Double
        If Not Double.TryParse(form.CAinj_AINL_2_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ainl2) Then Exit Sub

        Dim flame2 As Double = (ail2 * factAIT) + (ainl2 * (1 - factAIT))
        form.CAinj_flam_2_2.Text = flame2.ToString("F3", inv).Replace(".", ",")

        ' =========================
        ' Large (3)
        ' =========================
        Dim ail3 As Double
        If Not Double.TryParse(form.CAinj_AIL_3_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ail3) Then Exit Sub

        Dim ainl3 As Double
        If Not Double.TryParse(form.CAinj_AINL_3_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ainl3) Then Exit Sub

        Dim flame3 As Double = (ail3 * factAIT) + (ainl3 * (1 - factAIT))
        form.CAinj_flam_3_2.Text = flame3.ToString("F3", inv).Replace(".", ",")

        ' =========================
        ' Rupture (4)
        ' =========================
        Dim ail4 As Double
        If Not Double.TryParse(form.CAinj_AIL_4_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ail4) Then Exit Sub

        Dim ainl4 As Double
        If Not Double.TryParse(form.CAinj_AINL_4_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, ainl4) Then Exit Sub

        Dim flame4 As Double = (ail4 * factAIT) + (ainl4 * (1 - factAIT))
        form.CAinj_flam_4_2.Text = flame4.ToString("F3", inv).Replace(".", ",")

    End Sub


    Public Sub step23_GFF(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        If form.ComponentType.SelectedItem = "PIPE-8" Then

            ' ===== GFF standar (PIPE-8) =====
            Dim gff1 As Double = 0.000008
            Dim gff2 As Double = 0.00002
            Dim gff3 As Double = 0.000002
            Dim gff4 As Double = 0.0000006

            ' ===== Output ke UI =====
            form.gff_1_13.Text = gff1.ToString("0.00E+00", inv)
            form.gff_2_13.Text = gff2.ToString("0.00E+00", inv)
            form.gff_3_13.Text = gff3.ToString("0.00E+00", inv)
            form.gff_4_13.Text = gff4.ToString("0.00E+00", inv)

            ' ===== Total GFF =====
            Dim gffTotal As Double = gff1 + gff2 + gff3 + gff4
            form.gff_total_13.Text = gffTotal.ToString("0.00E+00", inv)
        End If
        step24_Final_CAcmd_Flame(form)
        step24_Final_CAinj_Flame(form)
    End Sub


    Public Sub step24_Final_CAcmd_Flame(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== GFF standar (PIPE-8) =====
        Dim gff1 As Double = 0.000008
        Dim gff2 As Double = 0.00002
        Dim gff3 As Double = 0.000002
        Dim gff4 As Double = 0.0000006

        Dim gffTotal As Double = gff1 + gff2 + gff3 + gff4
        If gffTotal = 0 Then Exit Sub

        ' ===== CAcmd Flame =====
        Dim c1 As Double
        If Not Double.TryParse(form.CAcmd_flam_1_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, c1) Then Exit Sub

        Dim c2 As Double
        If Not Double.TryParse(form.CAcmd_flam_2_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, c2) Then Exit Sub

        Dim c3 As Double
        If Not Double.TryParse(form.CAcmd_flam_3_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, c3) Then Exit Sub

        Dim c4 As Double
        If Not Double.TryParse(form.CAcmd_flam_4_1.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, c4) Then Exit Sub

        ' ===== Rumus Excel (PERSIS) =====
        Dim finalCAcmdFlame As Double =
        ((gff1 * c1) +
         (gff2 * c2) +
         (gff3 * c3) +
         (gff4 * c4)) / gffTotal

        ' ===== Output =====
        form.CAcmd_flam_13.Text = finalCAcmdFlame.ToString("F3", inv).Replace(".", ",")

    End Sub


    Public Sub step24_Final_CAinj_Flame(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== GFF standar (PIPE-8) =====
        Dim gff1 As Double = 0.000008
        Dim gff2 As Double = 0.00002
        Dim gff3 As Double = 0.000002
        Dim gff4 As Double = 0.0000006

        Dim gffTotal As Double = gff1 + gff2 + gff3 + gff4
        If gffTotal = 0 Then Exit Sub

        ' ===== CAinj Flame =====
        Dim c1 As Double
        If Not Double.TryParse(form.CAinj_flam_1_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, c1) Then Exit Sub

        Dim c2 As Double
        If Not Double.TryParse(form.CAinj_flam_2_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, c2) Then Exit Sub

        Dim c3 As Double
        If Not Double.TryParse(form.CAinj_flam_3_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, c3) Then Exit Sub

        Dim c4 As Double
        If Not Double.TryParse(form.CAinj_flam_4_2.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, c4) Then Exit Sub

        ' ===== Rumus Excel (PERSIS) =====
        Dim finalCAinjFlame As Double =
        ((gff1 * c1) +
         (gff2 * c2) +
         (gff3 * c3) +
         (gff4 * c4)) / gffTotal

        ' ===== Output =====
        form.CAinj_flam_13.Text = finalCAinjFlame.ToString("F3", inv).Replace(".", ",")

        step25_Final_CA(form)

    End Sub

    Public Sub step25_Final_CA(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Ambil Component Damage =====
        Dim cacmd As Double
        If Not Double.TryParse(form.CAcmd_flam_13.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, cacmd) Then Exit Sub

        ' ===== Ambil Personnel Injury =====
        Dim cainj As Double
        If Not Double.TryParse(form.CAinj_flam_13.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, cainj) Then Exit Sub

        ' ===== Rumus Excel (PERSIS) =====
        Dim CA As Double = Math.Max(cacmd, cainj)

        ' ===== Output =====
        form.CA_13.Text = CA.ToString("F3", inv).Replace(".", ",")

        ca_risk = form.CA_13.Text


        step26_CoF_Category(form)
    End Sub


    Public Sub step26_CoF_Category(form As CoF4)

        Dim inv As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        ' ===== Ambil Final Consequence Area =====
        Dim CA As Double
        If Not Double.TryParse(form.CA_13.Text.Replace(",", "."),
                           Globalization.NumberStyles.Any, inv, CA) Then Exit Sub

        ' ===== Tentukan CoF Category =====
        Dim cofCat As String

        If CA <= 100 Then
            cofCat = "A"
        ElseIf CA <= 1000 Then
            cofCat = "B"
        ElseIf CA <= 10000 Then
            cofCat = "C"
        ElseIf CA <= 100000 Then
            cofCat = "D"
        Else
            cofCat = "E"
        End If

        ' ===== Output =====
        form.CoF_Category_13.Text = cofCat

        cof_catagory_risk = form.CoF_Category_13.Text

    End Sub









End Module
