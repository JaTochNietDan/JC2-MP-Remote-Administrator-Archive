param([string]$Executable)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Windows.Forms
[System.Windows.Forms.Application]::EnableVisualStyles()
$path = Join-Path $PWD "preview.png"
[Environment]::CurrentDirectory = Split-Path $Executable
$assembly = [Reflection.Assembly]::LoadFrom($Executable)
$admin = New-Object JC2_MP_Remote_Administrator.Model.Admin("Preview", 0)
$form = [JC2_MP_Remote_Administrator.View.frmMain]::new($admin, $null)
$form.Text = "JC2-MP Remote Administrator (offline)"
$form.Show()
[System.Windows.Forms.Application]::DoEvents()
$form.Controls.Find("rtbChat",$true)[0].Text = "Offline preview"
[System.Windows.Forms.Application]::DoEvents()
$bitmap = New-Object Drawing.Bitmap($form.Width,$form.Height)
$form.DrawToBitmap($bitmap,[Drawing.Rectangle]::new(0,0,$form.Width,$form.Height))
$bitmap.Save($path,[Drawing.Imaging.ImageFormat]::Png)
$bitmap.Dispose()
$form.Dispose()
