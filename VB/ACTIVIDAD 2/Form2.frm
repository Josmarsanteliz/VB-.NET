VERSION 5.00
Begin VB.Form FormEmpleados 
   Caption         =   "Imp. Renta(10%)"
   ClientHeight    =   7125
   ClientLeft      =   120
   ClientTop       =   465
   ClientWidth     =   9390
   LinkTopic       =   "Form1"
   ScaleHeight     =   7125
   ScaleWidth      =   9390
   StartUpPosition =   3  'Windows Default
   Begin VB.ComboBox cboCargo 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   315
      Left            =   1440
      TabIndex        =   29
      Text            =   "cboCargo"
      Top             =   1920
      Width           =   1815
   End
   Begin VB.TextBox edNeto 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   6240
      TabIndex        =   28
      Text            =   "edNeto"
      Top             =   4440
      Width           =   2055
   End
   Begin VB.TextBox Text5 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   285
      Left            =   6240
      TabIndex        =   26
      Text            =   "edRenta"
      Top             =   4080
      Width           =   2055
   End
   Begin VB.TextBox Text4 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   6240
      TabIndex        =   24
      Text            =   "edFonavi"
      Top             =   3480
      Width           =   2055
   End
   Begin VB.TextBox Text3 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   6240
      TabIndex        =   22
      Text            =   "EdHonorarios"
      Top             =   3000
      Width           =   2055
   End
   Begin VB.TextBox edBonificacion 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   6240
      TabIndex        =   20
      Text            =   "edBonificacion"
      Top             =   2520
      Width           =   2055
   End
   Begin VB.TextBox textSueldo 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   285
      Left            =   1440
      TabIndex        =   19
      Text            =   "edSueldo"
      Top             =   2400
      Width           =   1575
   End
   Begin VB.Frame Frame2 
      Caption         =   "Aportaciones"
      Height          =   1095
      Left            =   6360
      TabIndex        =   13
      Top             =   720
      Width           =   2535
      Begin VB.CheckBox chk10 
         Caption         =   "Imp. Renta (10%)"
         BeginProperty Font 
            Name            =   "MS Sans Serif"
            Size            =   8.25
            Charset         =   0
            Weight          =   700
            Underline       =   0   'False
            Italic          =   0   'False
            Strikethrough   =   0   'False
         EndProperty
         Height          =   255
         Left            =   240
         TabIndex        =   15
         Top             =   600
         Width           =   1815
      End
      Begin VB.CheckBox chk7 
         Caption         =   "Fonavi(7%)"
         BeginProperty Font 
            Name            =   "MS Sans Serif"
            Size            =   8.25
            Charset         =   0
            Weight          =   700
            Underline       =   0   'False
            Italic          =   0   'False
            Strikethrough   =   0   'False
         EndProperty
         Height          =   255
         Left            =   240
         TabIndex        =   14
         Top             =   240
         Width           =   1575
      End
   End
   Begin VB.Frame Frame1 
      Caption         =   "Categorías :"
      Height          =   1095
      Left            =   4320
      TabIndex        =   9
      Top             =   720
      Width           =   1935
      Begin VB.OptionButton opt3 
         Caption         =   "A3"
         BeginProperty Font 
            Name            =   "MS Sans Serif"
            Size            =   8.25
            Charset         =   0
            Weight          =   700
            Underline       =   0   'False
            Italic          =   0   'False
            Strikethrough   =   0   'False
         EndProperty
         Height          =   255
         Left            =   120
         TabIndex        =   12
         Top             =   720
         Width           =   855
      End
      Begin VB.OptionButton opt2 
         Caption         =   "A2"
         BeginProperty Font 
            Name            =   "MS Sans Serif"
            Size            =   8.25
            Charset         =   0
            Weight          =   700
            Underline       =   0   'False
            Italic          =   0   'False
            Strikethrough   =   0   'False
         EndProperty
         Height          =   255
         Left            =   120
         TabIndex        =   11
         Top             =   480
         Width           =   1215
      End
      Begin VB.OptionButton opt1 
         Caption         =   "A1"
         BeginProperty Font 
            Name            =   "MS Sans Serif"
            Size            =   8.25
            Charset         =   0
            Weight          =   700
            Underline       =   0   'False
            Italic          =   0   'False
            Strikethrough   =   0   'False
         EndProperty
         Height          =   255
         Left            =   120
         TabIndex        =   10
         Top             =   240
         Width           =   1575
      End
   End
   Begin VB.TextBox Ednombre 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   285
      Left            =   1440
      TabIndex        =   7
      Text            =   "EdNombre"
      Top             =   1320
      Width           =   1575
   End
   Begin VB.TextBox EdApellido 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   285
      Left            =   1440
      TabIndex        =   5
      Text            =   "EdApellido"
      Top             =   960
      Width           =   1575
   End
   Begin VB.TextBox Edcodigo 
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   285
      Left            =   1440
      TabIndex        =   4
      Text            =   "Edcodigo"
      Top             =   600
      Width           =   1575
   End
   Begin VB.CommandButton Command3 
      Caption         =   "Salir"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   615
      Left            =   5520
      Picture         =   "Form2.frx":0000
      Style           =   1  'Graphical
      TabIndex        =   3
      Top             =   5640
      Width           =   1695
   End
   Begin VB.CommandButton Command2 
      Caption         =   "Nuevo"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   615
      Left            =   3600
      Picture         =   "Form2.frx":014F
      Style           =   1  'Graphical
      TabIndex        =   2
      Top             =   5640
      Width           =   1695
   End
   Begin VB.CommandButton Command1 
      Caption         =   "Calcular"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   615
      Left            =   1560
      Picture         =   "Form2.frx":032D
      Style           =   1  'Graphical
      TabIndex        =   0
      Top             =   5640
      Width           =   1695
   End
   Begin VB.Label Label6 
      Caption         =   "Codigo"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Left            =   360
      TabIndex        =   30
      Top             =   600
      Width           =   855
   End
   Begin VB.Label Label9 
      Caption         =   "Total neto"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   3600
      TabIndex        =   27
      Top             =   4440
      Width           =   2535
   End
   Begin VB.Label Label8 
      Caption         =   "Retención Imp. a la renta 10%"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   3600
      TabIndex        =   25
      Top             =   3960
      Width           =   2535
   End
   Begin VB.Label Label7 
      Caption         =   "Retención Fonavi 7%"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Left            =   3720
      TabIndex        =   23
      Top             =   3480
      Width           =   2415
   End
   Begin VB.Label Label5 
      Caption         =   "Total Honorarios"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   375
      Left            =   3720
      TabIndex        =   21
      Top             =   3000
      Width           =   2295
   End
   Begin VB.Label Label4 
      Caption         =   "Sueldo :"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Left            =   360
      TabIndex        =   18
      Top             =   2520
      Width           =   855
   End
   Begin VB.Label Label3 
      Caption         =   "Bonificación según categoría :"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Left            =   3720
      TabIndex        =   17
      Top             =   2640
      Width           =   2295
   End
   Begin VB.Label Label2 
      Alignment       =   2  'Center
      Caption         =   "DATOS DEL EMPLEADO"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   18
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      ForeColor       =   &H80000017&
      Height          =   495
      Left            =   2280
      TabIndex        =   16
      Top             =   120
      Width           =   5175
   End
   Begin VB.Label Label1 
      Caption         =   "Cargo :"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Index           =   3
      Left            =   360
      TabIndex        =   8
      Top             =   1920
      Width           =   855
   End
   Begin VB.Label Label1 
      Caption         =   "Nombres :"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Index           =   2
      Left            =   360
      TabIndex        =   6
      Top             =   1320
      Width           =   855
   End
   Begin VB.Label Label1 
      Caption         =   "Apellidos :"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   255
      Index           =   1
      Left            =   360
      TabIndex        =   1
      Top             =   960
      Width           =   855
   End
