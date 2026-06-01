<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEstadisticas
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblResultados = New Label()
        SuspendLayout()
        ' 
        ' lblResultados
        ' 
        lblResultados.AutoSize = True
        lblResultados.Location = New Point(40, 9)
        lblResultados.Name = "lblResultados"
        lblResultados.Size = New Size(0, 15)
        lblResultados.TabIndex = 0
        ' 
        ' frmEstadisticas
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblResultados)
        Name = "frmEstadisticas"
        Text = "Estadisticas"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblResultados As Label
End Class
