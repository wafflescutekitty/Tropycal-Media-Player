Public Class Form1
    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs)

    End Sub

    Private Sub FileToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub MenuStrip1_ItemClicked_1(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked

    End Sub

    Private Sub OpenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem.Click

    End Sub

    Private Sub ProgramToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProgramToolStripMenuItem.Click

    End Sub

    Private Sub FileToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles FileToolStripMenuItem.Click

    End Sub

    Private Sub ToToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ThisWindowToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ToBeBiggerToolStripMenuItem1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ToBeBiggerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ToBeBiggerToolStripMenuItem.Click
        Try
            If AxWindowsMediaPlayer1.playState = WMPLib.WMPPlayState.wmppsPlaying Then
                If AxWindowsMediaPlayer1.URL IsNot Nothing Then ' Ensure media is loaded
                    AxWindowsMediaPlayer1.fullScreen = True
                Else
                    MessageBox.Show("Cannot enter fullscreen mode. No media loaded.")
                End If
            Else
                MessageBox.Show("Cannot enter fullscreen mode. Ensure media is playing.")
            End If
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}")
        End Try
    End Sub

    Private Sub ToShowSomethingDiffrentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ToShowSomethingDiffrentToolStripMenuItem.Click
        ' Create and configure the OpenFileDialog
        Using openFileDialog As New OpenFileDialog()
            openFileDialog.Filter = "Media Files|*.mp3;*.mp4;*.wav;*.wma;*.avi;*.wmv|All Files|*.*"
            openFileDialog.Title = "Select a Media File"

            ' Show the dialog and check if the user selected a file
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                ' Set the selected file to the media player
                AxWindowsMediaPlayer1.URL = openFileDialog.FileName
            End If
        End Using
    End Sub

    Private Sub ToStopToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ToStopToolStripMenuItem.Click
        ' Stop the media player
        AxWindowsMediaPlayer1.Ctlcontrols.stop()

        ' Clear the currently loaded file
        AxWindowsMediaPlayer1.URL = Nothing
    End Sub

    Private Sub ToDoSomethingDiffrentOnMyComputerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ToDoSomethingDiffrentOnMyComputerToolStripMenuItem.Click
        ' Close the current window
        Me.Close()
    End Sub
End Class
