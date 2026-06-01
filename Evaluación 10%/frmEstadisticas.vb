Public Class frmEstadisticas
    Private Sub frmEstadisticas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Estadísticas - Cloud Nueva Esparta"
        CalcularEstadisticas()
    End Sub

    Private Sub CalcularEstadisticas()
        Dim totalGeneral As Integer = 0
        Dim minTotales As Integer = 0

        Dim totalPeliculas As Integer = 0
        Dim minPeliculas As Integer = 0

        Dim totalSeries As Integer = 0
        Dim minSeries As Integer = 0

        Dim totalDocumentales As Integer = 0
        Dim minDocumentales As Integer = 0

        For i As Integer = 0 To TotalRegistros - 1
            ' Solo contar si no ha sido eliminado lógicamente
            If ArregloContenidos(i).Activo = True Then
                totalGeneral += 1
                minTotales += ArregloContenidos(i).Duracion

                ' Uso de Switch Case (Select Case en VB.NET)
                Select Case ArregloContenidos(i).Tipo
                    Case "Película"
                        totalPeliculas += 1
                        minPeliculas += ArregloContenidos(i).Duracion
                    Case "Serie"
                        totalSeries += 1
                        minSeries += ArregloContenidos(i).Duracion
                    Case "Documental"
                        totalDocumentales += 1
                        minDocumentales += ArregloContenidos(i).Duracion
                End Select
            End If
        Next

        ' Armar el string para mostrar en el Label
        Dim reporte As String = "ESTADÍSTICAS GLOBALES" & vbCrLf & vbCrLf
        reporte &= "Total de Contenidos Activos: " & totalGeneral & vbCrLf
        reporte &= "Total de Minutos (Plataforma): " & minTotales & " min" & vbCrLf & vbCrLf

        reporte &= "POR TIPO DE CONTENIDO:" & vbCrLf
        reporte &= "- Películas: " & totalPeliculas & " (" & minPeliculas & " min totales)" & vbCrLf
        reporte &= "- Series: " & totalSeries & " (" & minSeries & " min totales)" & vbCrLf
        reporte &= "- Documentales: " & totalDocumentales & " (" & minDocumentales & " min totales)"

        lblResultados.Text = reporte
    End Sub
End Class