using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Runtime.InteropServices;using System.Windows;using System.Windows.Controls;using System.Windows.Controls.Primitives;using System.Windows.Interop;using System.Windows.Media;using System.Windows.Media.Animation;using System.Windows.Media.Imaging;using System.Windows.Media.Effects;using System.Windows.Shapes;using System.Windows.Threading;using Microsoft.Win32;
public static class Program{
[DllImport("kernel32.dll")]static extern IntPtr LoadLibraryEx(string p,IntPtr h,uint f);
[DllImport("user32.dll")]static extern IntPtr LoadBitmap(IntPtr h,IntPtr id);
[DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr o);
[DllImport("kernel32.dll")]static extern IntPtr FindResource(IntPtr h,IntPtr n,IntPtr t);[DllImport("kernel32.dll")]static extern IntPtr LoadResource(IntPtr h,IntPtr r);[DllImport("kernel32.dll")]static extern IntPtr LockResource(IntPtr r);[DllImport("kernel32.dll")]static extern uint SizeofResource(IntPtr h,IntPtr r);static BitmapSource GetResBmp(string dll,int id){string p=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"assets","pages","page_"+id+".png");if(!File.Exists(p))return null;var bi=new BitmapImage();bi.BeginInit();bi.UriSource=new Uri(p,UriKind.Absolute);bi.CacheOption=BitmapCacheOption.OnLoad;bi.EndInit();bi.Freeze();return bi;}
static SolidColorBrush B(byte r,byte g,byte b,byte a=255){return new SolidColorBrush(Color.FromArgb(a,r,g,b));}
static ControlTemplate BtnT(Brush bg,Brush hv,Brush bd){var t=new ControlTemplate(typeof(Button));var f=new FrameworkElementFactory(typeof(Border));f.Name="b";f.SetValue(Border.BackgroundProperty,bg);f.SetValue(Border.CornerRadiusProperty,new CornerRadius(5));f.SetValue(Border.BorderBrushProperty,bd);f.SetValue(Border.BorderThicknessProperty,new Thickness(1));var c=new FrameworkElementFactory(typeof(ContentPresenter));c.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Center);c.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);f.AppendChild(c);t.VisualTree=f;var tr=new Trigger{Property=UIElement.IsMouseOverProperty,Value=true};tr.Setters.Add(new Setter(Border.BackgroundProperty,hv,"b"));t.Triggers.Add(tr);return t;}
static ControlTemplate CardBtnT(Brush bg,Brush hv,Brush bd){var t=new ControlTemplate(typeof(Button));var f=new FrameworkElementFactory(typeof(Border));f.Name="b";f.SetValue(Border.BackgroundProperty,bg);f.SetValue(Border.CornerRadiusProperty,new CornerRadius(6));f.SetValue(Border.BorderBrushProperty,bd);f.SetValue(Border.BorderThicknessProperty,new Thickness(1));f.SetValue(Border.PaddingProperty,new Thickness(14,12,14,12));var c=new FrameworkElementFactory(typeof(ContentPresenter));c.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Stretch);c.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);f.AppendChild(c);t.VisualTree=f;var tr=new Trigger{Property=UIElement.IsMouseOverProperty,Value=true};tr.Setters.Add(new Setter(Border.BackgroundProperty,hv,"b"));t.Triggers.Add(tr);return t;}
static ControlTemplate CheckT(Brush acc,Brush bd){var t=new ControlTemplate(typeof(CheckBox));var sp=new FrameworkElementFactory(typeof(StackPanel));sp.SetValue(StackPanel.OrientationProperty,Orientation.Horizontal);var box=new FrameworkElementFactory(typeof(Border));box.Name="bx";box.SetValue(FrameworkElement.WidthProperty,18.0);box.SetValue(FrameworkElement.HeightProperty,18.0);box.SetValue(Border.CornerRadiusProperty,new CornerRadius(4));box.SetValue(Border.BorderBrushProperty,bd);box.SetValue(Border.BorderThicknessProperty,new Thickness(1.5));box.SetValue(Border.BackgroundProperty,Brushes.Transparent);box.SetValue(FrameworkElement.MarginProperty,new Thickness(0,0,10,0));var chk=new FrameworkElementFactory(typeof(TextBlock));chk.Name="ck";chk.SetValue(TextBlock.TextProperty,"\uE73E");chk.SetValue(TextBlock.FontFamilyProperty,new FontFamily("Segoe Fluent Icons"));chk.SetValue(TextBlock.FontSizeProperty,11.0);chk.SetValue(TextBlock.ForegroundProperty,B(15,18,22));chk.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);chk.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);chk.SetValue(UIElement.VisibilityProperty,Visibility.Collapsed);box.AppendChild(chk);var cp=new FrameworkElementFactory(typeof(ContentPresenter));cp.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);sp.AppendChild(box);sp.AppendChild(cp);t.VisualTree=sp;var tr=new Trigger{Property=ToggleButton.IsCheckedProperty,Value=true};tr.Setters.Add(new Setter(Border.BackgroundProperty,acc,"bx"));tr.Setters.Add(new Setter(Border.BorderBrushProperty,acc,"bx"));tr.Setters.Add(new Setter(UIElement.VisibilityProperty,Visibility.Visible,"ck"));t.Triggers.Add(tr);return t;}
static Border OptRow(string glyph,string title,string desc,Brush fg,Brush sub,Brush acc){var d=new DockPanel();var arr=new TextBlock{Text="\uE76C",FontFamily=new FontFamily("Segoe Fluent Icons"),FontSize=12,Foreground=sub,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(10,0,0,0)};DockPanel.SetDock(arr,Dock.Right);d.Children.Add(arr);var ic=new TextBlock{Text=glyph,FontFamily=new FontFamily("Segoe Fluent Icons"),FontSize=17,Foreground=acc,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,12,0)};DockPanel.SetDock(ic,Dock.Left);d.Children.Add(ic);var tx=new StackPanel{VerticalAlignment=VerticalAlignment.Center};tx.Children.Add(new TextBlock{Text=title,FontSize=13.5,FontWeight=FontWeights.SemiBold,Foreground=fg});tx.Children.Add(new TextBlock{Text=desc,FontSize=11.5,Foreground=sub,Margin=new Thickness(0,2,0,0)});d.Children.Add(tx);return new Border{Child=d};}
static Canvas Spinner(double sz,Brush acc,Brush trkB){
    var c=new Canvas{Width=sz,Height=sz};
    double st=2.2,r=(sz-st)/2.0,cx=sz/2.0,cy=sz/2.0;
    c.Children.Add(new Ellipse{Width=sz,Height=sz,Fill=Brushes.Transparent});
    var pf=new PathFigure{StartPoint=new Point(cx,cy-r)};
    var seg=new ArcSegment(new Point(cx+r,cy),new Size(r,r),0,false,SweepDirection.Clockwise,true);
    pf.Segments.Add(seg);
    var pg=new PathGeometry();pg.Figures.Add(pf);
    var arc=new System.Windows.Shapes.Path{Data=pg,Stroke=acc,StrokeThickness=st,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round};
    c.Children.Add(arc);
    var sw=System.Diagnostics.Stopwatch.StartNew();
    CompositionTarget.Rendering+=(s,e)=>{
        if(c.Visibility!=Visibility.Visible)return;
        double t=(sw.Elapsed.TotalSeconds%1.8)/1.8;
        double wave=0.5-0.5*Math.Cos(t*2.0*Math.PI);
        double span=20.0+240.0*wave;
        double head=t*720.0+110.0*(0.5-0.5*Math.Cos(t*2.0*Math.PI));
        double a1=(head-span-90.0)*Math.PI/180.0;
        double a2=(head-90.0)*Math.PI/180.0;
        pf.StartPoint=new Point(cx+r*Math.Cos(a1),cy+r*Math.Sin(a1));
        seg.Point=new Point(cx+r*Math.Cos(a2),cy+r*Math.Sin(a2));
        seg.IsLargeArc=span>180.0;
    };
    return c;
}
[STAThread]public static void Main(){try{
string dir=AppDomain.CurrentDomain.BaseDirectory,icoApp=System.IO.Path.Combine(dir,"assets","r11appicon.ico");
string pageDll=System.IO.Path.Combine(dir,"Rectify11Installer","Rectify11Installer","PageRes.dll");if(!File.Exists(pageDll))pageDll=System.IO.Path.Combine(dir,"Rectify11Installer","PageRes.dll");
Brush bg=B(32,32,36),cardBg=B(44,44,49),cardHv=B(56,56,63),fg=Brushes.White,sub=B(140,140,140),bd=B(255,255,255,24),acc=B(96,205,255),aHv=B(140,202,248),aFg=B(15,18,22);
var app=new Application{ShutdownMode=ShutdownMode.OnLastWindowClose};
var win=new Window{Title="Rectify11 Installer (VM Full Build)",WindowStyle=WindowStyle.None,WindowState=WindowState.Maximized,ResizeMode=ResizeMode.NoResize,Background=B(10,13,20),Foreground=fg,FontFamily=File.Exists(@"C:\Recitfy11_RECREATION\Rectify11Installer\Rectify11Installer\segoe_r11.ttf")?new FontFamily("Segoe UI"):new FontFamily("Segoe UI Variable Text, Segoe UI")};
win.ShowInTaskbar=true;
try{
    var ic=File.Exists(icoApp)?new System.Drawing.Icon(icoApp):System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
    if(ic!=null)win.Icon=System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(ic.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());
}catch{if(File.Exists(icoApp))win.Icon=new BitmapImage(new Uri(icoApp));}
win.PreviewKeyDown+=(ks,ke)=>{if(ke.Key==System.Windows.Input.Key.Escape)win.Close();};
var outerHost=new Grid{Background=B(10,13,20)};
string wpFile=Directory.GetFiles(dir,"img19.png",SearchOption.AllDirectories).FirstOrDefault()??Directory.GetFiles(dir,"img0.png",SearchOption.AllDirectories).FirstOrDefault();if(wpFile!=null){var wbi=new BitmapImage();wbi.BeginInit();wbi.UriSource=new Uri(wpFile,UriKind.Absolute);wbi.CacheOption=BitmapCacheOption.OnLoad;wbi.EndInit();wbi.Freeze();var wpImg=new Image{Source=wbi,Stretch=Stretch.UniformToFill,Margin=new Thickness(-70),Effect=new BlurEffect{Radius=90,KernelType=KernelType.Gaussian}};outerHost.Children.Add(wpImg);outerHost.Children.Add(new Border{Background=B(8,12,20,105)});}
var centerCol=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
var mainView=new DockPanel{Margin=new Thickness(32,26,32,24)};
var botBar=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,14,0,0)};DockPanel.SetDock(botBar,Dock.Bottom);
var bExit=new Button{Content="Exit",Width=82,Height=32,Margin=new Thickness(0,0,8,0),Foreground=fg,Template=BtnT(cardBg,cardHv,bd)};bExit.Click+=(s,e)=>win.Close();
var bBack=new Button{Content="Back",Width=82,Height=32,Margin=new Thickness(0,0,8,0),Visibility=Visibility.Collapsed,Foreground=fg,Template=BtnT(cardBg,cardHv,bd)};
var bNext=new Button{Content="Next",Width=86,Height=32,Foreground=aFg,FontWeight=FontWeights.SemiBold,Template=BtnT(acc,aHv,bd)};
var bRestart=new Button{Content="Restart now",Width=105,Height=32,Foreground=aFg,FontWeight=FontWeights.SemiBold,Visibility=Visibility.Collapsed,Template=BtnT(acc,aHv,bd)};bRestart.Click+=(s,e)=>win.Close();
botBar.Children.Add(bExit);botBar.Children.Add(bBack);botBar.Children.Add(bNext);botBar.Children.Add(bRestart);mainView.Children.Add(botBar);
var bodyGrid=new Grid();
var imgTt=new TranslateTransform();var pageImg=new Image{RenderTransform=imgTt,Width=225,Height=225,HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center,Source=GetResBmp(pageDll,1)};RenderOptions.SetBitmapScalingMode(pageImg,BitmapScalingMode.HighQuality);
bodyGrid.Children.Add(pageImg);
var tt=new TranslateTransform();var rightCol=new StackPanel{RenderTransform=tt,Margin=new Thickness(245,8,8,0),VerticalAlignment=VerticalAlignment.Center};bodyGrid.Children.Add(rightCol);
var pages=new StackPanel[10];for(int i=0;i<10;i++)pages[i]=new StackPanel{Visibility=i==0?Visibility.Visible:Visibility.Collapsed};
pages[0].Children.Add(new TextBlock{Text="Welcome",FontSize=26,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,10)});
pages[0].Children.Add(new TextBlock{Text="Welcome to Rectify11 Installation Wizard. It is recommended to save all your work and close all the apps.",FontSize=13,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,12)});
pages[0].Children.Add(new TextBlock{Text="Please read notes and credits before proceeding, click Next to proceed, Exit to cancel the installation.",FontSize=13,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,12)});
pages[0].Children.Add(new TextBlock{Text="Warning: This is a beta build of Rectify11, do NOT use it on your main PC. Install this app in your own risk, it can change important system files.",FontSize=12.5,Foreground=B(236,64,78),TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)});
var bCredits=new Button{Content="Credits",Width=105,Height=32,HorizontalAlignment=HorizontalAlignment.Left,Foreground=fg,Template=BtnT(cardBg,cardHv,bd)};
bCredits.Click+=(s,e)=>MessageBox.Show("Rectify11 V4 Recreation","Credits");
var p0Btns=new StackPanel{Orientation=Orientation.Horizontal};
p0Btns.Children.Add(bCredits);
var bSafeMode=new Button{Content="Safe mode",Width=110,Height=32,Margin=new Thickness(8,0,0,0),Foreground=fg,Template=BtnT(cardBg,cardHv,bd)};
bSafeMode.Click+=(s,e)=>{
    string safeExe=System.IO.Path.Combine(dir,"Rectify11Installer.exe");
    if(File.Exists(safeExe)){
        try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(safeExe){UseShellExecute=true});}catch{}
        win.Close();
    }else{
        MessageBox.Show("Rectify11Installer.exe was not found in:\n"+dir,"Safe mode");
    }
};
p0Btns.Children.Add(bSafeMode);
pages[0].Children.Add(p0Btns);
pages[1].Children.Add(new TextBlock{Text="Select Patching Mode",FontSize=24,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,8)});
pages[1].Children.Add(new TextBlock{Text="You can either patch your system, or patch a Windows 11 ISO file for a more complete experience.",FontSize=12.5,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,16)});
var bPatchSys=new Button{Content=OptRow("\uE7F4","Patch your system","Proceed to install Rectify11 on your PC",fg,sub,acc),Margin=new Thickness(0,0,0,10),Template=CardBtnT(cardBg,cardHv,bd)};
var bPatchIso=new Button{Content=OptRow("\uE958","Patch an ISO file","Install Rectify11 on a Windows 11 ISO file",fg,sub,acc),Template=CardBtnT(cardBg,cardHv,bd)};
pages[1].Children.Add(bPatchSys);pages[1].Children.Add(bPatchIso);
pages[2].Children.Add(new TextBlock{Text="Select Disc Image",FontSize=24,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,8)});
pages[2].Children.Add(new TextBlock{Text="Specify the path to your Windows 11 ISO file.",FontSize=12.5,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)});
var isoPathTxt=new TextBlock{Text="No file selected.",FontSize=13,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)};
var bBrowseIso=new Button{Content="Browse...",Width=115,Height=32,HorizontalAlignment=HorizontalAlignment.Left,Foreground=fg,Template=BtnT(cardBg,cardHv,bd)};
bBrowseIso.Click+=(s,e)=>{var d=new OpenFileDialog{Filter="ISO Disc Image|*.iso"};if(d.ShowDialog()==true)isoPathTxt.Text=d.FileName;};
pages[2].Children.Add(isoPathTxt);pages[2].Children.Add(bBrowseIso);
pages[3].Children.Add(new TextBlock{Text="Select Installation Type",FontSize=24,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,8)});
pages[3].Children.Add(new TextBlock{Text="Express, Full, and Custom installations are available, results will vary accordingly.",FontSize=12.5,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,16)});
var bPatchRes=new Button{Content=OptRow("\uE771","Patch resources","Modify resources such as icons, bitmaps, and layouts",fg,sub,acc),Margin=new Thickness(0,0,0,10),Template=CardBtnT(cardBg,cardHv,bd)};
var bPatchNone=new Button{Content=OptRow("\uE711","None","No resource is patched",fg,sub,acc),Template=CardBtnT(cardBg,cardHv,bd)};
pages[3].Children.Add(bPatchRes);pages[3].Children.Add(bPatchNone);
pages[4].Children.Add(new TextBlock{Text="Select Components to install",FontSize=24,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,8)});
pages[4].Children.Add(new TextBlock{Text="You can select what Rectify11 components should be installed on your PC.",FontSize=12.5,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)});
foreach(var comp in "Themes & Wallpapers|Accent Colorizer & Windhawk 1.7.3 Mods|Fonts, Cursors & Media Sounds|System32 Patches, SymChk & Registry Tweaks".Split('|'))pages[4].Children.Add(new CheckBox{Content=comp,IsChecked=true,Foreground=fg,FontSize=13,Margin=new Thickness(0,0,0,10),Template=CheckT(acc,bd)});
pages[5].Children.Add(new TextBlock{Text="Installing Rectify11",FontSize=25,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,10)});
pages[5].Children.Add(new TextBlock{Text="That's all the information we need for now. It is advised to save all your work and close all the apps while Rectify11 is being installed on your PC.",FontSize=12.5,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,18)});
var instRow=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};var spinRing=Spinner(22,acc,bd);instRow.Children.Add(spinRing);
var instPctTxt=new TextBlock{Text="0%",FontSize=13.5,Foreground=fg,Margin=new Thickness(10,0,0,0),VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis,MaxWidth=370};instRow.Children.Add(instPctTxt);pages[5].Children.Add(instRow);
var whBox=new Border{Background=cardBg,BorderBrush=bd,BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(6),Padding=new Thickness(14),Margin=new Thickness(0,14,0,0),Visibility=Visibility.Collapsed};
var whStack=new StackPanel();
whStack.Children.Add(new TextBlock{Text="Paused at 20%: Enable UXTheme Hook in Windhawk first",FontSize=13,FontWeight=FontWeights.SemiBold,Foreground=acc,Margin=new Thickness(0,0,0,4)});
whStack.Children.Add(new TextBlock{Text="Click Open Windhawk below, enable the 'UXTheme Hook' mod, then click Done to continue replacing system files.",FontSize=12,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,10)});
var whBtns=new StackPanel{Orientation=Orientation.Horizontal};
var bOpenWh=new Button{Content="Open Windhawk",Width=130,Height=30,Margin=new Thickness(0,0,8,0),Foreground=fg,Template=BtnT(cardHv,acc,bd)};
bOpenWh.Click+=(ws,we)=>{try{string whExe=@"C:\Program Files\Windhawk\windhawk.exe";System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(System.IO.File.Exists(whExe)?whExe:"windhawk"){UseShellExecute=true});}catch{}};
var bDoneWh=new Button{Content="Done",Width=90,Height=30,Foreground=aFg,FontWeight=FontWeights.SemiBold,Template=BtnT(acc,aHv,bd)};
whBtns.Children.Add(bOpenWh);whBtns.Children.Add(bDoneWh);whStack.Children.Add(whBtns);whBox.Child=whStack;pages[5].Children.Add(whBox);
var restRow=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};restRow.Children.Add(Spinner(20,acc,bd));
foreach(var pg in pages)rightCol.Children.Add(pg);
mainView.Children.Add(bodyGrid);
var cardFrame=new Border{Width=700,Height=460,Background=bg,BorderBrush=bd,BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(8),Child=mainView};
var progWrap=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,18,0,0)};var railBg=new Border{Width=384,Height=3,Background=B(255,255,255,45),CornerRadius=new CornerRadius(1.5),Margin=new Thickness(0,0,0,12),HorizontalAlignment=HorizontalAlignment.Center};var railFill=new Border{Width=192,Height=3,Background=acc,CornerRadius=new CornerRadius(1.5),HorizontalAlignment=HorizontalAlignment.Left};railBg.Child=railFill;progWrap.Children.Add(railBg);var stepRow=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};
var s1Num=new TextBlock{Text="1",FontSize=20,FontFamily=new FontFamily("Segoe UI Semibold"),FontWeight=FontWeights.SemiBold,Foreground=fg,VerticalAlignment=VerticalAlignment.Center};
var s1Txt=new TextBlock{Text="Collecting information",FontSize=12,Foreground=fg,Margin=new Thickness(8,0,18,0),VerticalAlignment=VerticalAlignment.Center};
var sLine=new Border{Width=46,Height=2,Background=B(255,255,255,50),VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,18,0)};
var s2Num=new TextBlock{Text="2",FontSize=20,FontFamily=new FontFamily("Segoe UI Semibold"),FontWeight=FontWeights.SemiBold,Foreground=sub,VerticalAlignment=VerticalAlignment.Center};
var s2Txt=new TextBlock{Text="Installing Rectify11",FontSize=12,Foreground=sub,Margin=new Thickness(8,0,0,0),VerticalAlignment=VerticalAlignment.Center};
stepRow.Children.Add(s1Num);stepRow.Children.Add(s1Txt);stepRow.Children.Add(sLine);stepRow.Children.Add(s2Num);stepRow.Children.Add(s2Txt);
centerCol.Children.Add(cardFrame);progWrap.Children.Add(stepRow);centerCol.Children.Add(progWrap);outerHost.Children.Add(centerCol);
var tasks=new List<Tuple<string,string,string>>();var map=new Dictionary<string,string>{{"cursors",@"C:\Windows\Cursors"},{"Fonts",@"C:\Windows\Fonts"},{"Media",@"C:\Windows\Media"},{"Mods",@"C:\Program Files\Windhawk\Engine\1.7.3"},{"Rectify11",@"C:\Windows\Rectify11"},{"SymChk",@"C:\Windows\Rectify11\SymChk"},{"System32",@"C:\Windows\System32"},{"themes",@"C:\Windows\Resources\Themes"},{"wallpapers",@"C:\Windows\Web\Wallpaper\Rectify11"}};string r11Root=Directory.GetDirectories(dir,"Rectify11",SearchOption.AllDirectories).FirstOrDefault(x=>Directory.Exists(System.IO.Path.Combine(x,"System32")))??dir;foreach(var kv in map){string sp=System.IO.Path.Combine(r11Root,kv.Key);if(Directory.Exists(sp))foreach(var sf in Directory.GetFiles(sp,"*.*",SearchOption.AllDirectories)){string rel=sf.Substring(sp.Length).TrimStart('\\');tasks.Add(Tuple.Create(kv.Key,sf,System.IO.Path.Combine(kv.Value,rel)));}}foreach(var tool in new[]{"7z.dll","7z.exe"}){string tp=System.IO.Path.Combine(r11Root,tool);if(File.Exists(tp))tasks.Add(Tuple.Create("tool",tp,System.IO.Path.Combine(@"C:\Windows\Rectify11",tool)));}string regDir=System.IO.Path.Combine(r11Root,"Regs");if(Directory.Exists(regDir))foreach(var rf in Directory.GetFiles(regDir,"*.reg",SearchOption.AllDirectories))tasks.Add(Tuple.Create("reg",rf,""));int step=0,tIdx=0;bool isoMode=false,whDone=false;var instTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(Math.Max(120, 90000 / Math.Max(1, tasks.Count)))};
var restTimer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
int[] bmpIds=new int[]{1,3,5,9,6,11};
Action<int> goPage=(p)=>{var ez=new CubicEase{EasingMode=EasingMode.EaseOut};tt.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(28,0,TimeSpan.FromMilliseconds(240)){EasingFunction=ez});rightCol.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(240)){EasingFunction=ez});imgTt.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(28,0,TimeSpan.FromMilliseconds(240)){EasingFunction=ez});pageImg.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(240)){EasingFunction=ez});step=p;for(int i=0;i<6;i++)pages[i].Visibility=(i==p)?Visibility.Visible:Visibility.Collapsed;bExit.Visibility=(p==0)?Visibility.Visible:Visibility.Collapsed;bBack.Visibility=(p>=1&&p<=4)?Visibility.Visible:Visibility.Collapsed;bNext.Visibility=(p==0||p==2||p==4)?Visibility.Visible:Visibility.Collapsed;bRestart.Visibility=(p==6)?Visibility.Visible:Visibility.Collapsed;var rBmp=GetResBmp(pageDll,bmpIds[p])??GetResBmp(pageDll,1);if(rBmp!=null)pageImg.Source=rBmp;if(p>=5){s1Num.Foreground=sub;s1Txt.Foreground=sub;s2Num.Foreground=fg;s2Txt.Foreground=fg;sLine.Background=acc;railFill.Width=384;}else{s1Num.Foreground=fg;s1Txt.Foreground=fg;s2Num.Foreground=sub;s2Txt.Foreground=sub;sLine.Background=B(255,255,255,50);railFill.Width=192;}if(p==5){tIdx=0;whDone=false;whBox.Visibility=Visibility.Collapsed;instPctTxt.Text="0% - Starting full VM installation...";instTimer.Start();}};
instTimer.Tick+=(s,e)=>{if(tasks.Count>0&&tIdx<tasks.Count){var t=tasks[tIdx];string fn=System.IO.Path.GetFileName(t.Item2);int pNow=(int)(((tIdx+1)*100.0)/tasks.Count);if(pNow>=20&&!whDone){instTimer.Stop();spinRing.Visibility=Visibility.Collapsed;instPctTxt.Text="20% - Waiting for Windhawk (UXTheme Hook)...";whBox.Visibility=Visibility.Visible;return;}
if(t.Item1=="reg"){instPctTxt.Text=pNow+"% - Importing "+fn;try{var p=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("reg.exe","import \""+t.Item2+"\""){CreateNoWindow=true,UseShellExecute=false});if(p!=null)p.WaitForExit(5000);}catch{}}else{instPctTxt.Text=pNow+"% - Installing "+fn;try{Directory.CreateDirectory(System.IO.Path.GetDirectoryName(t.Item3));if(t.Item1=="System32"&&File.Exists(t.Item3)){var p1=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("takeown.exe","/f \""+t.Item3+"\" /a"){CreateNoWindow=true,UseShellExecute=false});if(p1!=null)p1.WaitForExit(3000);var p2=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("icacls.exe","\""+t.Item3+"\" /grant Administrators:F"){CreateNoWindow=true,UseShellExecute=false});if(p2!=null)p2.WaitForExit(3000);}File.Copy(t.Item2,t.Item3,true);if(t.Item1=="Fonts"){using(var rk=Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts",true)){if(rk!=null)rk.SetValue(System.IO.Path.GetFileNameWithoutExtension(fn)+" (TrueType)",fn);}}}catch{}}tIdx++;}else{instTimer.Stop();spinRing.Visibility=Visibility.Collapsed;try{foreach(var k in new[]{@"SOFTWARE\Windhawk\Engine\Mods\icon-resource-redirect",@"SOFTWARE\Windhawk\Engine\Mods\local@icon-resource-redirect"}){using(var rk=Microsoft.Win32.Registry.LocalMachine.CreateSubKey(k)){if(rk!=null)rk.SetValue("Disabled",0,Microsoft.Win32.RegistryValueKind.DWord);}using(var sk=Microsoft.Win32.Registry.LocalMachine.CreateSubKey(k+@"\Settings")){if(sk!=null)sk.SetValue("themeFolder",@"C:\Windows\Rectify11\ResourceRedirect",Microsoft.Win32.RegistryValueKind.String);}}}catch{}instPctTxt.Text="100% - Installed "+tasks.Count+" files + ResourceRedirect theme!";bRestart.Content="Finish";bRestart.Visibility=Visibility.Visible;}};

bNext.Click+=(s,e)=>{if(step==0)goPage(1);else if(step==2)goPage(3);else if(step==4)goPage(5);};
bBack.Click+=(s,e)=>{if(step==3&&!isoMode)goPage(1);else if(step>0)goPage(step-1);};
bPatchSys.Click+=(s,e)=>{isoMode=false;goPage(3);};bPatchIso.Click+=(s,e)=>{isoMode=true;goPage(2);};
bDoneWh.Click+=(s,e)=>{whDone=true;whBox.Visibility=Visibility.Collapsed;instTimer.Start();};bPatchRes.Click+=(s,e)=>goPage(4);bPatchNone.Click+=(s,e)=>goPage(4);
win.Content=outerHost;app.Run(win);}catch(Exception ex){MessageBox.Show(ex.ToString(),"Startup Error");}}}
