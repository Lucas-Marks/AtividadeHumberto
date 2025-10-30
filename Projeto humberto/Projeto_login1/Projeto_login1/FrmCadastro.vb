Public Class FrmCadastro

    Private Sub FrmCadastro_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbTipoUsuario.Items.Clear()
        cmbTipoUsuario.Items.Add("Administrador")
        cmbTipoUsuario.Items.Add("Usuário")
        cmbTipoUsuario.SelectedIndex = 0
    End Sub

    Private Sub btnSalvar_Click(sender As Object, e As EventArgs) Handles btnSalvar.Click
        Try
            Dim novoUsuario As String = txtNovoUsuario.Text.Trim()
            Dim novaSenha As String = txtNovaSenha.Text.Trim()
            Dim tipoUsuario As String = cmbTipoUsuario.SelectedItem.ToString()

            If novoUsuario = "" Or novaSenha = "" Then
                MessageBox.Show("Preencha todos os campos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim caminhoArquivo As String = Application.StartupPath & "\usuarios.txt"

            Dim linhas() As String = {}
            If IO.File.Exists(caminhoArquivo) Then
                linhas = IO.File.ReadAllLines(caminhoArquivo)
            End If

            For Each linha In linhas
                Dim partes() As String = linha.Split(";"c)
                If partes(0).ToLower() = novoUsuario.ToLower() Then
                    MessageBox.Show("Este usuário já está cadastrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
            Next

            Dim novoRegistro As String = $"{novoUsuario};{novaSenha};{tipoUsuario}"
            IO.File.AppendAllText(caminhoArquivo, novoRegistro & Environment.NewLine)

            MessageBox.Show("Usuário cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim telaLogin As New FrmLogin()
            telaLogin.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Erro ao salvar o cadastro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnVoltar_Click(sender As Object, e As EventArgs) Handles btnVoltar.Click
        Dim telaLogin As New FrmLogin()
        telaLogin.Show()
        Me.Hide()
    End Sub

End Class
