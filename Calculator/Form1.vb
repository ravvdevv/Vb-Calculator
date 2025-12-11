Public Class Form1
    Private firstOperand As Double = 0
    Private operation As String = ""
    Private isNewNumber As Boolean = True
    Private lastButtonWasOperator As Boolean = False
    Private currentOperationButton As Button = Nothing
    Private calculationHistory As String = ""

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize the display
        txtDisplay.Text = "0"
        txtHistory.Text = ""

        ' Enable double buffering for smoother rendering
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer, True)

        ' Make buttons circular
        MakeButtonsCircular()

        ' Add click handlers for number buttons
        AddHandler btn0.Click, AddressOf NumberButton_Click
        AddHandler btn1.Click, AddressOf NumberButton_Click
        AddHandler btn2.Click, AddressOf NumberButton_Click
        AddHandler btn3.Click, AddressOf NumberButton_Click
        AddHandler btn4.Click, AddressOf NumberButton_Click
        AddHandler btn5.Click, AddressOf NumberButton_Click
        AddHandler btn6.Click, AddressOf NumberButton_Click
        AddHandler btn7.Click, AddressOf NumberButton_Click
        AddHandler btn8.Click, AddressOf NumberButton_Click
        AddHandler btn9.Click, AddressOf NumberButton_Click

        ' Add click handlers for operation buttons
        AddHandler btnAdd.Click, AddressOf OperationButton_Click
        AddHandler btnSubtract.Click, AddressOf OperationButton_Click
        AddHandler btnMultiply.Click, AddressOf OperationButton_Click
        AddHandler btnDivide.Click, AddressOf OperationButton_Click

        ' Add click handler for equals button
        AddHandler btnEquals.Click, AddressOf btnEquals_Click

        ' Add click handler for decimal button
        AddHandler btnDecimal.Click, AddressOf btnDecimal_Click

        ' Add click handler for clear button
        AddHandler btnClear.Click, AddressOf btnClear_Click

        ' Add click handler for backspace button
        AddHandler btnBackspace.Click, AddressOf btnBackspace_Click

        ' Add click handler for plus/minus button
        AddHandler btnPlusMinus.Click, AddressOf btnPlusMinus_Click

        ' Add hover effects for all buttons
        AddHoverEffects()

        ' Enable keyboard input
        Me.KeyPreview = True
        AddHandler Me.KeyPress, AddressOf Form1_KeyPress
        AddHandler Me.KeyDown, AddressOf Form1_KeyDown
    End Sub

    Private Sub MakeButtonsCircular()
        ' Create rounded rectangle regions for buttons
        Dim numberButtons = {btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9, btnDecimal}
        Dim operatorButtons = {btnAdd, btnSubtract, btnMultiply, btnDivide, btnEquals}
        Dim topButtons = {btnClear, btnPlusMinus, btnBackspace}

        ' Number and decimal buttons - circular
        For Each btn In numberButtons
            If btn Is btn0 Then
                ' 0 button is wider - use ellipse
                btn.Region = CreateRoundedRegion(btn.Width, btn.Height, 40)
            Else
                btn.Region = CreateRoundedRegion(btn.Width, btn.Height, 40)
            End If
        Next

        ' Operator buttons - circular
        For Each btn In operatorButtons
            btn.Region = CreateRoundedRegion(btn.Width, btn.Height, 40)
        Next

        ' Top row buttons - circular
        For Each btn In topButtons
            btn.Region = CreateRoundedRegion(btn.Width, btn.Height, 40)
        Next

        ' Adjust 0 button text alignment
        btn0.TextAlign = ContentAlignment.MiddleLeft
        Dim leftPadding As New Padding(25, 0, 0, 0)
        btn0.Padding = leftPadding
    End Sub

    Private Function CreateRoundedRegion(width As Integer, height As Integer, radius As Integer) As Region
        Dim path As New System.Drawing.Drawing2D.GraphicsPath()
        path.AddArc(0, 0, radius, radius, 180, 90)
        path.AddArc(width - radius, 0, radius, radius, 270, 90)
        path.AddArc(width - radius, height - radius, radius, radius, 0, 90)
        path.AddArc(0, height - radius, radius, radius, 90, 90)
        path.CloseFigure()
        Return New Region(path)
    End Function

    Private Sub AddHoverEffects()
        ' Add hover effects to all buttons
        Dim allButtons = {btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9,
                         btnAdd, btnSubtract, btnMultiply, btnDivide, btnEquals,
                         btnDecimal, btnClear, btnBackspace, btnPlusMinus}

        For Each btn In allButtons
            AddHandler btn.MouseEnter, AddressOf Button_MouseEnter
            AddHandler btn.MouseLeave, AddressOf Button_MouseLeave
            AddHandler btn.MouseDown, AddressOf Button_MouseDown
            AddHandler btn.MouseUp, AddressOf Button_MouseUp
        Next
    End Sub

    Private Sub Button_MouseEnter(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        ' Brighten button on hover
        btn.FlatAppearance.MouseOverBackColor = LightenColor(btn.BackColor, 30)
    End Sub

    Private Sub Button_MouseLeave(sender As Object, e As EventArgs)
        ' Color returns to normal automatically
    End Sub

    Private Sub Button_MouseDown(sender As Object, e As MouseEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        ' Darken button on press
        btn.FlatAppearance.MouseDownBackColor = DarkenColor(btn.BackColor, 20)
    End Sub

    Private Sub Button_MouseUp(sender As Object, e As MouseEventArgs)
        ' Color returns to normal automatically
    End Sub

    Private Function LightenColor(color As Color, amount As Integer) As Color
        Return Color.FromArgb(
            Math.Min(255, color.R + amount),
            Math.Min(255, color.G + amount),
            Math.Min(255, color.B + amount))
    End Function

    Private Function DarkenColor(color As Color, amount As Integer) As Color
        Return Color.FromArgb(
            Math.Max(0, color.R - amount),
            Math.Max(0, color.G - amount),
            Math.Max(0, color.B - amount))
    End Function

    Private Sub NumberButton_Click(sender As Object, e As EventArgs)
        Dim button As Button = DirectCast(sender, Button)

        ' Reset font when starting new number entry
        If isNewNumber Then
            txtDisplay.Font = New Font("Segoe UI Light", 48.0!, FontStyle.Regular)
        End If

        ' Maximum display length check
        If txtDisplay.Text.Replace(",", "").Replace(".", "").Replace("-", "").Length >= 9 Then Return

        If isNewNumber OrElse txtDisplay.Text = "0" Then
            txtDisplay.Text = button.Text
            isNewNumber = False
        Else
            txtDisplay.Text &= button.Text
        End If

        ' Update history display
        If calculationHistory <> "" AndAlso Not calculationHistory.EndsWith(" ") Then
            txtHistory.Text = calculationHistory
        End If

        lastButtonWasOperator = False
    End Sub

    Private Sub OperationButton_Click(sender As Object, e As EventArgs)
        Dim newButton As Button = DirectCast(sender, Button)

        If Not lastButtonWasOperator Then
            ' If there's a previous operation pending, calculate it first
            If Not isNewNumber AndAlso operation <> "" Then
                Calculate()
            End If

            ' Store the current number and operation
            firstOperand = Double.Parse(txtDisplay.Text)
            operation = newButton.Text

            ' Update calculation history
            calculationHistory = txtDisplay.Text & " " & operation & " "
            txtHistory.Text = calculationHistory

            isNewNumber = True
        Else
            ' Just update the operation if multiple operators are pressed
            operation = newButton.Text

            ' Update history with new operator
            calculationHistory = firstOperand.ToString() & " " & operation & " "
            txtHistory.Text = calculationHistory
        End If

        ' Update visual feedback for active operation - inverse colors
        If currentOperationButton IsNot Nothing Then
            ' Restore original orange color
            currentOperationButton.BackColor = Color.FromArgb(255, 159, 10)
            currentOperationButton.ForeColor = Color.White
        End If

        ' Highlight new operation button - white background, orange text
        currentOperationButton = newButton
        newButton.BackColor = Color.White
        newButton.ForeColor = Color.FromArgb(255, 159, 10)

        lastButtonWasOperator = True
    End Sub

    Private Sub btnEquals_Click(sender As Object, e As EventArgs)
        If operation <> "" Then
            ' Complete the history display
            If Not isNewNumber Then
                calculationHistory = calculationHistory & txtDisplay.Text
                txtHistory.Text = calculationHistory
            End If

            Calculate()
            operation = ""
            calculationHistory = ""
        End If

        ' Clear operation button highlight
        If currentOperationButton IsNot Nothing Then
            currentOperationButton.BackColor = Color.FromArgb(255, 159, 10)
            currentOperationButton.ForeColor = Color.White
            currentOperationButton = Nothing
        End If

        isNewNumber = True
        lastButtonWasOperator = False
    End Sub

    Private Sub btnDecimal_Click(sender As Object, e As EventArgs)
        If isNewNumber Then
            txtDisplay.Text = "0."
            isNewNumber = False
        ElseIf Not txtDisplay.Text.Contains(".") Then
            txtDisplay.Text &= "."
        End If
        lastButtonWasOperator = False
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs)
        txtDisplay.Text = "0"
        txtHistory.Text = ""
        txtDisplay.Font = New Font("Segoe UI Light", 48.0!, FontStyle.Regular)
        firstOperand = 0
        operation = ""
        calculationHistory = ""
        isNewNumber = True
        lastButtonWasOperator = False

        ' Clear operation button highlight
        If currentOperationButton IsNot Nothing Then
            currentOperationButton.BackColor = Color.FromArgb(255, 159, 10)
            currentOperationButton.ForeColor = Color.White
            currentOperationButton = Nothing
        End If
    End Sub

    Private Sub btnBackspace_Click(sender As Object, e As EventArgs)
        If Not isNewNumber AndAlso txtDisplay.Text.Length > 0 Then
            If txtDisplay.Text.Length = 1 OrElse txtDisplay.Text = "0" OrElse (txtDisplay.Text.StartsWith("-") AndAlso txtDisplay.Text.Length = 2) Then
                txtDisplay.Text = "0"
                isNewNumber = True
            Else
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1)
                If txtDisplay.Text = "-" Then txtDisplay.Text = "0"
            End If
        End If
    End Sub

    Private Sub btnPlusMinus_Click(sender As Object, e As EventArgs)
        If txtDisplay.Text <> "0" AndAlso txtDisplay.Text <> "" Then
            If txtDisplay.Text.StartsWith("-") Then
                txtDisplay.Text = txtDisplay.Text.Substring(1)
            Else
                txtDisplay.Text = "-" & txtDisplay.Text
            End If
        End If
    End Sub

    Private Sub Calculate()
        If operation = "" Then Return

        Dim secondOperand As Double = Double.Parse(txtDisplay.Text)
        Dim result As Double = 0

        Try
            Select Case operation
                Case "+"
                    result = firstOperand + secondOperand

                    ' Easter egg: 1 + 1 = I miss you ❤️
                    If firstOperand = 1 AndAlso secondOperand = 1 Then
                        txtDisplay.Font = New Font("Segoe UI Light", 32.0!, FontStyle.Regular)
                        txtDisplay.Text = "I miss you ❤️"
                        txtHistory.Text = "1 + 1"
                        firstOperand = 2
                        isNewNumber = True
                        ' Reset font after a delay or on next input
                        Return
                    End If

                Case "-"
                    result = firstOperand - secondOperand
                Case "×"
                    result = firstOperand * secondOperand
                Case "÷"
                    If secondOperand = 0 Then
                        MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        btnClear_Click(Me, EventArgs.Empty)
                        Return
                    End If
                    result = firstOperand / secondOperand
            End Select

            ' Format result like iPhone calculator
            Dim resultStr As String
            If Math.Abs(result) >= 1000000000 Then
                ' Use scientific notation for very large numbers
                resultStr = result.ToString("E2")
            ElseIf result = Math.Floor(result) AndAlso Math.Abs(result) < 1000000000 Then
                ' Integer - no decimal point
                resultStr = result.ToString("0")
            Else
                ' Decimal - limit to fit display (9 digits max)
                resultStr = result.ToString("G9")
                If resultStr.Length > 9 Then
                    resultStr = result.ToString("0.######")
                End If
            End If

            txtDisplay.Text = resultStr
            firstOperand = result
            isNewNumber = True
        Catch ex As Exception
            MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            btnClear_Click(Me, EventArgs.Empty)
        End Try
    End Sub

    ' Keyboard support
    Private Sub Form1_KeyPress(sender As Object, e As KeyPressEventArgs)
        Select Case e.KeyChar
            Case "0"c To "9"c
                Dim buttons = {btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9}
                Dim index = Integer.Parse(e.KeyChar.ToString())
                NumberButton_Click(buttons(index), EventArgs.Empty)
            Case "+"c
                OperationButton_Click(btnAdd, EventArgs.Empty)
            Case "-"c
                OperationButton_Click(btnSubtract, EventArgs.Empty)
            Case "*"c
                OperationButton_Click(btnMultiply, EventArgs.Empty)
            Case "/"c
                OperationButton_Click(btnDivide, EventArgs.Empty)
            Case "="c, CChar(vbCr)
                btnEquals_Click(Nothing, EventArgs.Empty)
            Case "."c
                btnDecimal_Click(Nothing, EventArgs.Empty)
        End Select
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            btnClear_Click(Nothing, EventArgs.Empty)
        ElseIf e.KeyCode = Keys.Back Then
            btnBackspace_Click(Nothing, EventArgs.Empty)
        ElseIf e.KeyCode = Keys.Enter Then
            btnEquals_Click(Nothing, EventArgs.Empty)
        End If
    End Sub

    Private Sub txtDisplay_TextChanged(sender As Object, e As EventArgs) Handles txtDisplay.TextChanged

    End Sub
End Class
