<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        lblTotal = New Label()
        txtTotal = New TextBox()
        lblTipoDeCliente = New Label()
        lblPrimeraCompra = New Label()
        cmbTipoCliente = New ComboBox()
        btnCalcular = New Button()
        chkPrimeraCompra = New CheckBox()
        lblMontoDescuento = New Label()
        lblPrecioFinal = New Label()
        lblTitle = New Label()
        btnLimpiar = New Button()
        SuspendLayout()
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(54, 83)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(32, 15)
        lblTotal.TabIndex = 0
        lblTotal.Text = "Total"
        ' 
        ' txtTotal
        ' 
        txtTotal.Location = New Point(54, 101)
        txtTotal.Name = "txtTotal"
        txtTotal.Size = New Size(83, 23)
        txtTotal.TabIndex = 1
        ' 
        ' lblTipoDeCliente
        ' 
        lblTipoDeCliente.AutoSize = True
        lblTipoDeCliente.Location = New Point(191, 83)
        lblTipoDeCliente.Name = "lblTipoDeCliente"
        lblTipoDeCliente.Size = New Size(84, 15)
        lblTipoDeCliente.TabIndex = 2
        lblTipoDeCliente.Text = "Tipo de cliente"
        ' 
        ' lblPrimeraCompra
        ' 
        lblPrimeraCompra.AutoSize = True
        lblPrimeraCompra.Location = New Point(383, 83)
        lblPrimeraCompra.Name = "lblPrimeraCompra"
        lblPrimeraCompra.Size = New Size(126, 15)
        lblPrimeraCompra.TabIndex = 5
        lblPrimeraCompra.Text = "Es su primera compra?"
        ' 
        ' cmbTipoCliente
        ' 
        cmbTipoCliente.FormattingEnabled = True
        cmbTipoCliente.Location = New Point(191, 101)
        cmbTipoCliente.Name = "cmbTipoCliente"
        cmbTipoCliente.Size = New Size(121, 23)
        cmbTipoCliente.TabIndex = 6
        ' 
        ' btnCalcular
        ' 
        btnCalcular.Location = New Point(154, 221)
        btnCalcular.Name = "btnCalcular"
        btnCalcular.Size = New Size(87, 34)
        btnCalcular.TabIndex = 7
        btnCalcular.Text = "Calcular"
        btnCalcular.UseVisualStyleBackColor = True
        ' 
        ' chkPrimeraCompra
        ' 
        chkPrimeraCompra.AutoSize = True
        chkPrimeraCompra.Location = New Point(383, 103)
        chkPrimeraCompra.Name = "chkPrimeraCompra"
        chkPrimeraCompra.Size = New Size(35, 19)
        chkPrimeraCompra.TabIndex = 8
        chkPrimeraCompra.Text = "Sí"
        chkPrimeraCompra.UseVisualStyleBackColor = True
        ' 
        ' lblMontoDescuento
        ' 
        lblMontoDescuento.AutoSize = True
        lblMontoDescuento.Location = New Point(174, 329)
        lblMontoDescuento.Name = "lblMontoDescuento"
        lblMontoDescuento.Size = New Size(101, 15)
        lblMontoDescuento.TabIndex = 9
        lblMontoDescuento.Text = "Monto descuento"
        ' 
        ' lblPrecioFinal
        ' 
        lblPrecioFinal.AutoSize = True
        lblPrecioFinal.Location = New Point(175, 360)
        lblPrecioFinal.Name = "lblPrecioFinal"
        lblPrecioFinal.Size = New Size(66, 15)
        lblPrecioFinal.TabIndex = 10
        lblPrecioFinal.Text = "Precio final"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(284, 27)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(68, 15)
        lblTitle.TabIndex = 11
        lblTitle.Text = "Descuentos"
        ' 
        ' btnLimpiar
        ' 
        btnLimpiar.Location = New Point(284, 221)
        btnLimpiar.Name = "btnLimpiar"
        btnLimpiar.Size = New Size(78, 34)
        btnLimpiar.TabIndex = 12
        btnLimpiar.Text = "Limpiar"
        btnLimpiar.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(564, 450)
        Controls.Add(btnLimpiar)
        Controls.Add(lblTitle)
        Controls.Add(lblPrecioFinal)
        Controls.Add(lblMontoDescuento)
        Controls.Add(chkPrimeraCompra)
        Controls.Add(btnCalcular)
        Controls.Add(cmbTipoCliente)
        Controls.Add(lblPrimeraCompra)
        Controls.Add(lblTipoDeCliente)
        Controls.Add(txtTotal)
        Controls.Add(lblTotal)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTotal As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents lblTipoDeCliente As Label
    Friend WithEvents lblPrimeraCompra As Label
    Friend WithEvents cmbTipoCliente As ComboBox
    Friend WithEvents btnCalcular As Button
    Friend WithEvents chkPrimeraCompra As CheckBox
    Friend WithEvents lblMontoDescuento As Label
    Friend WithEvents lblPrecioFinal As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents btnLimpiar As Button

End Class
