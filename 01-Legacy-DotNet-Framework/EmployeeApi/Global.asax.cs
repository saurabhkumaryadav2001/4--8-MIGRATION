using System.Data.Entity;
using System.Web;
using System.Web.Http;
using EmployeeApi.Data;
namespace EmployeeApi
{
    public class WebApiApplication : HttpApplication
    {
        protected void Application_Start()
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<EmployeeContext>());
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}
