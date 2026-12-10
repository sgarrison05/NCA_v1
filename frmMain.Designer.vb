<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        grpboxCNET = New GroupBox()
        btnClear = New Button()
        btnReconcile = New Button()
        lblLogStationID = New Label()
        txbLogStation = New TextBox()
        lblNetControlID = New Label()
        txbNetControl = New TextBox()
        cmbBand = New ComboBox()
        lblBandID = New Label()
        cmbMode = New ComboBox()
        lblModeID = New Label()
        lblFrequencyID = New Label()
        txbFrequency = New TextBox()
        lblClubID = New Label()
        txbClubName = New TextBox()
        lblNetID = New Label()
        txbCurrentNet = New TextBox()
        btnClose = New Button()
        btnStart = New Button()
        btnEnd = New Button()
        grpboxType = New GroupBox()
        rbtnSimplex = New RadioButton()
        rbtnRepeater = New RadioButton()
        lblSessionDateID = New Label()
        lblCheckinID = New Label()
        lblQSTID = New Label()
        lblTStartID = New Label()
        lblTEndID = New Label()
        txbCheckIns = New TextBox()
        txbQST = New TextBox()
        txbTimeStart = New TextBox()
        txbTimeEnd = New TextBox()
        lblArrowID = New Label()
        lvLog = New ListView()
        col_Count = New ColumnHeader()
        col_Mobile = New ColumnHeader()
        col_Call = New ColumnHeader()
        col_QST = New ColumnHeader()
        col_Name = New ColumnHeader()
        col_City = New ColumnHeader()
        col_Stat = New ColumnHeader()
        col_Note = New ColumnHeader()
        lblCheckin = New Label()
        dteNetLog = New DateTimePicker()
        gbxNetDetails = New GroupBox()
        grpboxCNET.SuspendLayout()
        grpboxType.SuspendLayout()
        gbxNetDetails.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpboxCNET
        ' 
        grpboxCNET.Controls.Add(btnClear)
        grpboxCNET.Controls.Add(btnReconcile)
        grpboxCNET.Controls.Add(lblLogStationID)
        grpboxCNET.Controls.Add(txbLogStation)
        grpboxCNET.Controls.Add(lblNetControlID)
        grpboxCNET.Controls.Add(txbNetControl)
        grpboxCNET.Controls.Add(cmbBand)
        grpboxCNET.Controls.Add(lblBandID)
        grpboxCNET.Controls.Add(cmbMode)
        grpboxCNET.Controls.Add(lblModeID)
        grpboxCNET.Controls.Add(lblFrequencyID)
        grpboxCNET.Controls.Add(txbFrequency)
        grpboxCNET.Controls.Add(lblClubID)
        grpboxCNET.Controls.Add(txbClubName)
        grpboxCNET.Controls.Add(lblNetID)
        grpboxCNET.Controls.Add(txbCurrentNet)
        grpboxCNET.Controls.Add(btnClose)
        grpboxCNET.Controls.Add(btnStart)
        grpboxCNET.Controls.Add(btnEnd)
        grpboxCNET.Location = New Point(12, 3)
        grpboxCNET.Name = "grpboxCNET"
        grpboxCNET.Size = New Size(776, 220)
        grpboxCNET.TabIndex = 0
        grpboxCNET.TabStop = False
        grpboxCNET.Text = "Current Net"
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.LightSteelBlue
        btnClear.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnClear.ForeColor = SystemColors.ControlText
        btnClear.Location = New Point(331, 163)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(105, 43)
        btnClear.TabIndex = 23
        btnClear.Text = "Clear Form"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnReconcile
        ' 
        btnReconcile.BackColor = Color.LightSteelBlue
        btnReconcile.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnReconcile.ForeColor = SystemColors.ControlText
        btnReconcile.Location = New Point(473, 163)
        btnReconcile.Name = "btnReconcile"
        btnReconcile.Size = New Size(105, 43)
        btnReconcile.TabIndex = 22
        btnReconcile.Text = "Reconcile Log"
        btnReconcile.UseVisualStyleBackColor = False
        ' 
        ' lblLogStationID
        ' 
        lblLogStationID.AutoSize = True
        lblLogStationID.Location = New Point(164, 113)
        lblLogStationID.Name = "lblLogStationID"
        lblLogStationID.Size = New Size(94, 15)
        lblLogStationID.TabIndex = 19
        lblLogStationID.Text = "Logging Station:"
        ' 
        ' txbLogStation
        ' 
        txbLogStation.Font = New Font("Segoe UI", 12F)
        txbLogStation.Location = New Point(264, 110)
        txbLogStation.Name = "txbLogStation"
        txbLogStation.Size = New Size(104, 29)
        txbLogStation.TabIndex = 18
        ' 
        ' lblNetControlID
        ' 
        lblNetControlID.AutoSize = True
        lblNetControlID.Location = New Point(6, 113)
        lblNetControlID.Name = "lblNetControlID"
        lblNetControlID.Size = New Size(24, 15)
        lblNetControlID.TabIndex = 17
        lblNetControlID.Text = "NC"
        ' 
        ' txbNetControl
        ' 
        txbNetControl.Font = New Font("Segoe UI", 12F)
        txbNetControl.Location = New Point(38, 110)
        txbNetControl.Name = "txbNetControl"
        txbNetControl.Size = New Size(99, 29)
        txbNetControl.TabIndex = 16
        ' 
        ' cmbBand
        ' 
        cmbBand.DropDownStyle = ComboBoxStyle.DropDownList
        cmbBand.Font = New Font("Segoe UI", 12F)
        cmbBand.FormattingEnabled = True
        cmbBand.Items.AddRange(New Object() {"160m", "80m", "60m", "40m", "30m", "20m", "17m", "15m", "12m", "10m", "6m", "2m", "1.25m", "70cm"})
        cmbBand.Location = New Point(332, 67)
        cmbBand.Name = "cmbBand"
        cmbBand.Size = New Size(77, 29)
        cmbBand.TabIndex = 15
        ' 
        ' lblBandID
        ' 
        lblBandID.AutoSize = True
        lblBandID.Location = New Point(288, 70)
        lblBandID.Name = "lblBandID"
        lblBandID.Size = New Size(34, 15)
        lblBandID.TabIndex = 14
        lblBandID.Text = "Band"
        ' 
        ' cmbMode
        ' 
        cmbMode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMode.Font = New Font("Segoe UI", 12F)
        cmbMode.FormattingEnabled = True
        cmbMode.Items.AddRange(New Object() {"FM", "SSB", "AM", "CW", "Digital", "DMR", "D-STAR", "Fusion"})
        cmbMode.Location = New Point(201, 67)
        cmbMode.Name = "cmbMode"
        cmbMode.Size = New Size(77, 29)
        cmbMode.TabIndex = 13
        ' 
        ' lblModeID
        ' 
        lblModeID.AutoSize = True
        lblModeID.Location = New Point(157, 70)
        lblModeID.Name = "lblModeID"
        lblModeID.Size = New Size(38, 15)
        lblModeID.TabIndex = 12
        lblModeID.Text = "Mode"
        ' 
        ' lblFrequencyID
        ' 
        lblFrequencyID.AutoSize = True
        lblFrequencyID.Location = New Point(6, 70)
        lblFrequencyID.Name = "lblFrequencyID"
        lblFrequencyID.Size = New Size(62, 15)
        lblFrequencyID.TabIndex = 10
        lblFrequencyID.Text = "Frequency"
        ' 
        ' txbFrequency
        ' 
        txbFrequency.Font = New Font("Segoe UI", 12F)
        txbFrequency.Location = New Point(75, 67)
        txbFrequency.Name = "txbFrequency"
        txbFrequency.Size = New Size(73, 29)
        txbFrequency.TabIndex = 9
        ' 
        ' lblClubID
        ' 
        lblClubID.AutoSize = True
        lblClubID.Location = New Point(336, 30)
        lblClubID.Name = "lblClubID"
        lblClubID.Size = New Size(67, 15)
        lblClubID.TabIndex = 6
        lblClubID.Text = "Club Name"
        ' 
        ' txbClubName
        ' 
        txbClubName.Font = New Font("Segoe UI", 12F)
        txbClubName.Location = New Point(409, 27)
        txbClubName.Name = "txbClubName"
        txbClubName.Size = New Size(198, 29)
        txbClubName.TabIndex = 5
        ' 
        ' lblNetID
        ' 
        lblNetID.AutoSize = True
        lblNetID.Location = New Point(6, 30)
        lblNetID.Name = "lblNetID"
        lblNetID.Size = New Size(26, 15)
        lblNetID.TabIndex = 4
        lblNetID.Text = "Net"
        ' 
        ' txbCurrentNet
        ' 
        txbCurrentNet.Font = New Font("Segoe UI", 12F)
        txbCurrentNet.Location = New Point(38, 27)
        txbCurrentNet.Name = "txbCurrentNet"
        txbCurrentNet.Size = New Size(277, 29)
        txbCurrentNet.TabIndex = 3
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.LightSteelBlue
        btnClose.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnClose.ForeColor = SystemColors.ControlText
        btnClose.Location = New Point(615, 163)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(105, 43)
        btnClose.TabIndex = 24
        btnClose.Text = "Close Form"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' btnStart
        ' 
        btnStart.BackColor = Color.LightSteelBlue
        btnStart.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnStart.ForeColor = SystemColors.ControlText
        btnStart.Location = New Point(47, 163)
        btnStart.Name = "btnStart"
        btnStart.Size = New Size(105, 43)
        btnStart.TabIndex = 20
        btnStart.Text = "Start Net"
        btnStart.UseVisualStyleBackColor = False
        ' 
        ' btnEnd
        ' 
        btnEnd.BackColor = Color.LightSteelBlue
        btnEnd.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnEnd.ForeColor = SystemColors.ControlText
        btnEnd.Location = New Point(189, 163)
        btnEnd.Name = "btnEnd"
        btnEnd.Size = New Size(105, 43)
        btnEnd.TabIndex = 21
        btnEnd.Text = "End Net"
        btnEnd.UseVisualStyleBackColor = False
        ' 
        ' grpboxType
        ' 
        grpboxType.BackColor = Color.SlateBlue
        grpboxType.Controls.Add(rbtnSimplex)
        grpboxType.Controls.Add(rbtnRepeater)
        grpboxType.ForeColor = SystemColors.ControlLightLight
        grpboxType.Location = New Point(637, 12)
        grpboxType.Name = "grpboxType"
        grpboxType.Size = New Size(133, 70)
        grpboxType.TabIndex = 2
        grpboxType.TabStop = False
        grpboxType.Text = "Type"
        ' 
        ' rbtnSimplex
        ' 
        rbtnSimplex.AutoSize = True
        rbtnSimplex.Location = New Point(12, 44)
        rbtnSimplex.Name = "rbtnSimplex"
        rbtnSimplex.Size = New Size(67, 19)
        rbtnSimplex.TabIndex = 3
        rbtnSimplex.TabStop = True
        rbtnSimplex.Text = "Simplex"
        rbtnSimplex.UseVisualStyleBackColor = True
        ' 
        ' rbtnRepeater
        ' 
        rbtnRepeater.AutoSize = True
        rbtnRepeater.Checked = True
        rbtnRepeater.Location = New Point(12, 20)
        rbtnRepeater.Name = "rbtnRepeater"
        rbtnRepeater.Size = New Size(71, 19)
        rbtnRepeater.TabIndex = 0
        rbtnRepeater.TabStop = True
        rbtnRepeater.Text = "Repeater"
        rbtnRepeater.UseVisualStyleBackColor = True
        ' 
        ' lblSessionDateID
        ' 
        lblSessionDateID.AutoSize = True
        lblSessionDateID.Location = New Point(8, 22)
        lblSessionDateID.Name = "lblSessionDateID"
        lblSessionDateID.Size = New Size(34, 15)
        lblSessionDateID.TabIndex = 3
        lblSessionDateID.Text = "Date:"
        ' 
        ' lblCheckinID
        ' 
        lblCheckinID.AutoSize = True
        lblCheckinID.Location = New Point(166, 22)
        lblCheckinID.Name = "lblCheckinID"
        lblCheckinID.Size = New Size(63, 15)
        lblCheckinID.TabIndex = 4
        lblCheckinID.Text = "Check-ins:"
        ' 
        ' lblQSTID
        ' 
        lblQSTID.AutoSize = True
        lblQSTID.Location = New Point(268, 22)
        lblQSTID.Name = "lblQSTID"
        lblQSTID.Size = New Size(59, 15)
        lblQSTID.TabIndex = 5
        lblQSTID.Text = "QST/Msg:"
        ' 
        ' lblTStartID
        ' 
        lblTStartID.AutoSize = True
        lblTStartID.Location = New Point(374, 22)
        lblTStartID.Name = "lblTStartID"
        lblTStartID.Size = New Size(85, 15)
        lblTStartID.TabIndex = 6
        lblTStartID.Text = "Net Time Start:"
        ' 
        ' lblTEndID
        ' 
        lblTEndID.AutoSize = True
        lblTEndID.Location = New Point(510, 22)
        lblTEndID.Name = "lblTEndID"
        lblTEndID.Size = New Size(81, 15)
        lblTEndID.TabIndex = 7
        lblTEndID.Text = "Net Time End:"
        ' 
        ' txbCheckIns
        ' 
        txbCheckIns.Font = New Font("Segoe UI", 12F)
        txbCheckIns.Location = New Point(166, 40)
        txbCheckIns.Name = "txbCheckIns"
        txbCheckIns.ReadOnly = True
        txbCheckIns.Size = New Size(60, 29)
        txbCheckIns.TabIndex = 9
        txbCheckIns.TabStop = False
        txbCheckIns.TextAlign = HorizontalAlignment.Center
        ' 
        ' txbQST
        ' 
        txbQST.Font = New Font("Segoe UI", 12F)
        txbQST.Location = New Point(268, 40)
        txbQST.Name = "txbQST"
        txbQST.ReadOnly = True
        txbQST.Size = New Size(52, 29)
        txbQST.TabIndex = 10
        txbQST.TabStop = False
        txbQST.TextAlign = HorizontalAlignment.Center
        ' 
        ' txbTimeStart
        ' 
        txbTimeStart.Font = New Font("Segoe UI", 12F)
        txbTimeStart.Location = New Point(374, 40)
        txbTimeStart.Name = "txbTimeStart"
        txbTimeStart.ReadOnly = True
        txbTimeStart.Size = New Size(82, 29)
        txbTimeStart.TabIndex = 11
        txbTimeStart.TabStop = False
        ' 
        ' txbTimeEnd
        ' 
        txbTimeEnd.Font = New Font("Segoe UI", 12F)
        txbTimeEnd.Location = New Point(510, 40)
        txbTimeEnd.Name = "txbTimeEnd"
        txbTimeEnd.ReadOnly = True
        txbTimeEnd.Size = New Size(78, 29)
        txbTimeEnd.TabIndex = 12
        txbTimeEnd.TabStop = False
        ' 
        ' lblArrowID
        ' 
        lblArrowID.AutoSize = True
        lblArrowID.Location = New Point(469, 43)
        lblArrowID.Name = "lblArrowID"
        lblArrowID.Size = New Size(25, 15)
        lblArrowID.TabIndex = 13
        lblArrowID.Text = "-->"
        ' 
        ' lvLog
        ' 
        lvLog.Columns.AddRange(New ColumnHeader() {col_Count, col_Mobile, col_Call, col_QST, col_Name, col_City, col_Stat, col_Note})
        lvLog.FullRowSelect = True
        lvLog.GridLines = True
        lvLog.Location = New Point(12, 346)
        lvLog.MultiSelect = False
        lvLog.Name = "lvLog"
        lvLog.Size = New Size(774, 328)
        lvLog.TabIndex = 14
        lvLog.UseCompatibleStateImageBehavior = False
        lvLog.View = View.Details
        ' 
        ' col_Count
        ' 
        col_Count.Text = "No."
        col_Count.Width = 40
        ' 
        ' col_Mobile
        ' 
        col_Mobile.Text = "M/P"
        col_Mobile.Width = 40
        ' 
        ' col_Call
        ' 
        col_Call.Text = "Call Sign"
        col_Call.Width = 100
        ' 
        ' col_QST
        ' 
        col_QST.Text = "QST"
        col_QST.TextAlign = HorizontalAlignment.Center
        col_QST.Width = 40
        ' 
        ' col_Name
        ' 
        col_Name.Text = "Name"
        col_Name.Width = 150
        ' 
        ' col_City
        ' 
        col_City.Text = "City"
        col_City.Width = 120
        ' 
        ' col_Stat
        ' 
        col_Stat.Text = "Status"
        ' 
        ' col_Note
        ' 
        col_Note.Text = "Notes"
        col_Note.Width = 190
        ' 
        ' lblCheckin
        ' 
        lblCheckin.AutoSize = True
        lblCheckin.Location = New Point(18, 328)
        lblCheckin.Name = "lblCheckin"
        lblCheckin.Size = New Size(63, 15)
        lblCheckin.TabIndex = 15
        lblCheckin.Text = "Check-Ins:"
        ' 
        ' dteNetLog
        ' 
        dteNetLog.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dteNetLog.Format = DateTimePickerFormat.Short
        dteNetLog.Location = New Point(8, 40)
        dteNetLog.Name = "dteNetLog"
        dteNetLog.Size = New Size(123, 29)
        dteNetLog.TabIndex = 16
        ' 
        ' gbxNetDetails
        ' 
        gbxNetDetails.Controls.Add(grpboxType)
        gbxNetDetails.Controls.Add(dteNetLog)
        gbxNetDetails.Controls.Add(txbCheckIns)
        gbxNetDetails.Controls.Add(lblSessionDateID)
        gbxNetDetails.Controls.Add(lblCheckinID)
        gbxNetDetails.Controls.Add(lblArrowID)
        gbxNetDetails.Controls.Add(lblQSTID)
        gbxNetDetails.Controls.Add(txbTimeEnd)
        gbxNetDetails.Controls.Add(lblTStartID)
        gbxNetDetails.Controls.Add(txbTimeStart)
        gbxNetDetails.Controls.Add(lblTEndID)
        gbxNetDetails.Controls.Add(txbQST)
        gbxNetDetails.Location = New Point(12, 232)
        gbxNetDetails.Name = "gbxNetDetails"
        gbxNetDetails.Size = New Size(776, 90)
        gbxNetDetails.TabIndex = 17
        gbxNetDetails.TabStop = False
        gbxNetDetails.Text = "Net Details"
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 684)
        Controls.Add(gbxNetDetails)
        Controls.Add(lblCheckin)
        Controls.Add(lvLog)
        Controls.Add(grpboxCNET)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Net Control Application"
        grpboxCNET.ResumeLayout(False)
        grpboxCNET.PerformLayout()
        grpboxType.ResumeLayout(False)
        grpboxType.PerformLayout()
        gbxNetDetails.ResumeLayout(False)
        gbxNetDetails.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grpboxCNET As GroupBox
    Friend WithEvents btnEnd As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnStart As Button
    Friend WithEvents lblClubID As Label
    Friend WithEvents txbClubName As TextBox
    Friend WithEvents lblNetID As Label
    Friend WithEvents txbCurrentNet As TextBox
    Friend WithEvents lblModeID As Label
    Friend WithEvents cmbMode As ComboBox
    Friend WithEvents cmbBand As ComboBox
    Friend WithEvents lblBandID As Label
    Friend WithEvents lblFrequencyID As Label
    Friend WithEvents txbFrequency As TextBox
    Friend WithEvents lblLogStationID As Label
    Friend WithEvents txbLogStation As TextBox
    Friend WithEvents lblNetControlID As Label
    Friend WithEvents txbNetControl As TextBox
    Friend WithEvents grpboxType As GroupBox
    Friend WithEvents rbtnSimplex As RadioButton
    Friend WithEvents rbtnRepeater As RadioButton
    Friend WithEvents lblSessionDateID As Label
    Friend WithEvents lblCheckinID As Label
    Friend WithEvents lblQSTID As Label
    Friend WithEvents lblTStartID As Label
    Friend WithEvents lblTEndID As Label
    Friend WithEvents txbCheckIns As TextBox
    Friend WithEvents txbQST As TextBox
    Friend WithEvents txbTimeStart As TextBox
    Friend WithEvents txbTimeEnd As TextBox
    Friend WithEvents lblArrowID As Label
    Friend WithEvents lvLog As ListView
    Friend WithEvents col_Mobile As ColumnHeader
    Friend WithEvents col_Call As ColumnHeader
    Friend WithEvents col_QST As ColumnHeader
    Friend WithEvents col_Name As ColumnHeader
    Friend WithEvents col_City As ColumnHeader
    Friend WithEvents lblCheckin As Label
    Friend WithEvents col_Stat As ColumnHeader
    Friend WithEvents col_Note As ColumnHeader
    Friend WithEvents dteNetLog As DateTimePicker
    Friend WithEvents gbxNetDetails As GroupBox
    Friend WithEvents col_Count As ColumnHeader
    Friend WithEvents btnClear As Button
    Friend WithEvents btnReconcile As Button

End Class
