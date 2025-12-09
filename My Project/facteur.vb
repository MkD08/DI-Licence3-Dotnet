Public Class facteur
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim amount, livraison As Double
        livraison = TextBox1.Text * 0.06
        amount = TextBox1.Text + livraison
        TextBox2.Text = livraison
        TextBox3.Text = amount
        TextBox1.Clear()
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        TextBox2.ReadOnly = True
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged
        TextBox3.ReadOnly = True

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Dim m As New menu
        'm.show()
    End Sub
End Class