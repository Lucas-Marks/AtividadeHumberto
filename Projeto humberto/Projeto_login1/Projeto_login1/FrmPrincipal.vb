Public Class FrmPrincipal
    Public Property NomeUsuario As String
    Public Property TipoUsuario As String

    Private Sub FrmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblBoasVindas.Text = $"Bem-vindo, {NomeUsuario}! (Perfil: {TipoUsuario})"
    End Sub

    Private Sub btnSair_Click(sender As Object, e As EventArgs) Handles btnSair.Click
        Dim loginForm As New FrmLogin()
        loginForm.Show()
        Me.Close()
    End Sub
End Class
