namespace AB.API.HF.Service
{
    partial class ServiceMain : AB.Service.ABServiceBase
    {
        public ServiceMain()
        {
            ServiceWorker serviceWorker = new ServiceWorker();
            ServiceManager = new AB.Service.ABServiceManager(60, () => serviceWorker.Do());

            InitializeComponent();
        }
    }
}
