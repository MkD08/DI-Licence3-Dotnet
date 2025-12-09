<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class facteur
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        Button1 = New Button()
        Button2 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(43, 99)
        Label1.Name = "Label1"
        Label1.Size = New Size(80, 25)
        Label1.TabIndex = 0
        Label1.Text = "Montant"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(396, 96)
        Label2.Name = "Label2"
        Label2.Size = New Size(135, 25)
        Label2.TabIndex = 1
        Label2.Text = "Prix de livraison"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(428, 244)
        Label3.Name = "Label3"
        Label3.Size = New Size(112, 25)
        Label3.TabIndex = 2
        Label3.Text = "Cout d'achat"
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = SystemColors.Menu
        TextBox1.Location = New Point(123, 93)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(196, 31)
        TextBox1.TabIndex = 3
        ' 
        ' TextBox2
        ' 
        TextBox2.BackColor = SystemColors.Menu
        TextBox2.Location = New Point(537, 93)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(196, 31)
        TextBox2.TabIndex = 4
        ' 
        ' TextBox3
        ' 
        TextBox3.BackColor = SystemColors.Menu
        TextBox3.Location = New Point(537, 238)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(196, 31)
        TextBox3.TabIndex = 5
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(123, 232)
        Button1.Name = "Button1"
        Button1.Size = New Size(117, 37)
        Button1.TabIndex = 6
        Button1.Text = "Calcul"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(310, 360)
        Button2.Name = "Button2"
        Button2.Size = New Size(148, 42)
        Button2.TabIndex = 14
        Button2.Text = "<- Menu"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' facteur
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(TextBox3)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "facteur"
        Text = "facteur"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
End Class
