using System.Diagnostics;
using System.IO;
using System.Windows;
namespace MATRIX.App;
public partial class MainWindow : Window
{
 public MainWindow(){InitializeComponent();}
 void Show(string title,string body){PageTitle.Text=title;PageBody.Text=body;}
 private void Dashboard_Click(object sender,RoutedEventArgs e)=>Show("Dashboard","MUMU MATRIX X ULTIMATE\\n\\nПанель управления. Windows и MuMu имеют отдельные разделы.");
 private void Windows_Click(object sender,RoutedEventArgs e){
   var procs=Process.GetProcesses().OrderBy(p=>p.ProcessName).Take(45).Select(p=>p.ProcessName);
   Show("Windows Optimizer","Обнаруженные процессы (первые 45):\\n"+string.Join("\\n",procs)+"\\n\\nЭта сборка пока только показывает процессы. Системные твики не применяются.");
 }
 private void Mumu_Click(object sender,RoutedEventArgs e){
string[] paths =
{
    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) +
    @"\Netease\MuMuPlayer-12.0\shell\MuMuPlayer.exe",

    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86) +
    @"\Netease\MuMuPlayer-12.0\shell\MuMuPlayer.exe",

    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) +
    @"\Netease\MuMuPlayer\nx_device\15.0\shell\MuMuPlayer.exe"
}; 
var found = paths.FirstOrDefault(File.Exists);
   Show("MuMu 12 Optimizer",found is null?"MuMu Player 12 не найден по стандартным путям. Откройте MuMu вручную или установите его в стандартную папку.":"MuMu найден:\\n"+found+"\\n\\nЭта сборка пока выполняет только обнаружение установки.");
 }
 private void Backup_Click(object sender,RoutedEventArgs e)=>Show("Backup & Restore","В этой предварительной сборке резервное копирование системных настроек ещё не реализовано. Никакие системные параметры не изменяются.");
}
