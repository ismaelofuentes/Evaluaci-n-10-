Public Class frmPrincipal
    Dim rutaImagenTemporal As String = ""

    Private Sub frmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Cargar fecha del sistema
        lblFecha.Text = "Fecha: " & DateTime.Now.ToString("dd/MM/yyyy")
        Me.Text = "Cloud Nueva Esparta - Control de Streaming"
        ConfigurarComboBoxes()
    End Sub

    Private Sub ConfigurarComboBoxes()
        cmbTipo.Items.Add("Película")
        cmbTipo.Items.Add("Serie")
        cmbTipo.Items.Add("Documental")
        cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList
        cmbGenero.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    ' Lógica para que Documental solo tenga género "Documental"
    Private Sub cmbTipo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipo.SelectedIndexChanged
        cmbGenero.Items.Clear()
        If cmbTipo.Text = "Documental" Then
            cmbGenero.Items.Add("Documental")
            cmbGenero.SelectedIndex = 0
            cmbGenero.Enabled = False
        Else
            cmbGenero.Items.Add("Comedia")
            cmbGenero.Items.Add("Drama")
            cmbGenero.Items.Add("Terror")
            cmbGenero.Items.Add("Historia")
            cmbGenero.Items.Add("Ciencia Ficción")
            cmbGenero.Enabled = True
        End If
    End Sub

    Private Sub btnCargarImagen_Click(sender As Object, e As EventArgs) Handles btnCargarImagen.Click
        ofdAbrirImagen.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png"
        If ofdAbrirImagen.ShowDialog() = DialogResult.OK Then
            rutaImagenTemporal = ofdAbrirImagen.FileName
            pbImagen.Image = Image.FromFile(rutaImagenTemporal)
        End If
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        ' VALIDACIONES (If Else)
        If txtTitulo.Text = "" Or cmbTipo.SelectedIndex = -1 Or cmbGenero.SelectedIndex = -1 Or txtOrigen.Text = "" Or txtDuracion.Text = "" Then
            MessageBox.Show("Por favor complete todos los campos básicos.")
            Return
        End If

        Dim min As Integer
        If Not Integer.TryParse(txtDuracion.Text, min) OrElse min <= 0 Then
            MessageBox.Show("La duración debe ser un número entero positivo.")
            Return
        End If

        If rutaImagenTemporal = "" Then
            MessageBox.Show("Por favor cargue una imagen.")
            Return
        End If

        ' Guardar en el arreglo
        If TotalRegistros < 100 Then
            ArregloContenidos(TotalRegistros).Id = TotalRegistros
            ArregloContenidos(TotalRegistros).Titulo = txtTitulo.Text
            ArregloContenidos(TotalRegistros).Tipo = cmbTipo.Text
            ArregloContenidos(TotalRegistros).Genero = cmbGenero.Text
            ArregloContenidos(TotalRegistros).PaisOrigen = txtOrigen.Text
            ArregloContenidos(TotalRegistros).Duracion = min
            ArregloContenidos(TotalRegistros).Descripcion = txtDescripcion.Text
            ArregloContenidos(TotalRegistros).RutaImagen = rutaImagenTemporal
            ArregloContenidos(TotalRegistros).Activo = True ' Marcado como activo (no eliminado)

            TotalRegistros += 1
            ActualizarGrid()
            LimpiarCampos()
            MessageBox.Show("Contenido guardado con éxito.", "Cloud Nueva Esparta")
        Else
            MessageBox.Show("No hay espacio para más registros.")
        End If
    End Sub

    Private Sub ActualizarGrid()
        dgvContenidos.Rows.Clear()
        For i As Integer = 0 To TotalRegistros - 1
            If ArregloContenidos(i).Activo = True Then
                dgvContenidos.Rows.Add(ArregloContenidos(i).Id, ArregloContenidos(i).Titulo,
                                       ArregloContenidos(i).Tipo, ArregloContenidos(i).Genero,
                                       ArregloContenidos(i).PaisOrigen, ArregloContenidos(i).Duracion,
                                       ArregloContenidos(i).Descripcion)
            End If
        Next
    End Sub

    ' Mostrar foto al hacer clic en el DataGridView
    Private Sub dgvContenidos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvContenidos.CellClick
        If e.RowIndex >= 0 Then
            Dim idSeleccionado As Integer = Convert.ToInt32(dgvContenidos.Rows(e.RowIndex).Cells(0).Value)
            If ArregloContenidos(idSeleccionado).RutaImagen <> "" Then
                pbImagen.Image = Image.FromFile(ArregloContenidos(idSeleccionado).RutaImagen)
            End If
        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If dgvContenidos.CurrentRow IsNot Nothing Then
            ' Eliminación Lógica
            Dim idSeleccionado As Integer = Convert.ToInt32(dgvContenidos.CurrentRow.Cells(0).Value)
            ArregloContenidos(idSeleccionado).Activo = False
            ActualizarGrid()
            pbImagen.Image = Nothing
            MessageBox.Show("Registro eliminado de forma lógica.")
        Else
            MessageBox.Show("Seleccione un registro para eliminar.")
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
    End Sub

    Private Sub LimpiarCampos()
        txtTitulo.Clear()
        txtOrigen.Clear()
        txtDuracion.Clear()
        txtDescripcion.Clear()
        cmbTipo.SelectedIndex = -1
        cmbGenero.Items.Clear()
        pbImagen.Image = Nothing
        rutaImagenTemporal = ""
    End Sub

    Private Sub btnEstadisticas_Click(sender As Object, e As EventArgs) Handles btnEstadisticas.Click
        frmEstadisticas.ShowDialog()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        End
    End Sub
End Class