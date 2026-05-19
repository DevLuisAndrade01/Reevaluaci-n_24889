Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Label4.Text = "[X]"
        If ComboBox1.Text = "modo aire acondicionado" Then
            Label4.Text = "18"
            PictureBox2.Visible = False
            PictureBox1.Visible = True
        ElseIf ComboBox1.Text = "modo ventilación" Then
            Label4.Text = "24"
            PictureBox2.Visible = False
            PictureBox1.Visible = True
        ElseIf ComboBox1.Text = "modo calefacción" Then
            Label4.Text = "32"
            PictureBox2.Visible = True
            PictureBox1.Visible = False
        End If
    End Sub
End Class