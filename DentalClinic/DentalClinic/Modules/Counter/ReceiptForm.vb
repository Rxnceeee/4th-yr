Imports System.Data.SqlClient
Imports System.Drawing.Printing

' Shows a receipt and prints it on the PC's default printer.
Public Class ReceiptForm

    Public SaleId As Integer
    Public BillId As Integer ' set this instead of SaleId for a patient bill
    Private lines() As String
    Private nextLine As Integer

    Private Sub ReceiptForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            lblReceipt.Text = If(BillId <> 0, Receipt.BuildBillText(BillId), Receipt.BuildText(SaleId))
        Catch ex As SqlException
            Db.ShowError(ex)
            btnPrint.Enabled = False
        End Try
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Using document As PrintDocument = CreateDocument()
            If Not document.PrinterSettings.IsValid Then
                MessageBox.Show(If(BillId <> 0, "No printer is set up on this PC. The payment is saved, so you can print the receipt later from Paid bills.", _
                                   "No printer is set up on this PC. The sale is saved, so you can print the receipt later from Past sales."), "Dental Clinic")
                Return
            End If
            Try
                document.Print()
            Catch ex As System.ComponentModel.Win32Exception
                MessageBox.Show("The receipt could not be printed:" & vbCrLf & ex.Message, "Dental Clinic")
            End Try
        End Using
    End Sub

    Private Function CreateDocument() As PrintDocument
        Dim document As New PrintDocument()
        document.DocumentName = If(BillId <> 0, "Bill " & BillId, "Receipt " & SaleId)
        lines = lblReceipt.Text.Split(New String() {vbCrLf}, StringSplitOptions.None)
        nextLine = 0
        AddHandler document.PrintPage, AddressOf PrintPage
        Return document
    End Function

    ' Fits the text to the paper: 58 mm and 80 mm receipt printers, or normal paper.
    Private Sub PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs)
        Dim area As RectangleF = e.PageSettings.PrintableArea
        Dim format As StringFormat = StringFormat.GenericTypographic
        Dim size As Single
        Using sample As New Font("Consolas", 10)
            size = 10 * Math.Min(area.Width, 280) / e.Graphics.MeasureString(New String("0"c, Receipt.Width), sample, 10000, format).Width
        End Using
        Using font As New Font("Consolas", size * 0.98F)
            Dim height As Single = font.GetHeight(e.Graphics)
            Dim y As Single = 0
            While nextLine < lines.Length
                If y + height > area.Height Then
                    e.HasMorePages = True
                    Return
                End If
                e.Graphics.DrawString(lines(nextLine), font, Brushes.Black, 0, y, format)
                y += height
                nextLine += 1
            End While
        End Using
    End Sub

End Class