End
Attribute VB_Name = "FormEmpleados"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Dim retencion As Double
Dim sueldoFinal As Double


Private Sub CalcularSueldoFinal()
    Dim sueldoBase As Double
    Dim sueldoConPorcentaje As Double
    

    sueldoBase = Val(textSueldo.Text)
    

    ' Aplicar porcentaje adicional
    If opt1.Value = True Then
        sueldoConPorcentaje = sueldoBase * 1.1
    ElseIf opt2.Value = True Then
        sueldoConPorcentaje = sueldoBase * 1.15
    ElseIf opt3.Value = True Then
        sueldoConPorcentaje = sueldoBase * 1.2
    Else
        sueldoConPorcentaje = sueldoBase
    End If

    ' Aplicar retenciones
    retencion = 0
    If chk7.Value = 1 Then
        retencion = retencion + (sueldoConPorcentaje * 0.07)
    End If
    If chk10.Value = 1 Then
        retencion = retencion + (sueldoConPorcentaje * 0.1)
    End If
    
    
    ' Calcular sueldo final
        sueldoFinal = sueldoConPorcentaje - retencion

End Sub





Private Sub cboCargo_Click()


 ' Mostrar el sueldo según el cargo seleccionado
    Select Case cboCargo.Text
        Case "Administrador"
            textSueldo.Text = 1600
        Case "Gerente"
            textSueldo.Text = 1200
        Case "Contador"
            textSueldo.Text = 900
        Case Else
            textSueldo.Text = ""
    End Select

    CalcularSueldoFinal
    End Sub

Private Sub chk7_Click()
    CalcularSueldoFinal
End Sub

Private Sub chk10_Click()
    CalcularSueldoFinal
End Sub
    


Private Sub Command3_Click()
Unload Me
End Sub

Private Sub opt1_Click()
    CalcularSueldoFinal
End Sub

Private Sub opt2_Click()
    CalcularSueldoFinal
End Sub

Private Sub opt3_Click()
    CalcularSueldoFinal
End Sub


Private Sub Command1_Click()
    ' Recolectar datos de los cuadros de texto
    Dim nombre As String
    Dim apellido As String
    Dim codigo As String
    
    
    codigo = Edcodigo.Text
    nombre = Ednombre.Text
    apellido = EdApellido.Text
    
    ' Construir el mensaje
    Dim mensaje As String
    mensaje = "Datos del empleado: " & nombre & " " & apellido & " - Código: " & codigo & vbCrLf & _
              "Sueldo final con retenciones: " & Format(sueldoFinal, "0.00") & vbCrLf & _
              "Total de retenciones aplicadas: " & Format(retencion, "0.00")

    MsgBox mensaje, vbInformation, "Resultado"
End Sub



Private Sub Form_Load()
    'Agregar los cargos al ComboBox
    cboCargo.AddItem "Administrador"
    cboCargo.AddItem "Gerente"
    cboCargo.AddItem "Contador"
End Sub

