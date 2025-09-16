Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnValidate.Click
        Try
            Dim age As Integer
            ' Try to convert the input to integer
            age = Integer.Parse(txtAge.Text)

            ' Check if age is negative and throw a normal exception with a message
            If age < 0 Then
                Throw New Exception("Age cannot be negative.")
            End If

            ' If all good
            lblMessage.Text = $"Age entered: {age}"
            lblMessage.ForeColor = Color.Green

        Catch ex As FormatException
            lblMessage.Text = "Please enter a valid numeric age."
            lblMessage.ForeColor = Color.Red

        Catch ex As Exception
            ' This will catch the negative age exception and other exceptions
            lblMessage.Text = ex.Message
            lblMessage.ForeColor = Color.Red
        End Try
    End Sub
End Class
