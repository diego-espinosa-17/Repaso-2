Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim num = Num1.Text
        Dim entero = Val(num)
        Dim operacion = entero * 2
        Label2.Text = operacion
    End Sub

    Private Sub BtnSuma_Click(sender As Object, e As EventArgs) Handles BtnSuma.Click
        Dim numero1 = Val(Num1.Text)
        Dim numero2 = Val(Num2.Text)
        Dim resultado = numero1 + numero2
        Label4.Text = resultado
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim numero1 = Val(Num1.Text)
        Dim numero2 = Val(Num2.Text)
        Dim resultado = numero1 - numero2
        Label5.Text = resultado
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim numero1 = Val(Num1.Text)
        Dim numero2 = Val(Num2.Text)
        Dim resultado = numero1 * numero2
        Label6.Text = resultado
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Num2.Text = 0 Then
            Label7.Text = "Error"
        Else
            Dim numero1 = Val(Num1.Text)
            Dim numero2 = Val(Num2.Text)
            Dim resultado = numero1 / numero2
            Label7.Text = resultado
        End If
    End Sub
End Class
