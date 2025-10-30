<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        labelUsuario = New Label()
        labelSenha = New Label()
        txtUsuario = New TextBox()
        txtSenha = New TextBox()
        btnEntrar = New Button()
        btnCadastro = New Button()
        SuspendLayout()
        ' 
        ' labelUsuario
        ' 
        labelUsuario.AutoSize = True
        labelUsuario.Location = New Point(200, 109)
        labelUsuario.Name = "labelUsuario"
        labelUsuario.Size = New Size(50, 15)
        labelUsuario.TabIndex = 0
        labelUsuario.Text = "Usuário:"
        ' 
        ' labelSenha
        ' 
        labelSenha.AutoSize = True
        labelSenha.Location = New Point(200, 160)
        labelSenha.Name = "labelSenha"
        labelSenha.Size = New Size(42, 15)
        labelSenha.TabIndex = 1
        labelSenha.Text = "Senha:"
        ' 
        ' txtUsuario
        ' 
        txtUsuario.Location = New Point(259, 106)
        txtUsuario.Name = "txtUsuario"
        txtUsuario.Size = New Size(100, 23)
        txtUsuario.TabIndex = 2
        ' 
        ' txtSenha
        ' 
        txtSenha.Location = New Point(259, 157)
        txtSenha.Name = "txtSenha"
        txtSenha.Size = New Size(100, 23)
        txtSenha.TabIndex = 3
        txtSenha.UseSystemPasswordChar = True
        ' 
        ' btnEntrar
        ' 
        btnEntrar.Location = New Point(271, 208)
        btnEntrar.Name = "btnEntrar"
        btnEntrar.Size = New Size(75, 23)
        btnEntrar.TabIndex = 4
        btnEntrar.Text = "Entrar"
        btnEntrar.UseVisualStyleBackColor = True
        ' 
        ' btnCadastro
        ' 
        btnCadastro.AutoSize = True
        btnCadastro.Location = New Point(265, 237)
        btnCadastro.Name = "btnCadastro"
        btnCadastro.Size = New Size(88, 25)
        btnCadastro.TabIndex = 5
        btnCadastro.Text = "Cadastrar-se"
        btnCadastro.UseVisualStyleBackColor = True
        ' 
        ' FrmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        ClientSize = New Size(800, 450)
        Controls.Add(btnCadastro)
        Controls.Add(btnEntrar)
        Controls.Add(txtSenha)
        Controls.Add(txtUsuario)
        Controls.Add(labelSenha)
        Controls.Add(labelUsuario)
        Name = "FrmLogin"
        Text = "Tela de Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents labelUsuario As Label
    Friend WithEvents labelSenha As Label
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents txtSenha As TextBox
    Friend WithEvents btnEntrar As Button
    Friend WithEvents btnCadastro As Button

End Class
