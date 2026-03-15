Public Class Form4
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnEligible.Click
        Dim gpa As Double = Val(txtGPA.Text)
        Dim income As Double = Val(txtFamily.Text)

        If gpa >= 2.5 And income <= 40000 Then
            MessageBox.Show("You are Eligible.")
            btnRepay.Enabled = True
        ElseIf gpa < 0 Then
            MessageBox.Show("GPA cannot be negative. Please enter a valid GPA.")
        Else
            MessageBox.Show(" Application Loan Rejected")
            btnRepay.Enabled = False
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub btnRepay_Click(sender As Object, e As EventArgs) Handles btnRepay.Click
        Dim P As Double = Val(txtAmount.Text)
        Dim r As Double = 0.08 / 12
        Dim n As Integer = 60

        Dim monthlyPayment As Double

        monthlyPayment = (P * r * (1 + r) ^ n) / ((1 + r) ^ n - 1)

        Dim totalPayment As Double = monthlyPayment * n

        txtMonthly.Text = monthlyPayment.ToString("F2")
        txtTotalRepayment.Text = totalPayment.ToString("F2")

    End Sub

    Private Sub txtMonthly_TextChanged(sender As Object, e As EventArgs) Handles txtMonthly.TextChanged
        txtMonthly.ReadOnly = True
    End Sub

    Private Sub txtTotalRepayment_TextChanged(sender As Object, e As EventArgs) Handles txtTotalRepayment.TextChanged
        txtTotalRepayment.ReadOnly = True
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class