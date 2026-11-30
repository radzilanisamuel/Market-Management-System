Public Class frmSpecials
    ' Name: Tshilidzi
    ' Student Number: 226133309
    ' Date: 28 July 2026

    Private Sub btnAmagwinya_Click(sender As Object, e As EventArgs) Handles btnAmagwinya.Click
        lblSpecial.Text = "Today's Special: 3 Amagwinya for R20"
    End Sub

    Private Sub btnAirtime_Click(sender As Object, e As EventArgs) Handles btnAirtime.Click
        lblSpecial.Text = "Airtime: Buy R20 Get R25. Data: 1GB for R15"
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lblSpecial.Text = ""
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub


End Class