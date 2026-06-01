<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPrincipal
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
        GbInfo = New GroupBox()
        pbImagen = New PictureBox()
        Label7 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txtDescripcion = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        txtDuracion = New TextBox()
        txtOrigen = New TextBox()
        txtTitulo = New TextBox()
        cmbTipo = New ComboBox()
        cmbGenero = New ComboBox()
        dgvContenidos = New DataGridView()
        colId = New DataGridViewTextBoxColumn()
        colTitulo = New DataGridViewTextBoxColumn()
        colTipo = New DataGridViewTextBoxColumn()
        colGenero = New DataGridViewTextBoxColumn()
        colOrigen = New DataGridViewTextBoxColumn()
        colDuracion = New DataGridViewTextBoxColumn()
        colDescripcion = New DataGridViewTextBoxColumn()
        GbAcciones = New GroupBox()
        btnCargarImagen = New Button()
        btnSalir = New Button()
        btnEstadisticas = New Button()
        btnLimpiar = New Button()
        btnGuardar = New Button()
        btnEliminar = New Button()
        lblFecha = New Label()
        ofdAbrirImagen = New OpenFileDialog()
        GbInfo.SuspendLayout()
        CType(pbImagen, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvContenidos, ComponentModel.ISupportInitialize).BeginInit()
        GbAcciones.SuspendLayout()
        SuspendLayout()
        ' 
        ' GbInfo
        ' 
        GbInfo.Controls.Add(pbImagen)
        GbInfo.Controls.Add(Label7)
        GbInfo.Controls.Add(Label4)
        GbInfo.Controls.Add(Label5)
        GbInfo.Controls.Add(Label6)
        GbInfo.Controls.Add(txtDescripcion)
        GbInfo.Controls.Add(Label3)
        GbInfo.Controls.Add(Label2)
        GbInfo.Controls.Add(Label1)
        GbInfo.Controls.Add(txtDuracion)
        GbInfo.Controls.Add(txtOrigen)
        GbInfo.Controls.Add(txtTitulo)
        GbInfo.Controls.Add(cmbTipo)
        GbInfo.Controls.Add(cmbGenero)
        GbInfo.Location = New Point(12, 12)
        GbInfo.Name = "GbInfo"
        GbInfo.Size = New Size(551, 294)
        GbInfo.TabIndex = 0
        GbInfo.TabStop = False
        GbInfo.Text = "Información"
        ' 
        ' pbImagen
        ' 
        pbImagen.Location = New Point(35, 170)
        pbImagen.Name = "pbImagen"
        pbImagen.Size = New Size(193, 100)
        pbImagen.SizeMode = PictureBoxSizeMode.StretchImage
        pbImagen.TabIndex = 15
        pbImagen.TabStop = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(326, 85)
        Label7.Name = "Label7"
        Label7.Size = New Size(48, 15)
        Label7.TabIndex = 13
        Label7.Text = "Género:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(341, 41)
        Label4.Name = "Label4"
        Label4.Size = New Size(33, 15)
        Label4.TabIndex = 12
        Label4.Text = "Tipo:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(305, 134)
        Label5.Name = "Label5"
        Label5.Size = New Size(72, 15)
        Label5.TabIndex = 11
        Label5.Text = "Descripción:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(200, 139)
        Label6.Name = "Label6"
        Label6.Size = New Size(28, 15)
        Label6.TabIndex = 10
        Label6.Text = "min"
        ' 
        ' txtDescripcion
        ' 
        txtDescripcion.Location = New Point(380, 126)
        txtDescripcion.Name = "txtDescripcion"
        txtDescripcion.Size = New Size(113, 23)
        txtDescripcion.TabIndex = 9
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(35, 136)
        Label3.Name = "Label3"
        Label3.Size = New Size(58, 15)
        Label3.TabIndex = 8
        Label3.Text = "Duración:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(35, 85)
        Label2.Name = "Label2"
        Label2.Size = New Size(46, 15)
        Label2.TabIndex = 7
        Label2.Text = "Origen:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(35, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(40, 15)
        Label1.TabIndex = 6
        Label1.Text = "Titulo:"
        ' 
        ' txtDuracion
        ' 
        txtDuracion.Location = New Point(94, 131)
        txtDuracion.Name = "txtDuracion"
        txtDuracion.Size = New Size(100, 23)
        txtDuracion.TabIndex = 5
        ' 
        ' txtOrigen
        ' 
        txtOrigen.Location = New Point(94, 77)
        txtOrigen.Name = "txtOrigen"
        txtOrigen.Size = New Size(100, 23)
        txtOrigen.TabIndex = 4
        ' 
        ' txtTitulo
        ' 
        txtTitulo.Location = New Point(94, 33)
        txtTitulo.Name = "txtTitulo"
        txtTitulo.Size = New Size(100, 23)
        txtTitulo.TabIndex = 3
        ' 
        ' cmbTipo
        ' 
        cmbTipo.FormattingEnabled = True
        cmbTipo.Items.AddRange(New Object() {"Película", "Serie", "Documental"})
        cmbTipo.Location = New Point(380, 33)
        cmbTipo.Name = "cmbTipo"
        cmbTipo.Size = New Size(100, 23)
        cmbTipo.TabIndex = 1
        ' 
        ' cmbGenero
        ' 
        cmbGenero.FormattingEnabled = True
        cmbGenero.Items.AddRange(New Object() {"Comedia", "Drama", "Terror", "Historia", "Ciencia Ficción"})
        cmbGenero.Location = New Point(380, 77)
        cmbGenero.Name = "cmbGenero"
        cmbGenero.Size = New Size(100, 23)
        cmbGenero.TabIndex = 2
        ' 
        ' dgvContenidos
        ' 
        dgvContenidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvContenidos.Columns.AddRange(New DataGridViewColumn() {colId, colTitulo, colTipo, colGenero, colOrigen, colDuracion, colDescripcion})
        dgvContenidos.Location = New Point(35, 312)
        dgvContenidos.Name = "dgvContenidos"
        dgvContenidos.Size = New Size(742, 168)
        dgvContenidos.TabIndex = 1
        ' 
        ' colId
        ' 
        colId.HeaderText = "ID"
        colId.Name = "colId"
        ' 
        ' colTitulo
        ' 
        colTitulo.HeaderText = "Titulo"
        colTitulo.Name = "colTitulo"
        ' 
        ' colTipo
        ' 
        colTipo.HeaderText = "Tipo"
        colTipo.Name = "colTipo"
        ' 
        ' colGenero
        ' 
        colGenero.HeaderText = "Género"
        colGenero.Name = "colGenero"
        ' 
        ' colOrigen
        ' 
        colOrigen.HeaderText = "Origen"
        colOrigen.Name = "colOrigen"
        ' 
        ' colDuracion
        ' 
        colDuracion.HeaderText = "Duración"
        colDuracion.Name = "colDuracion"
        ' 
        ' colDescripcion
        ' 
        colDescripcion.HeaderText = "Descripción"
        colDescripcion.Name = "colDescripcion"
        ' 
        ' GbAcciones
        ' 
        GbAcciones.Controls.Add(btnCargarImagen)
        GbAcciones.Controls.Add(btnSalir)
        GbAcciones.Controls.Add(btnEstadisticas)
        GbAcciones.Controls.Add(btnLimpiar)
        GbAcciones.Controls.Add(btnGuardar)
        GbAcciones.Controls.Add(btnEliminar)
        GbAcciones.Location = New Point(569, 12)
        GbAcciones.Name = "GbAcciones"
        GbAcciones.Size = New Size(208, 294)
        GbAcciones.TabIndex = 0
        GbAcciones.TabStop = False
        GbAcciones.Text = "Acciones"
        ' 
        ' btnCargarImagen
        ' 
        btnCargarImagen.Location = New Point(17, 33)
        btnCargarImagen.Name = "btnCargarImagen"
        btnCargarImagen.Size = New Size(75, 43)
        btnCargarImagen.TabIndex = 6
        btnCargarImagen.Text = "Cargar " & vbCrLf & "imagen"
        btnCargarImagen.UseVisualStyleBackColor = True
        ' 
        ' btnSalir
        ' 
        btnSalir.Location = New Point(116, 170)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(75, 43)
        btnSalir.TabIndex = 5
        btnSalir.Text = "Salir"
        btnSalir.UseVisualStyleBackColor = True
        ' 
        ' btnEstadisticas
        ' 
        btnEstadisticas.Location = New Point(17, 170)
        btnEstadisticas.Name = "btnEstadisticas"
        btnEstadisticas.Size = New Size(75, 43)
        btnEstadisticas.TabIndex = 4
        btnEstadisticas.Text = "Estadísticas"
        btnEstadisticas.UseVisualStyleBackColor = True
        ' 
        ' btnLimpiar
        ' 
        btnLimpiar.Location = New Point(17, 106)
        btnLimpiar.Name = "btnLimpiar"
        btnLimpiar.Size = New Size(75, 43)
        btnLimpiar.TabIndex = 3
        btnLimpiar.Text = "Limpiar"
        btnLimpiar.UseVisualStyleBackColor = True
        ' 
        ' btnGuardar
        ' 
        btnGuardar.Location = New Point(116, 33)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(75, 43)
        btnGuardar.TabIndex = 1
        btnGuardar.Text = "Guardar"
        btnGuardar.UseVisualStyleBackColor = True
        ' 
        ' btnEliminar
        ' 
        btnEliminar.Location = New Point(116, 106)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(75, 43)
        btnEliminar.TabIndex = 2
        btnEliminar.Text = "Eliminar"
        btnEliminar.UseVisualStyleBackColor = True
        ' 
        ' lblFecha
        ' 
        lblFecha.AutoSize = True
        lblFecha.Location = New Point(35, 465)
        lblFecha.Name = "lblFecha"
        lblFecha.Size = New Size(0, 15)
        lblFecha.TabIndex = 14
        ' 
        ' ofdAbrirImagen
        ' 
        ofdAbrirImagen.FileName = "OpenFileDialog1"
        ' 
        ' frmPrincipal
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(789, 492)
        Controls.Add(lblFecha)
        Controls.Add(dgvContenidos)
        Controls.Add(GbAcciones)
        Controls.Add(GbInfo)
        Name = "frmPrincipal"
        Text = "Cloud Nueva Esparta"
        GbInfo.ResumeLayout(False)
        GbInfo.PerformLayout()
        CType(pbImagen, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvContenidos, ComponentModel.ISupportInitialize).EndInit()
        GbAcciones.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GbInfo As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtDuracion As TextBox
    Friend WithEvents txtOrigen As TextBox
    Friend WithEvents txtTitulo As TextBox
    Friend WithEvents cmbTipo As ComboBox
    Friend WithEvents cmbGenero As ComboBox
    Friend WithEvents GbAcciones As GroupBox
    Friend WithEvents txtDescripcion As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents btnCargarImagen As Button
    Friend WithEvents btnSalir As Button
    Friend WithEvents btnEstadisticas As Button
    Friend WithEvents btnLimpiar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents dgvContenidos As DataGridView
    Friend WithEvents lblFecha As Label
    Friend WithEvents pbImagen As PictureBox
    Friend WithEvents ofdAbrirImagen As OpenFileDialog
    Friend WithEvents colId As DataGridViewTextBoxColumn
    Friend WithEvents colTitulo As DataGridViewTextBoxColumn
    Friend WithEvents colTipo As DataGridViewTextBoxColumn
    Friend WithEvents colGenero As DataGridViewTextBoxColumn
    Friend WithEvents colOrigen As DataGridViewTextBoxColumn
    Friend WithEvents colDuracion As DataGridViewTextBoxColumn
    Friend WithEvents colDescripcion As DataGridViewTextBoxColumn

End Class
