Imports System.Text
Imports System.Reflection
Imports System.Data
Imports System.Collections.Generic

Namespace TvEngine

    Public Class TvMprogram

#Region "Members"

        Private _idProgram As Integer = 0

        Private _Beginn As Date = Nothing
        Private _Ende As Date = Nothing

        Private _Titel As String = String.Empty
        Private _orgTitel As String = String.Empty
        Private _SenderKennung As String = String.Empty
        Private _Darsteller As String = String.Empty
        Private _Regie As String = String.Empty
        Private _Herstellungsland As String = String.Empty
        Private _Herstellungsjahr As String = String.Empty
        Private _Kurzkritik As String = String.Empty
        Private _Bilddateiname As String = String.Empty
        Private _Beschreibung As String = String.Empty
        Private _KurzBeschreibung As String = String.Empty



        Private _KzLive As Boolean = False
        Private _KzWiederholung As Boolean = False
        Private _KzDolbyDigital As Boolean = False
        Private _KzHDTV As Boolean = False

        Private _Bewertung As Integer = 0
        Private _Spass As Integer = 0
        Private _Action As Integer = 0
        Private _Erotik As Integer = 0
        Private _Spannung As Integer = 0
        Private _Anspruch As Integer = 0
        Private _Gefuhl As Integer = 0

#End Region

#Region "Constructors"

#End Region

#Region "Public Properties"

        Public Property idProgram() As Integer
            Get
                Return _idProgram
            End Get
            Set(ByVal value As Integer)
                _idProgram = value
            End Set
        End Property
        Public Property Titel() As String
            Get
                Return _Titel
            End Get
            Set(ByVal value As String)
                _Titel = value
            End Set
        End Property
        Public Property orgTitel() As String
            Get
                Return _orgTitel
            End Get
            Set(ByVal value As String)
                _orgTitel = value
            End Set
        End Property
        Public Property Beginn() As Date
            Get
                Return _Beginn
            End Get
            Set(ByVal value As Date)
                _Beginn = value
            End Set
        End Property
        Public Property Ende() As Date
            Get
                Return _Ende
            End Get
            Set(ByVal value As Date)
                _Ende = value
            End Set
        End Property
        Public Property SenderKennung() As String
            Get
                Return _SenderKennung
            End Get
            Set(ByVal value As String)
                _SenderKennung = value
            End Set
        End Property
        Public Property Bewertung() As Integer
            Get
                Return _Bewertung
            End Get
            Set(ByVal value As Integer)
                _Bewertung = value
            End Set
        End Property
        Public Property KzLive() As Boolean
            Get
                Return _KzLive
            End Get
            Set(ByVal value As Boolean)
                _KzLive = value
            End Set
        End Property
        Public Property KzWiederholung() As Boolean
            Get
                Return _KzWiederholung
            End Get
            Set(ByVal value As Boolean)
                _KzWiederholung = value
            End Set
        End Property
        Public Property KzDolbyDigital() As Boolean
            Get
                Return _KzDolbyDigital
            End Get
            Set(ByVal value As Boolean)
                _KzDolbyDigital = value
            End Set
        End Property
        Public Property KzHDTV() As Boolean
            Get
                Return _KzHDTV
            End Get
            Set(ByVal value As Boolean)
                _KzHDTV = value
            End Set
        End Property
        Public Property Darsteller() As String
            Get
                Return _Darsteller
            End Get
            Set(ByVal value As String)
                _Darsteller = value
            End Set
        End Property
        Public Property Regie() As String
            Get
                Return _Regie
            End Get
            Set(ByVal value As String)
                _Regie = value
            End Set
        End Property
        Public Property Herstellungsland() As String
            Get
                Return _Herstellungsland
            End Get
            Set(ByVal value As String)
                _Herstellungsland = value
            End Set
        End Property
        Public Property Kurzkritik() As String
            Get
                Return _Kurzkritik
            End Get
            Set(ByVal value As String)
                _Kurzkritik = value
            End Set
        End Property
        Public Property Bilddateiname() As String
            Get
                Return _Bilddateiname
            End Get
            Set(ByVal value As String)
                _Bilddateiname = value
            End Set
        End Property


        Public Property Spass() As Integer
            Get
                Return _Spass
            End Get
            Set(ByVal value As Integer)
                _Spass = value
            End Set
        End Property
        Public Property Action() As Integer
            Get
                Return _Action
            End Get
            Set(ByVal value As Integer)
                _Action = value
            End Set
        End Property
        Public Property Gefuhl() As Integer
            Get
                Return _Gefuhl
            End Get
            Set(ByVal value As Integer)
                _Gefuhl = value
            End Set
        End Property
        Public Property Erotik() As Integer
            Get
                Return _Erotik
            End Get
            Set(ByVal value As Integer)
                _Erotik = value
            End Set
        End Property
        Public Property Spannung() As Integer
            Get
                Return _Spannung
            End Get
            Set(ByVal value As Integer)
                _Spannung = value
            End Set
        End Property
        Public Property Anspruch() As Integer
            Get
                Return _Anspruch
            End Get
            Set(ByVal value As Integer)
                _Anspruch = value
            End Set
        End Property
        Public Property Beschreibung() As String
            Get
                Return _Beschreibung
            End Get
            Set(ByVal value As String)
                _Beschreibung = value
            End Set
        End Property

        Public Property KurzBeschreibung() As String
            Get
                Return _KurzBeschreibung
            End Get
            Set(ByVal value As String)
                _KurzBeschreibung = value
            End Set
        End Property

