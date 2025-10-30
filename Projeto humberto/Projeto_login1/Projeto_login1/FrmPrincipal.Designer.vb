<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPrincipal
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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblBoasVindas = New Label()
        btnSair = New Button()
        SuspendLayout()
        ' 
        ' lblBoasVindas
        ' 
        lblBoasVindas.AutoSize = True
        lblBoasVindas.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        lblBoasVindas.Location = New Point(250, 150)
        lblBoasVindas.Name = "lblBoasVindas"
        lblBoasVindas.Size = New Size(184, 21)
        lblBoasVindas.TabIndex = 0
        lblBoasVindas.Text = "Bem-vindo ao sistema!"
        ' 
        ' btnSair
        ' 
        btnSair.Location = New Point(300, 200)
        btnSair.Name = "btnSair"
        btnSair.Size = New Size(100, 30)
        btnSair.TabIndex = 1
        btnSair.Text = "Sair"
        btnSair.UseVisualStyleBackColor = True
        ' 
        ' FrmPrincipal
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(700, 400)
        Controls.Add(btnSair)
        Controls.Add(lblBoasVindas)
        Name = "FrmPrincipal"
        Text = "Tela Principal"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblBoasVindas As Label
    Friend WithEvents btnSair As Button
End Class
