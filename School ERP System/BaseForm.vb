Imports System.Globalization
Imports System.Threading

Public Class BaseForm
    Inherits Form

    Public Sub ChangeLanguage()
        Dim currentLang = Thread.CurrentThread.CurrentUICulture.IetfLanguageTag

        If currentLang = "ar" Then
            Thread.CurrentThread.CurrentUICulture = New CultureInfo("en")
            My.Settings.AppLanguage = "en"
        Else
            Thread.CurrentThread.CurrentUICulture = New CultureInfo("ar")
            My.Settings.AppLanguage = "ar"
        End If

        My.Settings.Save()
        ReloadForm()
    End Sub

    Public Sub ReloadForm()
        Me.Controls.Clear()
        InitializeComponent()
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        Dim savedLang = My.Settings.AppLanguage
        If Not String.IsNullOrEmpty(savedLang) Then
            Thread.CurrentThread.CurrentUICulture = New CultureInfo(savedLang)
            ReloadForm()
        End If
    End Sub
End Class
