Imports System.IO

Public Class frmMain
    Private Const ColCall As Integer = 2
    Private Const ColQst As Integer = 3
    Private ReadOnly txtCell As New TextBox()
    Private ReadOnly cboCell As New ComboBox()
    Private editor As Control
    Private editItem As ListViewItem
    Private editCol As Integer
    Private lastRow As ListViewItem      'row not yet saved to the call sign file
    Private nextNo As Integer = 1
    Private logPath As String = ""       'blank = no log open
    Private netActive As Boolean

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboCell.DropDownStyle = ComboBoxStyle.DropDownList
        cboCell.Items.AddRange(New Object() {"", "M", "P"})
        For Each c As Control In New Control() {txtCell, cboCell}
            c.Visible = False
            lvLog.Controls.Add(c)
            AddHandler c.LostFocus, Sub() CommitEdit()
        Next
        ResetForm()
    End Sub

    '---------- Buttons ----------
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        Dim required = New Control() {txbCurrentNet, txbClubName, txbFrequency, cmbMode, cmbBand, txbNetControl, txbLogStation}
        Dim blank = required.FirstOrDefault(Function(c) String.IsNullOrWhiteSpace(c.Text))
        If blank IsNot Nothing Then
            MessageBox.Show("Fill in every Current Net field before starting the net.")
            blank.Focus()
            Return
        End If
        Dim started = DateTime.Now
        dteNetLog.Value = started
        txbTimeStart.Text = started.ToString("HH:mm")
        logPath = Path.Combine(LogFolder, $"NetLog_{started:yyyy-MM-dd_HHmmss}.txt")
        netActive = True
        AddBlankRow()
        UpdateTotals()
        SaveLog()
        UpdateButtons()
        BeginEdit(lvLog.Items(0), ColCall)
    End Sub

    Private Sub btnEnd_Click(sender As Object, e As EventArgs) Handles btnEnd.Click
        CommitEdit()
        txbTimeEnd.Text = DateTime.Now.ToString("HH:mm")
        netActive = False
        RememberRow()
        SaveLog()
        UpdateButtons()
    End Sub

    Private Sub btnReconcile_Click(sender As Object, e As EventArgs) Handles btnReconcile.Click
        CommitEdit()
        RememberRow()
        UpdateTotals()
        If MessageBox.Show($"Check-ins: {txbCheckIns.Text}   QST: {txbQST.Text}{vbCrLf}Archive this log and delete the original?",
                           "Reconcile", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        Try
            Dim folder = Path.Combine(ArchiveFolder, dteNetLog.Value.Year.ToString())
            Directory.CreateDirectory(folder)
            Dim target = Path.Combine(folder, Path.GetFileName(logPath))
            Dim text = BuildLog()
            File.WriteAllText(target, text)
            'Delete the original only after the archive reads back correctly
            If File.ReadAllText(target) <> text Then Throw New IOException("Archive did not verify.")
            File.Delete(logPath)
            ResetForm()
            MessageBox.Show("Log archived to " & target)
        Catch ex As Exception
            MessageBox.Show("Reconcile failed: " & ex.Message)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        If logPath <> "" AndAlso MessageBox.Show("This log is not reconciled. Clear the screen anyway? The file stays on disk.",
                                                 "Clear", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        ResetForm()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub frmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        CommitEdit()
        If logPath = "" Then Return
        If MessageBox.Show("This log is not reconciled. Close anyway?", "Close", MessageBoxButtons.YesNo) <> DialogResult.Yes Then
            e.Cancel = True
        Else
            RememberRow()
            SaveLog()
        End If
    End Sub

    '---------- Cell editing ----------
    Private Sub lvLog_MouseUp(sender As Object, e As MouseEventArgs) Handles lvLog.MouseUp
        Dim hit = lvLog.HitTest(e.Location)
        If logPath = "" OrElse hit.Item Is Nothing OrElse hit.SubItem Is Nothing Then Return
        Dim col = hit.Item.SubItems.IndexOf(hit.SubItem)
        BeginEdit(hit.Item, If(col = 0, ColCall, col))
    End Sub

    Private Sub lvLog_MouseWheel(sender As Object, e As MouseEventArgs) Handles lvLog.MouseWheel
        CommitEdit()
    End Sub

    Private Sub BeginEdit(item As ListViewItem, col As Integer)
        CommitEdit()
        If lastRow IsNot Nothing AndAlso lastRow IsNot item Then RememberRow()
        item.EnsureVisible()
        editItem = item
        editCol = col
        editor = If(col = 1, DirectCast(cboCell, Control), txtCell)
        editor.Bounds = item.SubItems(col).Bounds
        editor.Text = item.SubItems(col).Text
        editor.Visible = True
        editor.Focus()
        txtCell.SelectAll()
    End Sub

    Private Sub CommitEdit()
        If editItem Is Nothing Then Return
        Dim item = editItem
        Dim col = editCol
        Dim value = editor.Text.Replace(vbTab, " ").Trim()
        editItem = Nothing
        editor.Visible = False
        If value = item.SubItems(col).Text Then Return

        If col = ColCall Then
            value = value.ToUpper()
            If value.EndsWith("/M") OrElse value.EndsWith("/P") Then
                item.SubItems(1).Text = value.Substring(value.Length - 1)
                value = value.Substring(0, value.Length - 2)
            End If
            If value = "" Then Return   'use the Delete key to remove a row
            If lvLog.Items.Cast(Of ListViewItem)().Any(Function(i) i IsNot item AndAlso i.SubItems(ColCall).Text = value) AndAlso
               MessageBox.Show(value & " is already checked in. Add it again?", "Duplicate", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
            If item.Text = "" Then
                item.Text = nextNo.ToString()
                nextNo += 1
            End If
            Dim found As String() = Nothing
            Dim known = LoadCalls().TryGetValue(value, found)
            item.SubItems(4).Text = If(known, found(0), "")
            item.SubItems(5).Text = If(known, found(1), "")
        ElseIf col = ColQst AndAlso value <> "" Then
            Dim n As UShort
            If Not UShort.TryParse(value, n) Then
                MessageBox.Show("QST must be a whole number.")
                Return
            End If
        End If

        item.SubItems(col).Text = value
        If item.SubItems(ColCall).Text <> "" Then lastRow = item
        If lvLog.Items(lvLog.Items.Count - 1).SubItems(ColCall).Text <> "" Then AddBlankRow()
        UpdateTotals()
        SaveLog()
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If editItem IsNot Nothing Then
            Dim item = editItem
            Dim col = editCol
            Select Case keyData
                Case Keys.Escape
                    editItem = Nothing
                    editor.Visible = False
                    lvLog.Focus()
                Case Keys.Tab, Keys.Enter
                    CommitEdit()
                    If keyData = Keys.Tab AndAlso col < 7 Then
                        BeginEdit(item, col + 1)
                    ElseIf item.Index < lvLog.Items.Count - 1 Then
                        BeginEdit(lvLog.Items(item.Index + 1), ColCall)
                    End If
                Case Keys.Shift Or Keys.Tab
                    CommitEdit()
                    BeginEdit(item, Math.Max(1, col - 1))
                Case Else
                    Return MyBase.ProcessCmdKey(msg, keyData)
            End Select
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub lvLog_KeyDown(sender As Object, e As KeyEventArgs) Handles lvLog.KeyDown
        If e.KeyCode <> Keys.Delete OrElse editItem IsNot Nothing OrElse lvLog.SelectedItems.Count = 0 Then Return
        Dim item = lvLog.SelectedItems(0)
        If item.Text = "" OrElse MessageBox.Show($"Delete check-in {item.Text}?", "Delete", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        If lastRow Is item Then lastRow = Nothing
        item.Remove()
        UpdateTotals()
        SaveLog()
    End Sub

    '---------- Helpers ----------
    Private Sub AddBlankRow()
        lvLog.Items.Add(New ListViewItem(New String() {"", "", "", "", "", "", "", ""}))
    End Sub

    Private Function CheckIns() As IEnumerable(Of ListViewItem)
        Return lvLog.Items.Cast(Of ListViewItem)().Where(Function(i) i.SubItems(ColCall).Text <> "")
    End Function

    Private Sub UpdateTotals()
        txbCheckIns.Text = CheckIns().Count().ToString()
        txbQST.Text = CheckIns().Sum(Function(i) CInt(Val(i.SubItems(ColQst).Text))).ToString()
    End Sub

    Private Sub RememberRow()
        If lastRow Is Nothing Then Return
        Try
            RememberCall(lastRow.SubItems(ColCall).Text, lastRow.SubItems(4).Text, lastRow.SubItems(5).Text)
            lastRow = Nothing
        Catch ex As Exception
            MessageBox.Show("Call sign file not saved: " & ex.Message)
        End Try
    End Sub

    Private Function BuildLog() As String
        Dim rows = CheckIns().Select(Function(i) i.SubItems.Cast(Of ListViewItem.ListViewSubItem)().Select(Function(s) s.Text).ToArray()).ToList()
        Dim lines = {
            $"Net: {txbCurrentNet.Text}    Club: {txbClubName.Text}",
            $"Frequency: {txbFrequency.Text}    Mode: {cmbMode.Text}    Band: {cmbBand.Text}    Type: {If(rbtnSimplex.Checked, "Simplex", "Repeater")}",
            $"Net Control: {txbNetControl.Text}    Logging Station: {txbLogStation.Text}",
            $"Date: {dteNetLog.Value:MM/dd/yyyy}    Start: {txbTimeStart.Text}    End: {txbTimeEnd.Text}",
            $"Check-ins: {txbCheckIns.Text}    QST/Msg: {txbQST.Text}",
            ""}
        Return String.Join(Environment.NewLine, lines) & Environment.NewLine & FormatTable(rows)
    End Function

    Private Sub SaveLog()
        If logPath = "" Then Return
        Try
            Directory.CreateDirectory(LogFolder)
            File.WriteAllText(logPath, BuildLog())
        Catch ex As Exception
            MessageBox.Show("Log not saved: " & ex.Message)
        End Try
    End Sub

    Private Sub ResetForm()
        logPath = ""
        netActive = False
        lastRow = Nothing
        nextNo = 1
        lvLog.Items.Clear()
        For Each box In {txbCurrentNet, txbClubName, txbFrequency, txbNetControl, txbLogStation, txbCheckIns, txbQST, txbTimeStart, txbTimeEnd}
            box.Clear()
        Next
        cmbMode.SelectedIndex = -1
        cmbBand.SelectedIndex = -1
        rbtnRepeater.Checked = True
        dteNetLog.Value = DateTime.Today
        UpdateButtons()
    End Sub

    Private Sub UpdateButtons()
        btnStart.Enabled = logPath = ""
        btnEnd.Enabled = netActive
        btnReconcile.Enabled = logPath <> "" AndAlso Not netActive
        btnClear.Enabled = Not netActive
    End Sub
End Class
