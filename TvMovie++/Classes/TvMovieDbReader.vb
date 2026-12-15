Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.IO
Imports System.Text

Namespace TvEngine

    ''' <summary>
    ''' Executes Clickfinder database queries through the 32-bit helper process TvMovie++DbReader.exe.
    ''' The x64 TV Server cannot load Microsoft.Jet.OLEDB.4.0, so the Jet work happens in a 32-bit process.
    ''' </summary>
    Friend Class TvMovieDbReader
        Implements IDisposable

        Private Const Delimiter As Char = ChrW(0)

        Private _process As Process
        Private _stdin As StreamWriter
        Private _stdout As StreamReader
        Private _columns As New List(Of String)()

        Public Shared Function GetHelperPath() As String
            Dim assemblyPath As String = GetType(TvMovieDbReader).Assembly.Location
            Return Path.Combine(Path.GetDirectoryName(assemblyPath), "TvMovie++DbReader.exe")
        End Function

        Public ReadOnly Property Columns() As List(Of String)
            Get
                Return _columns
            End Get
        End Property

        Public ReadOnly Property IsOpen() As Boolean
            Get
                Return _process IsNot Nothing AndAlso Not _process.HasExited
            End Get
        End Property

        Public Function Open(ByVal databasePath As String) As Boolean
            Close()
            Dim helperPath As String = GetHelperPath()
            If Not File.Exists(helperPath) Then
                MyLog.[Error]("TVMovie: 32-bit database helper not found: {0}", helperPath)
                Return False
            End If

            Try
                Dim startInfo As New ProcessStartInfo()
                startInfo.FileName = helperPath
                startInfo.Arguments = """" & databasePath & """"
                startInfo.UseShellExecute = False
                startInfo.CreateNoWindow = True
                startInfo.RedirectStandardInput = True
                startInfo.RedirectStandardOutput = True
                startInfo.RedirectStandardError = True
                startInfo.WorkingDirectory = Path.GetDirectoryName(helperPath)

                _process = New Process()
                _process.StartInfo = startInfo
                _process.Start()
                _stdin = _process.StandardInput
                _stdout = _process.StandardOutput

                Dim line As String = _stdout.ReadLine()
                If line = "OPEN" Then
                    Return True
                End If

                MyLog.[Error]("TVMovie: 32-bit database helper could not open database {0}: {1}", databasePath, line)
                Close()
                Return False
            Catch ex As Exception
                MyLog.[Error]("TVMovie: Exception starting 32-bit database helper: {0} {1}", ex.Message, ex.StackTrace)
                Close()
                Return False
            End Try
        End Function

        Public Sub Close()
            Try
                If _stdin IsNot Nothing Then
                    If _process IsNot Nothing AndAlso Not _process.HasExited Then
                        _stdin.WriteLine("Close")
                        _stdin.Flush()
                    End If
                    _stdin.Dispose()
                End If
            Catch ex As Exception
            End Try

            Try
                If _process IsNot Nothing Then
                    If Not _process.WaitForExit(5000) Then
                        _process.Kill()
                    End If
                    _process.Dispose()
                End If
            Catch ex As Exception
            End Try

            _stdin = Nothing
            _stdout = Nothing
            _process = Nothing
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            Close()
        End Sub

        ''' <summary>
        ''' Executes a SELECT statement and returns all rows as string arrays. NULL becomes an empty string.
        ''' The column names of the last query are available through Columns.
        ''' </summary>
        Public Function Query(ByVal sql As String) As List(Of String())
            Dim result As New List(Of String())()
            _columns = New List(Of String)()
            If Not IsOpen Then
                Return result
            End If

            Try
                Dim encoded As String = Convert.ToBase64String(Encoding.UTF8.GetBytes(sql))
                _stdin.WriteLine("Query " & encoded)
                _stdin.Flush()

                Dim columnsLine As String = _stdout.ReadLine()
                If columnsLine Is Nothing Then
                    MyLog.[Error]("TVMovie: 32-bit database helper closed the connection")
                    Return result
                End If
                If columnsLine.StartsWith("ERROR:") Then
                    MyLog.[Error]("TVMovie: 32-bit database helper error: {0}", columnsLine)
                    Return result
                End If
                If Not columnsLine.StartsWith("COLS ") Then
                    MyLog.[Error]("TVMovie: 32-bit database helper invalid response: {0}", columnsLine)
                    Return result
                End If

                Dim columnText As String = Encoding.UTF8.GetString(Convert.FromBase64String(columnsLine.Substring(5)))
                _columns.AddRange(columnText.Split(Delimiter))

                While True
                    Dim line As String = _stdout.ReadLine()
                    If line Is Nothing Then
                        Exit While
                    End If
                    If line = "ROWS_END" Then
                        Exit While
                    End If
                    If line.StartsWith("ERROR:") Then
                        MyLog.[Error]("TVMovie: 32-bit database helper error: {0}", line)
                        Return result
                    End If
                    If line.StartsWith("ROW ") Then
                        Dim rowText As String = Encoding.UTF8.GetString(Convert.FromBase64String(line.Substring(4)))
                        result.Add(rowText.Split(Delimiter))
                    End If
                End While
            Catch ex As Exception
                MyLog.[Error]("TVMovie: Exception querying Clickfinder database through helper: {0} {1}", ex.Message, ex.StackTrace)
            End Try

            Return result
        End Function

        ''' <summary>
        ''' Returns the value of a named column or an empty string when the column does not exist.
        ''' </summary>
        Public Shared Function FieldValue(ByVal columns As IList(Of String), ByVal row As String(), ByVal columnName As String) As String
            If columns Is Nothing OrElse row Is Nothing Then
                Return String.Empty
            End If
            For i As Integer = 0 To columns.Count - 1
                If String.Equals(columns(i), columnName, StringComparison.OrdinalIgnoreCase) Then
                    If i < row.Length Then
                        Return row(i)
                    End If
                    Return String.Empty
                End If
            Next
            Return String.Empty
        End Function

    End Class

End Namespace
