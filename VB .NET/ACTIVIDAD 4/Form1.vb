


Public Class Form1
    ' 1. Declaración de la lista de productos (Aquí se almacenan los datos)
    Private listaProductos As New List(Of Producto)()

    ' 2. Función para limpiar los campos de texto
    Private Sub LimpiarCampos()
        txtCodigo.Clear()
        txtDescripcion.Clear()
        txtCantidad.Clear()
        txtPrecio.Clear()
        txtCodigo.Enabled = True ' Aseguramos que el campo Código esté habilitado
        txtCodigo.Focus()
    End Sub

    ' 3. Función para actualizar la tabla (DataGrid)
    Private Sub ActualizarDataGridView()
        ' Esto refresca el DataGridView (dgvProductos) con los datos de la lista
        dgvProductos.DataSource = Nothing
        dgvProductos.DataSource = listaProductos
    End Sub

    ' 4. Evento que se ejecuta al cargar el formulario
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Agregamos datos de ejemplo y cargamos la tabla
        listaProductos.Add(New Producto() With {.Codigo = "P001", .Descripcion = "Monitor 27''", .Cantidad = 5, .Precio = 199.99D})
        ActualizarDataGridView()
    End Sub



    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click ' Cambia 'btnAgregar' al nombre de tu botón
        Try
            ' Validación de campos (simple)
            If String.IsNullOrWhiteSpace(txtCodigo.Text) Then
                MessageBox.Show("El código es obligatorio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            '  Creamos un nuevo objeto Producto
            Dim nuevoProducto As New Producto()

            '  Asignamos valores desde los TextBoxes (Conversión de tipos)
            nuevoProducto.Codigo = txtCodigo.Text.Trim()
            nuevoProducto.Descripcion = txtDescripcion.Text.Trim()
            nuevoProducto.Cantidad = CInt(txtCantidad.Text) ' Convierte Texto a Número Entero (Integer)
            nuevoProducto.Precio = CDec(txtPrecio.Text)      ' Convierte Texto a Número Decimal (Decimal)

            '  Lo añadimos a la lista
            listaProductos.Add(nuevoProducto)

            '  Actualizamos la tabla para mostrar el nuevo producto
            ActualizarDataGridView()

            '  Limpiamos los campos
            LimpiarCampos()

        Catch ex As Exception
            MessageBox.Show($"Error al guardar. Asegúrate que Cantidad y Precio sean números válidos. Error: {ex.Message}", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click ' Cambia 'btnEliminar' si tu botón se llama diferente

        ' 1. Verificar si hay al menos una fila seleccionada en el DataGridView
        If dgvProductos.SelectedRows.Count > 0 Then

            ' Obtener el índice (número de fila) de la fila seleccionada en la tabla.
            Dim indiceSeleccionado As Integer = dgvProductos.SelectedRows(0).Index

            ' 2. Mostrar una confirmación antes de eliminar permanentemente
            Dim descripcionProducto As String = listaProductos(indiceSeleccionado).Descripcion

            Dim respuesta = MessageBox.Show(
            $"¿Está seguro de eliminar el producto: {descripcionProducto}?",
            "Confirmar Eliminación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

            If respuesta = DialogResult.Yes Then
                ' 3. Eliminar el producto de la lista
                listaProductos.RemoveAt(indiceSeleccionado)

                ' 4. Refrescar el DataGridView para que el cambio se vea
                ActualizarDataGridView()

                ' 5. Limpiar los campos de texto
                LimpiarCampos()

                MessageBox.Show("Producto eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Else
            MessageBox.Show("Por favor, selecciona una fila completa para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub dgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductos.CellClick

        ' e.RowIndex > -1 asegura que el clic fue en una fila de datos y no en el encabezado
        If e.RowIndex > -1 AndAlso e.RowIndex < listaProductos.Count Then

            ' 1. Obtener el producto de la lista que corresponde a la fila seleccionada
            Dim indiceSeleccionado As Integer = e.RowIndex
            Dim productoSeleccionado As Producto = listaProductos(indiceSeleccionado)

            ' 2. Mostrar los datos del producto en los TextBoxes
            txtCodigo.Text = productoSeleccionado.Codigo
            txtDescripcion.Text = productoSeleccionado.Descripcion
            txtCantidad.Text = productoSeleccionado.Cantidad.ToString()
            txtPrecio.Text = productoSeleccionado.Precio.ToString()

            ' 3. Deshabilitar el TextBox de Código: 
            '    Esto es crucial. El código es la 'llave' y no debe modificarse mientras estamos editando, 
            '    sino podríamos perder la referencia al producto original.
            txtCodigo.Enabled = False

        End If
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click ' Cambia 'btnModificar' si tu botón se llama diferente

        If txtCodigo.Enabled = True Then
            MessageBox.Show("Primero selecciona un producto de la tabla para modificarlo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' 1. Buscar el producto en la lista por su Código (que está en txtCodigo)
            '    La función .Find busca el primer elemento que cumpla con la condición.
            Dim codigoBuscado As String = txtCodigo.Text
            Dim productoAModificar As Producto = listaProductos.Find(Function(p) p.Codigo = codigoBuscado)

            If productoAModificar IsNot Nothing Then

                ' 2. Actualizar las propiedades del objeto encontrado con los nuevos datos
                productoAModificar.Descripcion = txtDescripcion.Text.Trim()
                productoAModificar.Cantidad = CInt(txtCantidad.Text)
                productoAModificar.Precio = CDec(txtPrecio.Text)

                ' 3. Refrescar la tabla para mostrar el cambio
                ActualizarDataGridView()

                ' 4. Limpiar campos y habilitar el código
                LimpiarCampos()
                txtCodigo.Enabled = True

                MessageBox.Show("Producto modificado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Else
                MessageBox.Show("Error: No se encontró el producto con ese código.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error al modificar. Asegúrate que Cantidad y Precio sean números válidos. Error: {ex.Message}", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtCodigo_TextChanged(sender As Object, e As EventArgs) Handles txtCodigo.TextChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub




End Class
