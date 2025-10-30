<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCadastro
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        labelNovoUsuario = New Label()
        labelNovaSenha = New Label()
        labelTipoUsuario = New Label()
        txtNovoUsuario = New TextBox()
        txtNovaSenha = New TextBox()
        cmbTipoUsuario = New ComboBox()
        btnSalvar = New Button()
        btnVoltar = New Button()
        SuspendLayout()
        ' 
        ' labelNovoUsuario
        ' 
        labelNovoUsuario.AutoSize = True
        labelNovoUsuario.Location = New Point(228, 98)
        labelNovoUsuario.Name = "labelNovoUsuario"
        labelNovoUsuario.Size = New Size(50, 15)
        labelNovoUsuario.TabIndex = 0
        labelNovoUsuario.Text = "Usuário:"
        ' 
        ' labelNovaSenha
        ' 
        labelNovaSenha.AutoSize = True
        labelNovaSenha.Location = New Point(228, 126)
        labelNovaSenha.Name = "labelNovaSenha"
        labelNovaSenha.Size = New Size(42, 15)
        labelNovaSenha.TabIndex = 1
        labelNovaSenha.Text = "Senha:"
        ' 
        ' labelTipoUsuario
        ' 
        labelTipoUsuario.AutoSize = True
        labelTipoUsuario.Location = New Point(186, 162)
        labelTipoUsuario.Name = "labelTipoUsuario"
        labelTipoUsuario.Size = New Size(92, 15)
        labelTipoUsuario.TabIndex = 2
        labelTipoUsuario.Text = "Tipo de Usuário:"
        ' 
        ' txtNovoUsuario
        ' 
        txtNovoUsuario.Location = New Point(293, 95)
        txtNovoUsuario.Name = "txtNovoUsuario"
        txtNovoUsuario.Size = New Size(100, 23)
        txtNovoUsuario.TabIndex = 3
        ' 
        ' txtNovaSenha
        ' 
        txtNovaSenha.Location = New Point(293, 123)
        txtNovaSenha.Name = "txtNovaSenha"
        txtNovaSenha.Size = New Size(100, 23)
        txtNovaSenha.TabIndex = 4
        ' 
        ' cmbTipoUsuario
        ' 
        cmbTipoUsuario.FormattingEnabled = True
        cmbTipoUsuario.Items.AddRange(New Object() {"Administrador", "Usuário"})
        cmbTipoUsuario.Location = New Point(284, 159)
        cmbTipoUsuario.Name = "cmbTipoUsuario"
        cmbTipoUsuario.Size = New Size(121, 23)
        cmbTipoUsuario.TabIndex = 5
        ' 
        ' btnSalvar
        ' 
        btnSalvar.Location = New Point(304, 212)
        btnSalvar.Name = "btnSalvar"
        btnSalvar.Size = New Size(75, 23)
        btnSalvar.TabIndex = 6
        btnSalvar.Text = "Salvar"
        btnSalvar.UseVisualStyleBackColor = True
        ' 
        ' btnVoltar
        ' 
        btnVoltar.Location = New Point(304, 241)
        btnVoltar.Name = "btnVoltar"
        btnVoltar.Size = New Size(75, 23)
        btnVoltar.TabIndex = 7
        btnVoltar.Text = "Voltar"
        btnVoltar.UseVisualStyleBackColor = True
        ' 
        ' FormCadastro
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnVoltar)
        Controls.Add(btnSalvar)
        Controls.Add(cmbTipoUsuario)
        Controls.Add(txtNovaSenha)
        Controls.Add(txtNovoUsuario)
        Controls.Add(labelTipoUsuario)
        Controls.Add(labelNovaSenha)
        Controls.Add(labelNovoUsuario)
        Name = "FrmCadastro"
        Text = "Tela Cadastro"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents labelNovoUsuario As Label
    Friend WithEvents labelNovaSenha As Label
    Friend WithEvents labelTipoUsuario As Label
    Friend WithEvents txtNovoUsuario As TextBox
    Friend WithEvents txtNovaSenha As TextBox
    Friend WithEvents cmbTipoUsuario As ComboBox
    Friend WithEvents btnSalvar As Button
    Friend WithEvents btnVoltar As Button
End Class
