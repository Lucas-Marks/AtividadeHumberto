Public Class FrmLogin

    Private Sub btnEntrar_Click(sender As Object, e As EventArgs) Handles btnEntrar.Click
        Try
            Dim usuario As String = txtUsuario.Text.Trim()
            Dim senha As String = txtSenha.Text.Trim()

            If usuario = "" Or senha = "" Then
                MessageBox.Show("Preencha usuário e senha!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim caminhoArquivo As String = Application.StartupPath & "\usuarios.txt"

            If Not IO.File.Exists(caminhoArquivo) Then
                MessageBox.Show("Nenhum usuário cadastrado ainda!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim autenticado As Boolean = False
            Dim tipoUsuario As String = ""

            For Each linha In IO.File.ReadAllLines(caminhoArquivo)
                Dim partes() As String = linha.Split(";"c)
                If partes.Length = 3 AndAlso partes(0) = usuario AndAlso partes(1) = senha Then
                    autenticado = True
                    tipoUsuario = partes(2)
                    Exit For
                End If
            Next

            If autenticado Then
                MessageBox.Show("Login realizado com sucesso!", "Bem-vindo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim principal As New FrmPrincipal()
                principal.NomeUsuario = usuario
                principal.TipoUsuario = tipoUsuario
                principal.Show()
                Me.Hide()
            Else
                MessageBox.Show("Usuário ou senha incorretos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Erro ao tentar fazer login: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCadastro_Click(sender As Object, e As EventArgs) Handles btnCadastro.Click
        Dim telaCadastro As New FrmCadastro()
        telaCadastro.Show()
        Me.Hide()
    End Sub

End Class
