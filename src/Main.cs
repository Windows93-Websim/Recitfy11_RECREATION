using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Runtime.InteropServices;using System.Windows;using System.Windows.Controls;using System.Windows.Controls.Primitives;using System.Windows.Interop;using System.Windows.Media;using System.Windows.Media.Animation;using System.Windows.Media.Imaging;using System.Windows.Shapes;using System.Windows.Threading;
public static class Program{
[DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr h,int a,ref int v,int s);
static SolidColorBrush B(byte r,byte g,byte b,byte a=255){return new SolidColorBrush(Color.FromArgb(a,r,g,b));}
static ControlTemplate BtnT(Brush bg,Brush hv,Brush bd){var t=new ControlTemplate(typeof(Button));var f=new FrameworkElementFactory(typeof(Border));f.Name="b";f.SetValue(Border.BackgroundProperty,bg);f.SetValue(Border.CornerRadiusProperty,new CornerRadius(5));f.SetValue(Border.BorderBrushProperty,bd);f.SetValue(Border.BorderThicknessProperty,new Thickness(1));var c=new FrameworkElementFactory(typeof(ContentPresenter));c.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Center);c.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);f.AppendChild(c);t.VisualTree=f;var tr=new Trigger{Property=UIElement.IsMouseOverProperty,Value=true};tr.Setters.Add(new Setter(Border.BackgroundProperty,hv,"b"));t.Triggers.Add(tr);return t;}
static ControlTemplate CardBtnT(Brush bg,Brush hv,Brush bd){var t=new ControlTemplate(typeof(Button));var f=new FrameworkElementFactory(typeof(Border));f.Name="b";f.SetValue(Border.BackgroundProperty,bg);f.SetValue(Border.CornerRadiusProperty,new CornerRadius(6));f.SetValue(Border.BorderBrushProperty,bd);f.SetValue(Border.BorderThicknessProperty,new Thickness(1));f.SetValue(Border.PaddingProperty,new Thickness(14,12,14,12));var c=new FrameworkElementFactory(typeof(ContentPresenter));c.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Stretch);c.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);f.AppendChild(c);t.VisualTree=f;var tr=new Trigger{Property=UIElement.IsMouseOverProperty,Value=true};tr.Setters.Add(new Setter(Border.BackgroundProperty,hv,"b"));t.Triggers.Add(tr);return t;}
static ControlTemplate CheckT(Brush acc,Brush bd){var t=new ControlTemplate(typeof(CheckBox));var sp=new FrameworkElementFactory(typeof(StackPanel));sp.SetValue(StackPanel.OrientationProperty,Orientation.Horizontal);var box=new FrameworkElementFactory(typeof(Border));box.Name="bx";box.SetValue(FrameworkElement.WidthProperty,18.0);box.SetValue(FrameworkElement.HeightProperty,18.0);box.SetValue(Border.CornerRadiusProperty,new CornerRadius(4));box.SetValue(Border.BorderBrushProperty,bd);box.SetValue(Border.BorderThicknessProperty,new Thickness(1.5));box.SetValue(Border.BackgroundProperty,Brushes.Transparent);box.SetValue(FrameworkElement.MarginProperty,new Thickness(0,0,10,0));var chk=new FrameworkElementFactory(typeof(TextBlock));chk.Name="ck";chk.SetValue(TextBlock.TextProperty,"\uE73E");chk.SetValue(TextBlock.FontFamilyProperty,new FontFamily("Segoe Fluent Icons"));chk.SetValue(TextBlock.FontSizeProperty,11.0);chk.SetValue(TextBlock.ForegroundProperty,B(15,18,22));chk.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);chk.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);chk.SetValue(UIElement.VisibilityProperty,Visibility.Collapsed);box.AppendChild(chk);var cp=new FrameworkElementFactory(typeof(ContentPresenter));cp.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);sp.AppendChild(box);sp.AppendChild(cp);t.VisualTree=sp;var tr=new Trigger{Property=ToggleButton.IsCheckedProperty,Value=true};tr.Setters.Add(new Setter(Border.BackgroundProperty,acc,"bx"));tr.Setters.Add(new Setter(Border.BorderBrushProperty,acc,"bx"));tr.Setters.Add(new Setter(UIElement.VisibilityProperty,Visibility.Visible,"ck"));t.Triggers.Add(tr);return t;}
static Border BuildOptionRow(string glyph,string title,string desc,Brush fg,Brush sub,Brush acc){var d=new DockPanel();var arr=new TextBlock{Text="\uE76C",FontFamily=new FontFamily("Segoe Fluent Icons"),FontSize=12,Foreground=sub,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(10,0,0,0)};DockPanel.SetDock(arr,Dock.Right);d.Children.Add(arr);var ic=new TextBlock{Text=glyph,FontFamily=new FontFamily("Segoe Fluent Icons"),FontSize=17,Foreground=acc,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,12,0)};DockPanel.SetDock(ic,Dock.Left);d.Children.Add(ic);var tx=new StackPanel{VerticalAlignment=VerticalAlignment.Center};tx.Children.Add(new TextBlock{Text=title,FontSize=13.5,FontWeight=FontWeights.SemiBold,Foreground=fg});tx.Children.Add(new TextBlock{Text=desc,FontSize=11.5,Foreground=sub,Margin=new Thickness(0,2,0,0)});d.Children.Add(tx);return new Border{Child=d};}
static Canvas MakeSpinner(double sz,Brush acc,Brush trkB){var c=new Canvas{Width=sz,Height=sz};var trk=new Ellipse{Width=sz-4,Height=sz-4,Stroke=trkB,StrokeThickness=2.5};Canvas.SetLeft(trk,2);Canvas.SetTop(trk,2);double r=(sz-4)/2.0,cx=sz/2.0,cy=sz/2.0,a1=-90*Math.PI/180,a2=40*Math.PI/180;var f=new PathFigure{StartPoint=new Point(cx+r*Math.Cos(a1),cy+r*Math.Sin(a1))};f.Segments.Add(new ArcSegment(new Point(cx+r*Math.Cos(a2),cy+r*Math.Sin(a2)),new Size(r,r),0,false,SweepDirection.Clockwise,true));var g=new PathGeometry();g.Figures.Add(f);var rot=new RotateTransform(0,cx,cy);var arc=new System.Windows.Shapes.Path{Data=g,Stroke=acc,StrokeThickness=2.5,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,RenderTransform=rot};c.Children.Add(trk);c.Children.Add(arc);rot.BeginAnimation(RotateTransform.AngleProperty,new DoubleAnimation(0,360,TimeSpan.FromSeconds(1.0)){RepeatBehavior=RepeatBehavior.Forever});return c;}
[STAThread]public static void Main(){
string dir=AppDomain.CurrentDomain.BaseDirectory,r11Dir=System.IO.Path.Combine(dir,"Rectify11Installer"),icoApp=System.IO.Path.Combine(dir,"assets","r11appicon.ico"),icoLogo=System.IO.Path.Combine(dir,"assets","r11logoicon.ico");
var stagedFiles=Directory.Exists(r11Dir)?new List<string>(Directory.GetFiles(r11Dir,"*.*",SearchOption.AllDirectories).Select(p=>System.IO.Path.GetFileName(p)).Take(18)):new List<string>("Themes.msstyles|AccentColorizer.exe|EnhancedStartMenu.dll|EnhancedTaskManager.dll|shell32.dll.mun|imageres.dll.mun|explorerframe.dll.mun|basebrd.dll.mun|Rectify11.Core.dll".Split('|'));
Brush bg=B(32,32,36),cardBg=B(44,44,49),cardHv=B(56,56,63),fg=Brushes.White,sub=B(185,185,196),bd=B(255,255,255,24),acc=B(118,185,237),aHv=B(140,202,248),aFg=B(15,18,22);
var app=new Application{ShutdownMode=ShutdownMode.OnLastWindowClose};
var win=new Window{Title="Rectify11 Installer",Width=680,Height=470,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterScreen,Background=bg,Foreground=fg,FontFamily=new FontFamily("Segoe UI Variable Text, Segoe UI")};
if(File.Exists(icoApp))win.Icon=new BitmapImage(new Uri(icoApp));
win.SourceInitialized+=(s,e)=>{IntPtr h=new WindowInteropHelper(win).Handle;int d=1,cr=2;DwmSetWindowAttribute(h,20,ref d,4);DwmSetWindowAttribute(h,33,ref cr,4);};
var root=new Grid();var mainView=new DockPanel{Margin=new Thickness(28,24,28,22)};
var botBar=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,14,0,0)};DockPanel.SetDock(botBar,Dock.Bottom);
var bExit=new Button{Content="Exit",Width=82,Height=32,Margin=new Thickness(0,0,8,0),Foreground=fg,Template=BtnT(cardBg,cardHv,bd)};bExit.Click+=(s,e)=>win.Close();
var bBack=new Button{Content="Back",Width=82,Height=32,Margin=new Thickness(0,0,8,0),Visibility=Visibility.Collapsed,Foreground=fg,Template=BtnT(cardBg,cardHv,bd)};
var bNext=new Button{Content="Next",Width=86,Height=32,Foreground=aFg,FontWeight=FontWeights.SemiBold,Template=BtnT(acc,aHv,bd)};
botBar.Children.Add(bExit);botBar.Children.Add(bBack);botBar.Children.Add(bNext);mainView.Children.Add(botBar);
var bodyGrid=new Grid();var leftCol=new Border{Width=215,HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center};
var badgeCanvas=new Canvas{Width=190,Height=190};
var w1=new Border{Width=56,Height=56,Background=B(0,120,212),CornerRadius=new CornerRadius(4)};Canvas.SetLeft(w1,26);Canvas.SetTop(w1,26);
var w2=new Border{Width=56,Height=56,Background=B(0,120,212),CornerRadius=new CornerRadius(4)};Canvas.SetLeft(w2,88);Canvas.SetTop(w2,26);
var w3=new Border{Width=56,Height=56,Background=B(0,120,212),CornerRadius=new CornerRadius(4)};Canvas.SetLeft(w3,26);Canvas.SetTop(w3,88);
var w4=new Border{Width=56,Height=56,Background=B(0,120,212),CornerRadius=new CornerRadius(4)};Canvas.SetLeft(w4,88);Canvas.SetTop(w4,88);
badgeCanvas.Children.Add(w1);badgeCanvas.Children.Add(w2);badgeCanvas.Children.Add(w3);badgeCanvas.Children.Add(w4);
if(File.Exists(icoLogo)){var lg=new Image{Source=new BitmapImage(new Uri(icoLogo)),Width=132,Height=132};Canvas.SetLeft(lg,22);Canvas.SetTop(lg,22);badgeCanvas.Children.Add(lg);}
var statusCircle=new Border{Width=54,Height=54,CornerRadius=new CornerRadius(27),Background=B(46,160,67),BorderBrush=bg,BorderThickness=new Thickness(3),Visibility=Visibility.Collapsed};Canvas.SetLeft(statusCircle,112);Canvas.SetTop(statusCircle,108);
var statusGlyph=new TextBlock{Text="\uE896",FontFamily=new FontFamily("Segoe Fluent Icons"),FontSize=22,Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};statusCircle.Child=statusGlyph;badgeCanvas.Children.Add(statusCircle);
leftCol.Child=badgeCanvas;bodyGrid.Children.Add(leftCol);
var rightCol=new StackPanel{Margin=new Thickness(228,12,8,0),VerticalAlignment=VerticalAlignment.Center};bodyGrid.Children.Add(rightCol);
var pages=new List<StackPanel>();for(int i=0;i<6;i++)pages.Add(new StackPanel{Visibility=i==0?Visibility.Visible:Visibility.Collapsed});
pages[0].Children.Add(new TextBlock{Text="Welcome",FontSize=26,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,10)});
pages[0].Children.Add(new TextBlock{Text="Welcome to Rectify11 Installation Wizard. It will now modify your system.",FontSize=13,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,12)});
pages[0].Children.Add(new TextBlock{Text="Please read notes and notices before proceeding. Click Next to proceed or Exit to cancel the installation.",FontSize=13,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,12)});
pages[0].Children.Add(new TextBlock{Text="Warning: this is a beta build of Rectify11, so bugs can happen at this stage.",FontSize=12.5,Foreground=B(255,107,107),TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)});
var bCredits=new Button{Content="Credits",Width=86,Height=30,HorizontalAlignment=HorizontalAlignment.Left,Foreground=fg,Template=BtnT(cardBg,cardHv,bd)};
bCredits.Click+=(s,e)=>MessageBox.Show("Rectify11 V4 Recreation ("+stagedFiles.Count+" source items indexed from Rectify11Installer.sln)","Rectify11 V4 Credits",MessageBoxButton.OK,MessageBoxImage.Information);
pages[0].Children.Add(bCredits);
pages[1].Children.Add(new TextBlock{Text="Select Patching Mode",FontSize=24,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,8)});
pages[1].Children.Add(new TextBlock{Text="You can either patch your running copy of Windows, or you can patch an ISO file.",FontSize=12.5,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,16)});
var bPatchSys=new Button{Content=BuildOptionRow("\uE7F4","Patch your system","Patch your running installation of Windows 11",fg,sub,acc),Margin=new Thickness(0,0,0,10),Template=CardBtnT(cardBg,cardHv,bd)};
var bPatchIso=new Button{Content=BuildOptionRow("\uE958","Patch an ISO file","Choose a Windows 11 ISO image to patch it",fg,sub,acc),Template=CardBtnT(cardBg,cardHv,bd)};
pages[1].Children.Add(bPatchSys);pages[1].Children.Add(bPatchIso);
pages[2].Children.Add(new TextBlock{Text="Select Installation Type",FontSize=24,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,8)});
pages[2].Children.Add(new TextBlock{Text="Choose what you would like to install.",FontSize=12.5,Foreground=sub,Margin=new Thickness(0,0,0,16)});
var bPatchRes=new Button{Content=BuildOptionRow("\uE771","Patch resources","Recommended. Patch Windows themes, icons, and applets",fg,sub,acc),Margin=new Thickness(0,0,0,10),Template=CardBtnT(cardBg,cardHv,bd)};
var bPatchNone=new Button{Content=BuildOptionRow("\uE711","None","Do not patch system resources",fg,sub,acc),Template=CardBtnT(cardBg,cardHv,bd)};
pages[2].Children.Add(bPatchRes);pages[2].Children.Add(bPatchNone);
pages[3].Children.Add(new TextBlock{Text="Select Components to Install",FontSize=24,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,8)});
pages[3].Children.Add(new TextBlock{Text="Select the components you'd like to install from the checklist below:",FontSize=12.5,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)});
foreach(var comp in "Themes|AccentColorizer|EnhancedStartMenuAndTaskbar|EnhancedTaskManager".Split('|'))pages[3].Children.Add(new CheckBox{Content=comp,IsChecked=true,Foreground=fg,FontSize=13,Margin=new Thickness(0,0,0,10),Template=CheckT(acc,bd)});
pages[4].Children.Add(new TextBlock{Text="Installing Rectify11",FontSize=25,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,10)});
pages[4].Children.Add(new TextBlock{Text="Rectify11 is currently installing onto your system. This process will take a few minutes, please wait while Rectify11 finishes installing onto your PC.",FontSize=12.5,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,18)});
var instRow=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
instRow.Children.Add(MakeSpinner(18,acc,bd));
var instStepTxt=new TextBlock{Text="Extracting files...",FontSize=13,Foreground=fg,Margin=new Thickness(10,0,0,0),VerticalAlignment=VerticalAlignment.Center};
instRow.Children.Add(instStepTxt);pages[4].Children.Add(instRow);
pages[5].Children.Add(new TextBlock{Text="Restarting...",FontSize=25,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,10)});
pages[5].Children.Add(new TextBlock{Text="Your system must restart in order for changes to take effect. Please close all open apps, your PC will reboot automatically.",FontSize=12.5,Foreground=sub,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,16)});
var restRow=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
restRow.Children.Add(MakeSpinner(18,acc,bd));
var restTxt=new TextBlock{Text="Restarting in 4 seconds",FontSize=13,Foreground=fg,Margin=new Thickness(10,0,0,0),VerticalAlignment=VerticalAlignment.Center};
restRow.Children.Add(restTxt);pages[5].Children.Add(restRow);
var bRestartNow=new Button{Content="Restart now",Width=105,Height=32,Foreground=aFg,FontWeight=FontWeights.SemiBold,Visibility=Visibility.Collapsed,Template=BtnT(acc,aHv,bd)};
botBar.Children.Add(bRestartNow);
foreach(var pg in pages)rightCol.Children.Add(pg);
mainView.Children.Add(bodyGrid);root.Children.Add(mainView);
var bootScreen=new Grid{Background=Brushes.Black,Visibility=Visibility.Collapsed};
var bootBox=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
var bootLogo=new UniformGrid{Columns=2,Width=68,Height=68,Margin=new Thickness(0,0,0,46)};
for(int b=0;b<4;b++)bootLogo.Children.Add(new Border{Background=B(0,120,212),Margin=new Thickness(2)});
var bootSpin=MakeSpinner(32,Brushes.White,B(255,255,255,40));bootSpin.HorizontalAlignment=HorizontalAlignment.Center;
var bootTxt=new TextBlock{Text="Restarting",FontSize=18,Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,16,0,0)};
bootBox.Children.Add(bootLogo);bootBox.Children.Add(bootSpin);bootBox.Children.Add(bootTxt);bootScreen.Children.Add(bootBox);root.Children.Add(bootScreen);
var welcomeScreen=new Grid{Visibility=Visibility.Collapsed,Background=new LinearGradientBrush(Color.FromRgb(12,48,145),Color.FromRgb(32,102,225),45)};
var userBox=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
var avatar=new Border{Width=116,Height=116,CornerRadius=new CornerRadius(58),Background=B(255,255,255,45),HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,0,0,16)};
avatar.Child=new TextBlock{Text="\uE77B",FontFamily=new FontFamily("Segoe Fluent Icons"),FontSize=54,Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
var uName=new TextBlock{Text="User",FontSize=26,FontWeight=FontWeights.SemiBold,Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,0,0,14)};
var uSpin=MakeSpinner(26,Brushes.White,B(255,255,255,50));uSpin.HorizontalAlignment=HorizontalAlignment.Center;
var uWelc=new TextBlock{Text="Welcome",FontSize=16,Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,12,0,0)};
userBox.Children.Add(avatar);userBox.Children.Add(uName);userBox.Children.Add(uSpin);userBox.Children.Add(uWelc);welcomeScreen.Children.Add(userBox);root.Children.Add(welcomeScreen);
int step=0,instTick=0,secLeft=4;
var instTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(550)};
var restTimer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
Action runBootFinish=()=>{win.WindowStyle=WindowStyle.None;win.WindowState=WindowState.Maximized;mainView.Visibility=Visibility.Collapsed;bootScreen.Visibility=Visibility.Visible;bootLogo.Visibility=Visibility.Collapsed;bootTxt.Text="Restarting";int bt=0;var btm=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(950)};btm.Tick+=(bs,be)=>{bt++;if(bt==1){bootLogo.Visibility=Visibility.Visible;bootTxt.Text="";}else if(bt==2){bootScreen.Visibility=Visibility.Collapsed;welcomeScreen.Visibility=Visibility.Visible;}else if(bt>=4){btm.Stop();win.Close();}};btm.Start();};
Action<int> goPage=(p)=>{step=p;for(int i=0;i<6;i++)pages[i].Visibility=(i==p)?Visibility.Visible:Visibility.Collapsed;bExit.Visibility=(p==0)?Visibility.Visible:Visibility.Collapsed;bBack.Visibility=(p>=1&&p<=3)?Visibility.Visible:Visibility.Collapsed;bNext.Visibility=(p==0||p==3)?Visibility.Visible:Visibility.Collapsed;bRestartNow.Visibility=(p==5)?Visibility.Visible:Visibility.Collapsed;statusCircle.Visibility=(p>=1)?Visibility.Visible:Visibility.Collapsed;if(p==1||p==2){statusCircle.Background=B(46,160,67);statusGlyph.Text="\uE896";}else if(p==3){statusCircle.Background=B(75,85,175);statusGlyph.Text="\uE70F";}else if(p==4||p==5){statusCircle.Background=B(64,175,140);statusGlyph.Text="\uE823";}if(p==4){instTick=0;instTimer.Start();}if(p==5){secLeft=4;restTxt.Text="Restarting in 4 seconds";restTimer.Start();}};
string[] phases={"Extracting files...","Patching system resources ("+stagedFiles[0]+")...","Applying Rectify11 themes & icons...","Copying files...","Installing Programs...","Finalizing system configuration..."};
instTimer.Tick+=(s,e)=>{if(instTick<phases.Length){instStepTxt.Text=phases[instTick];instTick++;}else{instTimer.Stop();goPage(5);}};
restTimer.Tick+=(s,e)=>{secLeft--;if(secLeft>0)restTxt.Text="Restarting in "+secLeft+" seconds";else{restTimer.Stop();runBootFinish();}};
bNext.Click+=(s,e)=>{if(step==0)goPage(1);else if(step==3)goPage(4);};
bBack.Click+=(s,e)=>{if(step>0)goPage(step-1);};
bPatchSys.Click+=(s,e)=>goPage(2);bPatchIso.Click+=(s,e)=>goPage(2);
bPatchRes.Click+=(s,e)=>goPage(3);bPatchNone.Click+=(s,e)=>goPage(3);
bRestartNow.Click+=(s,e)=>{restTimer.Stop();runBootFinish();};
win.Content=root;app.Run(win);}}
