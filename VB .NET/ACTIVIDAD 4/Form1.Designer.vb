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
        components = New ComponentModel.Container()
        txtCodigo = New TextBox()
        txtDescripcion = New TextBox()
        txtCantidad = New TextBox()
        txtPrecio = New TextBox()
        btnAgregar = New Button()
        btnModificar = New Button()
        btnEliminar = New Button()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        dgvProductos = New DataGridView()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        CType(dgvProductos, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtCodigo
        ' 
        txtCodigo.Location = New Point(22, 113)
        txtCodigo.Name = "txtCodigo"
        txtCodigo.Size = New Size(93, 23)
        txtCodigo.TabIndex = 0
        ' 
        ' txtDescripcion
        ' 
        txtDescripcion.Location = New Point(156, 113)
        txtDescripcion.Name = "txtDescripcion"
        txtDescripcion.Size = New Size(93, 23)
        txtDescripcion.TabIndex = 1
        ' 
        ' txtCantidad
        ' 
        txtCantidad.Location = New Point(299, 113)
        txtCantidad.Name = "txtCantidad"
        txtCantidad.Size = New Size(93, 23)
        txtCantidad.TabIndex = 2
        ' 
        ' txtPrecio
        ' 
        txtPrecio.Location = New Point(447, 113)
        txtPrecio.Name = "txtPrecio"
        txtPrecio.Size = New Size(110, 23)
        txtPrecio.TabIndex = 3
        ' 
        ' btnAgregar
        ' 
        btnAgregar.FlatStyle = FlatStyle.Popup
        btnAgregar.Location = New Point(22, 365)
        btnAgregar.Name = "btnAgregar"
        btnAgregar.Size = New Size(103, 29)
        btnAgregar.TabIndex = 4
        btnAgregar.Text = "&Agregar"
        btnAgregar.UseVisualStyleBackColor = True
        ' 
        ' btnModificar
        ' 
        btnModificar.Location = New Point(233, 365)
        btnModificar.Name = "btnModificar"
        btnModificar.Size = New Size(96, 29)
        btnModificar.TabIndex = 5
        btnModificar.Text = "&Modificar"
        btnModificar.UseVisualStyleBackColor = True
        ' 
        ' btnEliminar
        ' 
        btnEliminar.Location = New Point(441, 361)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(116, 33)
        btnEliminar.TabIndex = 6
        btnEliminar.Text = "&Eliminar"
        btnEliminar.UseVisualStyleBackColor = True
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' dgvProductos
        ' 
        dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvProductos.Location = New Point(22, 142)
        dgvProductos.Name = "dgvProductos"
        dgvProductos.Size = New Size(535, 101)
        dgvProductos.TabIndex = 8
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(22, 95)
        Label1.Name = "Label1"
        Label1.Size = New Size(46, 15)
        Label1.TabIndex = 9
        Label1.Text = "Código"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(299, 95)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 15)
        Label2.TabIndex = 10
        Label2.Text = "Cantidad"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(447, 95)
        Label3.Name = "Label3"
        Label3.Size = New Size(40, 15)
        Label3.TabIndex = 11
        Label3.Text = "Precio"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(156, 95)
        Label4.Name = "Label4"
        Label4.Size = New Size(56, 15)
        Label4.TabIndex = 12
        Label4.Text = "Producto"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 24F)
        Label5.Location = New Point(204, 24)
        Label5.Name = "Label5"
        Label5.Size = New Size(144, 45)
        Label5.TabIndex = 13
        Label5.Text = "Invetario"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(589, 450)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(dgvProductos)
        Controls.Add(btnEliminar)
        Controls.Add(btnModificar)
        Controls.Add(btnAgregar)
        Controls.Add(txtPrecio)
        Controls.Add(txtCantidad)
        Controls.Add(txtDescripcion)
        Controls.Add(txtCodigo)
        Name = "Form1"
        Text = "Form1"
        CType(dgvProductos, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtCodigo As TextBox
    Friend WithEvents txtDescripcion As TextBox
    Friend WithEvents txtCantidad As TextBox
    Friend WithEvents txtPrecio As TextBox
    Friend WithEvents btnAgregar As Button
    Friend WithEvents btnModificar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents dgvProductos As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label

End Class