#End Region

#Region "Retrieval"
        ''' <summary>
        ''' Retrieve List(of TvMprogram), SqlString vorbereitet (FROM Sendungen INNER JOIN SendungenDetails)
        ''' SQLStringAppendix = WHERE, ORDER BY, etc.
        ''' DatabasePath = Pfad zur Datenbank (absolut)
        ''' </summary>
        Public Overloads Shared Function RetrieveList(ByVal SQLStringAppendix As String, ByVal ChannelName As String) As List(Of TvMprogram)

            Dim _TvMProgramList As New List(Of TvMprogram)

            Dim databaseReader As New TvMovieDbReader()
            Try
                If Not databaseReader.Open(TvMovie.DatabasePath) Then
                    MyLog.Info("TvMprogram: [RetrieveList]: 32-bit database helper could not open the TV Movie Clickfinder database - import canceled")
                    Return _TvMProgramList
                End If

                ' The Clickfinder database schema differs between TV Movie versions (for example
                ' Sendungen.KzHDTV and Sendungen.Bilddateiname are missing in newer databases).
                ' Select only columns that exist so Jet does not report unknown columns as parameters.
                databaseReader.Query("SELECT TOP 1 * FROM Sendungen;")
                Dim sendungenColumns As New HashSet(Of String)(databaseReader.Columns, StringComparer.OrdinalIgnoreCase)
                databaseReader.Query("SELECT TOP 1 * FROM SendungenDetails;")
                Dim detailsColumns As New HashSet(Of String)(databaseReader.Columns, StringComparer.OrdinalIgnoreCase)

                Dim selectColumns As New List(Of String)()
                For Each columnName As String In New String() {"Titel", "Beginn", "Ende", "SenderKennung", "Bewertung", "KzLive", "KzWiederholung", "KzDolby", "KzDolbyDigital", "KzDolbySurround", "KzHDTV", "Bilddateiname", "Regie", "Herstellungsland", "Herstellungsjahr", "Kurzkritik", "Bewertungen", "KurzBeschreibung", "Originaltitel"}
                    If sendungenColumns.Contains(columnName) Then
                        selectColumns.Add("Sendungen." & columnName)
                    End If
                Next
                For Each columnName As String In New String() {"Darsteller", "Beschreibung"}
                    If detailsColumns.Contains(columnName) Then
                        selectColumns.Add("SendungenDetails." & columnName)
                    End If
                Next

                If selectColumns.Count = 0 Then
                    MyLog.[Error]("TvMprogram: [RetrieveList]: no matching columns in the TV Movie Clickfinder database - import canceled")
                    Return _TvMProgramList
                End If

                Dim _SqlString As String = "SELECT " & String.Join(", ", selectColumns.ToArray()) & " FROM Sendungen LEFT JOIN SendungenDetails ON Sendungen.Pos = SendungenDetails.Pos " & SQLStringAppendix & ";"
                Dim rows As List(Of String()) = databaseReader.Query(_SqlString)
                Dim columns As List(Of String) = databaseReader.Columns

                For Each row As String() In rows
                    Dim _TvMprogram As New TvMprogram

                    _TvMprogram.Titel = FieldValue(columns, row, "Titel")
                    _TvMprogram.Beginn = ParseDate(FieldValue(columns, row, "Beginn"))
                    _TvMprogram.Ende = ParseDate(FieldValue(columns, row, "Ende"))
                    _TvMprogram.SenderKennung = FieldValue(columns, row, "SenderKennung")

                    _TvMprogram.Bewertung = ParseInt(FieldValue(columns, row, "Bewertung"))
                    _TvMprogram.KzLive = ParseBool(FieldValue(columns, row, "KzLive"))
                    _TvMprogram.KzWiederholung = ParseBool(FieldValue(columns, row, "KzWiederholung"))

                    'Wenn HD Sender -> Dolby = true, Hd = true
                    If InStr(ChannelName, " HD") > 0 Then
                        _TvMprogram.KzDolbyDigital = True
                        _TvMprogram.KzHDTV = True
                    Else
                        'DolbyDigital übergeben
                        If ParseBool(FieldValue(columns, row, "KzDolby")) OrElse ParseBool(FieldValue(columns, row, "KzDolbyDigital")) OrElse ParseBool(FieldValue(columns, row, "KzDolbySurround")) Then
                            _TvMprogram.KzDolbyDigital = True
                        Else
                            _TvMprogram.KzDolbyDigital = False
                        End If

                        _TvMprogram.KzHDTV = ParseBool(FieldValue(columns, row, "KzHDTV"))
                    End If

                    _TvMprogram.Bilddateiname = FieldValue(columns, row, "Bilddateiname")
                    _TvMprogram.Darsteller = Replace(FieldValue(columns, row, "Darsteller"), ";", ", ")
                    _TvMprogram.Regie = Replace(FieldValue(columns, row, "Regie"), ";", ", ")
                    _TvMprogram.Herstellungsland = Replace(FieldValue(columns, row, "Herstellungsland"), ";", " ")
                    '_TvMprogram.Herstellungsjahr = CDate(reader(15).ToString)
                    'aus(program)

                    _TvMprogram.Kurzkritik = FieldValue(columns, row, "Kurzkritik")


                    'Bewertungen string zerlegen
                    Dim s As String = FieldValue(columns, row, "Bewertungen")
                    If Not String.IsNullOrEmpty(s) Then
                        Dim words As String() = s.Split(New Char() {";"c})

                        For Each word As String In words
                            'MsgBox(Left(word, InStr(word, "=") - 1))
                            'MsgBox(CInt(Right(word, word.Length - InStr(word, "="))))

                            Select Case Left(word, InStr(word, "=") - 1)
                                Case Is = "Spaß"
                                    _TvMprogram.Spass = ParseInt(Right(word, word.Length - InStr(word, "=")))
                                Case Is = "Action"
                                    _TvMprogram.Action = ParseInt(Right(word, word.Length - InStr(word, "=")))
                                Case Is = "Erotik"
                                    _TvMprogram.Erotik = ParseInt(Right(word, word.Length - InStr(word, "=")))
                                Case Is = "Spannung"
                                    _TvMprogram.Spannung = ParseInt(Right(word, word.Length - InStr(word, "=")))
                                Case Is = "Anspruch"
                                    _TvMprogram.Anspruch = ParseInt(Right(word, word.Length - InStr(word, "=")))
                                Case Is = "Gefühl"
                                    _TvMprogram.Gefuhl = ParseInt(Right(word, word.Length - InStr(word, "=")))
                            End Select
                        Next
                    End If

                    _TvMprogram.Beschreibung = Replace(FieldValue(columns, row, "Beschreibung"), "<br>", vbNewLine)
                    _TvMprogram.KurzBeschreibung = FieldValue(columns, row, "KurzBeschreibung")
                    _TvMprogram.orgTitel = FieldValue(columns, row, "Originaltitel")

                    _TvMProgramList.Add(_TvMprogram)
                Next
            Catch ex As Exception
                MyLog.Info("TvMprogram: [RetrieveList]: Error accessing TV Movie Clickfinder database - import canceled")
                MyLog.[Error]("TvMprogram: [RetrieveList:] exception err:{0} stack:{1}", ex.Message, ex.StackTrace)
            Finally
                databaseReader.Close()
            End Try

            Return _TvMProgramList

        End Function

        Private Shared Function FieldValue(ByVal columns As IList(Of String), ByVal row As String(), ByVal columnName As String) As String
            Return TvMovieDbReader.FieldValue(columns, row, columnName)
        End Function

        Private Shared Function ParseDate(ByVal value As String) As Date
            Dim result As Date
            If Date.TryParseExact(value, "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, result) Then
                Return result
            End If
            If Date.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, result) Then
                Return result
            End If
            Return Date.MinValue
        End Function

        Private Shared Function ParseInt(ByVal value As String) As Integer
            Dim result As Integer
            If Integer.TryParse(value, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, result) Then
                Return result
            End If
            Return 0
        End Function

        Private Shared Function ParseBool(ByVal value As String) As Boolean
            Dim result As Boolean
            If Boolean.TryParse(value, result) Then
                Return result
            End If
            Return String.Equals(value, "1", StringComparison.Ordinal) OrElse String.Equals(value, "-1", StringComparison.Ordinal)
        End Function
#End Region

    End Class

    Public Class TvMprogram_GroupByIdprogram
        Implements IEqualityComparer(Of TvMprogram)

        Private _PropertyInfo As PropertyInfo
        Public Function Equals1(ByVal x As TvMprogram, ByVal y As TvMprogram) As Boolean Implements System.Collections.Generic.IEqualityComparer(Of TvMprogram).Equals
            If x.idProgram = y.idProgram Then
                Return True
            Else
                Return False
            End If
        End Function

        Public Function GetHashCode1(ByVal obj As TvMprogram) As Integer Implements System.Collections.Generic.IEqualityComparer(Of TvMprogram).GetHashCode
            Return obj.idProgram.GetHashCode()
        End Function
    End Class
End Namespace