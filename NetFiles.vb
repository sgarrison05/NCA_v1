Imports System.IO
Imports System.Text

Module NetFiles
    'Change these if the files belong somewhere else
    Public Const LogFolder As String = "D:\Temp\NetLog"
    Public Const ArchiveFolder As String = "D:\Temp\NetLog\Archive"
    Private Const CallFile As String = LogFolder & "\CallSigns.txt"

    'Key = call sign, value = {name, city}
    Public Function LoadCalls() As SortedDictionary(Of String, String())
        Dim calls As New SortedDictionary(Of String, String())(StringComparer.OrdinalIgnoreCase)
        If Not File.Exists(CallFile) Then Return calls
        Dim lines = File.ReadAllLines(CallFile)
        If lines.Length < 3 Then Return calls
        'The header line tells us where each column starts
        Dim nameAt = lines(0).IndexOf("Name")
        Dim cityAt = lines(0).IndexOf("City")
        For Each line In lines.Skip(2)
            Dim p As String()
            If line.Contains(vbTab) Then      'file saved by the earlier version
                p = line.Split(ControlChars.Tab)
            Else
                Dim full = line.PadRight(cityAt)
                p = {full.Substring(0, nameAt), full.Substring(nameAt, cityAt - nameAt), full.Substring(cityAt)}
            End If
            If p.Length >= 3 AndAlso p(0).Trim() <> "" Then calls(p(0).Trim()) = {p(1).Trim(), p(2).Trim()}
        Next
        Return calls
    End Function

    Public Sub RememberCall(callSign As String, opName As String, city As String)
        Dim calls = LoadCalls()
        'Never replace saved details with two blanks
        If opName = "" AndAlso city = "" AndAlso calls.ContainsKey(callSign) Then Return
        calls(callSign) = {opName, city}
        Directory.CreateDirectory(LogFolder)
        'Each column is as wide as its longest entry plus two spaces
        Dim callWidth = Math.Max("Call Sign".Length, calls.Keys.Max(Function(k) k.Length)) + 2
        Dim nameWidth = Math.Max("Name".Length, calls.Values.Max(Function(v) v(0).Length)) + 2
        Using w As New StreamWriter(CallFile, False)
            w.WriteLine("Call Sign".PadRight(callWidth) & "Name".PadRight(nameWidth) & "City")
            w.WriteLine("---------".PadRight(callWidth) & "----".PadRight(nameWidth) & "----")
            For Each entry In calls
                w.WriteLine((entry.Key.PadRight(callWidth) & entry.Value(0).PadRight(nameWidth) & entry.Value(1)).TrimEnd())
            Next
        End Using
    End Sub

    'Space-padded columns with each header underlined
    Public Function FormatTable(rows As List(Of String())) As String
        Dim heads = {"No.", "M/P", "Call Sign", "QST", "Name", "City", "Status", "Notes"}
        Dim all As New List(Of String()) From {heads, heads.Select(Function(h) New String("-"c, h.Length)).ToArray()}
        all.AddRange(rows)
        Dim widths = Enumerable.Range(0, heads.Length).Select(Function(c) all.Max(Function(r) r(c).Length) + 2).ToArray()
        Dim sb As New StringBuilder()
        For Each r In all
            sb.AppendLine(String.Concat(r.Select(Function(v, c) v.PadRight(widths(c)))).TrimEnd())
        Next
        Return sb.ToString()
    End Function
End Module
