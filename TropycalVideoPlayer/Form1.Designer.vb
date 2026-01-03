<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        AxWindowsMediaPlayer1 = New AxWMPLib.AxWindowsMediaPlayer()
        MenuStrip1 = New MenuStrip()
        FileToolStripMenuItem = New ToolStripMenuItem()
        OpenToolStripMenuItem = New ToolStripMenuItem()
        ProgramToolStripMenuItem = New ToolStripMenuItem()
        TheMediaPlayerToolStripMenuItem = New ToolStripMenuItem()
        ToShowSomethingDiffrentToolStripMenuItem = New ToolStripMenuItem()
        ToStopToolStripMenuItem = New ToolStripMenuItem()
        ToBeBiggerToolStripMenuItem = New ToolStripMenuItem()
        ToDoSomethingDiffrentOnMyComputerToolStripMenuItem = New ToolStripMenuItem()
        CType(AxWindowsMediaPlayer1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' AxWindowsMediaPlayer1
        ' 
        AxWindowsMediaPlayer1.Enabled = True
        AxWindowsMediaPlayer1.Location = New Point(12, 27)
        AxWindowsMediaPlayer1.Name = "AxWindowsMediaPlayer1"
        AxWindowsMediaPlayer1.OcxState = CType(resources.GetObject("AxWindowsMediaPlayer1.OcxState"), AxHost.State)
        AxWindowsMediaPlayer1.Size = New Size(1105, 591)
        AxWindowsMediaPlayer1.TabIndex = 5
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1129, 24)
        MenuStrip1.TabIndex = 6
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {OpenToolStripMenuItem, ProgramToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(76, 20)
        FileToolStripMenuItem.Text = "Command"
        ' 
        ' OpenToolStripMenuItem
        ' 
        OpenToolStripMenuItem.Name = "OpenToolStripMenuItem"
        OpenToolStripMenuItem.Size = New Size(180, 22)
        OpenToolStripMenuItem.Text = "Information"
        ' 
        ' ProgramToolStripMenuItem
        ' 
        ProgramToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {TheMediaPlayerToolStripMenuItem, ToDoSomethingDiffrentOnMyComputerToolStripMenuItem})
        ProgramToolStripMenuItem.Name = "ProgramToolStripMenuItem"
        ProgramToolStripMenuItem.Size = New Size(180, 22)
        ProgramToolStripMenuItem.Text = "I want..."
        ' 
        ' TheMediaPlayerToolStripMenuItem
        ' 
        TheMediaPlayerToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ToShowSomethingDiffrentToolStripMenuItem, ToStopToolStripMenuItem, ToBeBiggerToolStripMenuItem})
        TheMediaPlayerToolStripMenuItem.Name = "TheMediaPlayerToolStripMenuItem"
        TheMediaPlayerToolStripMenuItem.Size = New Size(305, 22)
        TheMediaPlayerToolStripMenuItem.Text = "...the media player..."
        ' 
        ' ToShowSomethingDiffrentToolStripMenuItem
        ' 
        ToShowSomethingDiffrentToolStripMenuItem.Name = "ToShowSomethingDiffrentToolStripMenuItem"
        ToShowSomethingDiffrentToolStripMenuItem.Size = New Size(155, 22)
        ToShowSomethingDiffrentToolStripMenuItem.Text = "...to select a file"
        ' 
        ' ToStopToolStripMenuItem
        ' 
        ToStopToolStripMenuItem.Name = "ToStopToolStripMenuItem"
        ToStopToolStripMenuItem.Size = New Size(155, 22)
        ToStopToolStripMenuItem.Text = "...to stop"
        ' 
        ' ToBeBiggerToolStripMenuItem
        ' 
        ToBeBiggerToolStripMenuItem.Name = "ToBeBiggerToolStripMenuItem"
        ToBeBiggerToolStripMenuItem.Size = New Size(155, 22)
        ToBeBiggerToolStripMenuItem.Text = "...to be bigger"
        ' 
        ' ToDoSomethingDiffrentOnMyComputerToolStripMenuItem
        ' 
        ToDoSomethingDiffrentOnMyComputerToolStripMenuItem.Name = "ToDoSomethingDiffrentOnMyComputerToolStripMenuItem"
        ToDoSomethingDiffrentOnMyComputerToolStripMenuItem.Size = New Size(305, 22)
        ToDoSomethingDiffrentOnMyComputerToolStripMenuItem.Text = "...to do something diffrent on my computer"
        ' 
        ' Form1
        ' 
        AccessibleDescription = "This software can aid in playing music files."
        AccessibleName = "Tropycal Music Player"
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1129, 630)
        Controls.Add(AxWindowsMediaPlayer1)
        Controls.Add(MenuStrip1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form1"
        Text = "Tropycal Music Player"
        CType(AxWindowsMediaPlayer1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents AxWindowsMediaPlayer1 As AxWMPLib.AxWindowsMediaPlayer
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProgramToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TheMediaPlayerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToShowSomethingDiffrentToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToStopToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToBeBiggerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToDoSomethingDiffrentOnMyComputerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TropycalMusicPlayerToolStripMenuItem As ToolStripMenuItem

End Class
