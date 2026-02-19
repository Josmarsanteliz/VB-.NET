Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Añadimos las opciones al ComboBox
        cmbTipoCliente.Items.Add("VIP")
        cmbTipoCliente.Items.Add("Regular")

        ' Esto hace que la primera opción ("VIP") aparezca seleccionada por defecto
        cmbTipoCliente.SelectedIndex = 0
    End Sub
    Private Sub chkPrimeraCompra_CheckedChanged(sender As Object, e As EventArgs) Handles chkPrimeraCompra.CheckedChanged
        btnCalcular_Click(sender, e)
    End Sub
    Private Sub btnCalcular_Click(sender As Object, e As EventArgs) Handles btnCalcular.Click
        ' 1. Declaración de variables
        Dim totalCompra As Double = 0
        Dim porcentajeDescuento As Double = 0
        Dim montoDescuento As Double = 0
        Dim precioFinal As Double = 0

        ' 2. Manejo de Errores (Validación de entrada)
        ' Usamos TryParse para evitar que el programa se cierre si el usuario escribe letras
        If Not Double.TryParse(txtTotal.Text, totalCompra) OrElse totalCompra < 0 Then
            MessageBox.Show("Por favor, ingrese un monto total válido y positivo.", "Error de datos")
            Exit Sub
        End If

        ' 3. Lógica de Descuentos 
        ' Importante: Usamos If...ElseIf para que solo se aplique UN descuento (el primero que cumpla)

        If totalCompra >= 1000 AndAlso cmbTipoCliente.Text = "VIP" Then
            ' Regla 1: VIP con $1000 o más
            porcentajeDescuento = 0.2
        ElseIf totalCompra >= 500 AndAlso totalCompra < 1000 AndAlso cmbTipoCliente.Text = "Regular" Then
            ' Regla 2: Regular entre $500 y $1000
            porcentajeDescuento = 0.15
        ElseIf totalCompra >= 300 AndAlso chkPrimeraCompra.Checked = True Then
            ' Regla 3: Cualquier cliente, primera compra >= $300
            porcentajeDescuento = 0.1
        Else
            ' Si no cumple ninguna, el descuento se queda en 0
            porcentajeDescuento = 0
        End If

        ' 4. Cálculos Matemáticos
        montoDescuento = totalCompra * porcentajeDescuento
        precioFinal = totalCompra - montoDescuento

        ' 5. Formateado de Salida (Dos decimales)
        ' "N2" aplica formato de número con 2 decimales
        lblMontoDescuento.Text = montoDescuento.ToString("N2")
        lblPrecioFinal.Text = precioFinal.ToString("N2")

    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        ' 1. Limpiamos la caja de texto del total
        txtTotal.Clear()

        ' 2. Regresamos el ComboBox a la primera opción (VIP)
        If cmbTipoCliente.Items.Count > 0 Then
            cmbTipoCliente.SelectedIndex = 0
        End If

        ' 3. Desmarcamos el CheckBox de primera compra
        chkPrimeraCompra.Checked = False

        ' 4. Reiniciamos las etiquetas de resultado para que no queden valores viejos
        lblMontoDescuento.Text = "0.00"
        lblPrecioFinal.Text = "0.00"

        ' 5. EL TOQUE PRO: El método Focus()
        ' Hace que el cursor aparezca parpadeando de nuevo en el Total, 
        ' listo para que el usuario escriba sin tener que usar el mouse.
        txtTotal.Focus()
    End Sub


End Class
