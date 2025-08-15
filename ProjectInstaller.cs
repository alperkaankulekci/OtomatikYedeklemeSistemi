using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace ExcelSistemiV2
{
    [RunInstaller(true)]

    //gpt partial yazmamıştı
    public partial class ProjectInstaller : Installer
    {
        private ServiceProcessInstaller processInstaller;
        private ServiceInstaller serviceInstaller;

        public ProjectInstaller()
        {
            processInstaller = new ServiceProcessInstaller();
            serviceInstaller = new ServiceInstaller();

            processInstaller.Account = ServiceAccount.LocalSystem;

            serviceInstaller.ServiceName = "ExcelSistemiV2";
            serviceInstaller.DisplayName = "ExcelSistemiV2";
            serviceInstaller.StartType = ServiceStartMode.Automatic;

            Installers.Add(processInstaller);
            Installers.Add(serviceInstaller);
        }
    }
}
