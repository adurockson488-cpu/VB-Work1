Public Class Form3
    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim wardRate As Integer
        Dim days As Integer
        Dim wardCharges As Double
        Dim treatmentCharges As Double = 0
        Dim subtotal As Double
        Dim vat As Double
        Dim finalBill As Double

        days = Val(txtDays.Text)

        If chGeneral.Checked Then
            wardRate = 200
        ElseIf chSemi.Checked Then
            wardRate = 350
        ElseIf chPrivate.Checked Then
            wardRate = 500
        End If

        wardCharges = wardRate * days

        If chLabTest.Checked Then treatmentCharges += 150
        If chxray.Checked Then treatmentCharges += 100
        If chSurgery.Checked Then treatmentCharges += 1000

        subtotal = wardCharges + treatmentCharges
        vat = subtotal * 0.12
        finalBill = subtotal + vat

        lblSubtotal.Text = subtotal
        lblVAT.Text = vat
        lblTotal.Text = finalBill

        If finalBill > 5000 Then
            MessageBox.Show("Premium Billing Category")
        End If
    End Sub

    Private Sub lblSubtotal_TextChanged(sender As Object, e As EventArgs) Handles lblSubtotal.TextChanged
        lblSubtotal.ReadOnly = True
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub lblVAT_TextChanged(sender As Object, e As EventArgs) Handles lblVAT.TextChanged
        lblVAT.ReadOnly = True
    End Sub

    Private Sub lblTotal_TextChanged(sender As Object, e As EventArgs) Handles lblTotal.TextChanged
        lblTotal.ReadOnly = True
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class