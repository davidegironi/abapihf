using System.ComponentModel;

namespace AB.API.HF.Service
{
    [RunInstaller(true)]
    public partial class InstallerMain : AB.Service.ABServiceInstaller
    {
        public InstallerMain()
        {
            InitInstaller(System.Reflection.Assembly.GetExecutingAssembly().GetName().Name.ToString());

            InitializeComponent();
        }
    }
}
