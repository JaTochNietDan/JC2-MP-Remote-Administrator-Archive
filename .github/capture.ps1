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
# Fictional players, shown only for the screenshot.
$chat = $form.Controls.Find("rtbChat",$true)[0]
$players = $form.Controls.Find("lstPlayers",$true)[0]
$pilot = [JC2_MP_Remote_Administrator.Model.Player]::new([Drawing.Color]::RoyalBlue,"Pilot",1)
$driver = [JC2_MP_Remote_Administrator.Model.Player]::new([Drawing.Color]::SeaGreen,"Driver",2)
$players.AddPlayer($pilot)
$players.AddPlayer($driver)
$chat.PlayerSay($pilot,"Anyone up for a race?")
$chat.PlayerSay($driver,"Meet at the airport?")
$chat.AdminSay($admin,"I'll bring the bus.")
[System.Windows.Forms.Application]::DoEvents()
$bitmap = New-Object Drawing.Bitmap($form.Width,$form.Height)
$form.DrawToBitmap($bitmap,[Drawing.Rectangle]::new(0,0,$form.Width,$form.Height))
# RichEdit skips its text in DrawToBitmap. Ask the control to print it.
Add-Type -ReferencedAssemblies System.Windows.Forms,System.Drawing -TypeDefinition @'
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
public static class RichPrint {
    [StructLayout(LayoutKind.Sequential)]
    struct FormatRange {
        public IntPtr hdc, target;
        public int l,t,r,b, pl,pt,pr,pb, first,last;
    }
    [DllImport("user32.dll")]
    static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr data);
    public static void Render(Form form, RichTextBox box, Bitmap image) {
        var point = box.PointToScreen(Point.Empty);
        using (var g = Graphics.FromImage(image)) {
            var scale = 1440f / g.DpiX;
            var rect = new FormatRange {
                l = (int)((point.X-form.Left+2)*scale), t = (int)((point.Y-form.Top+2)*scale),
                r = (int)((point.X-form.Left+box.ClientSize.Width)*scale),
                b = (int)((point.Y-form.Top+box.ClientSize.Height)*scale),
                pr = (int)(image.Width*scale), pb = (int)(image.Height*scale), last = -1
            };
            var ptr = Marshal.AllocHGlobal(Marshal.SizeOf(rect));
            rect.target = rect.hdc = g.GetHdc();
            try {
                Marshal.StructureToPtr(rect,ptr,false);
                SendMessage(box.Handle, 1081, new IntPtr(1), ptr);
            } finally {
                SendMessage(box.Handle, 1081, IntPtr.Zero, IntPtr.Zero);
                g.ReleaseHdc(rect.hdc);
                Marshal.FreeHGlobal(ptr);
            }
        }
    }
}
'@
[RichPrint]::Render($form,$form.Controls.Find("rtbChat",$true)[0],$bitmap)
$bitmap.Save($path,[Drawing.Imaging.ImageFormat]::Png)
$bitmap.Dispose()
$form.Dispose()
