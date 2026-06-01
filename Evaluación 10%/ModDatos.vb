Module ModDatos
    ' Estructura para almacenar los datos
    Public Structure Contenido
        Public Id As Integer
        Public Titulo As String
        Public Tipo As String
        Public Genero As String
        Public PaisOrigen As String
        Public Duracion As Integer
        Public Descripcion As String
        Public RutaImagen As String
        Public Activo As Boolean ' TRUE = Visible, FALSE = Eliminado Lógico
    End Structure

    ' Arreglo para almacenar hasta 100 películas/series
    Public ArregloContenidos(99) As Contenido
    Public TotalRegistros As Integer = 0

End Module

