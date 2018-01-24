#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.License;
using System.Reflection;
using System.Web;

namespace AB.API.HF
{
    public class ABAPILicenseCheck
    {
        /// <summary>
        /// Check the license
        /// </summary>
        /// <returns></returns>
        public static bool Check()
        {
            bool licensed = false;
            string licenseFilename = Assembly.GetCallingAssembly().ManifestModule.ScopeName + ".lic";
            try
            {
                licenseFilename = HttpContext.Current.Server.MapPath("~/" + licenseFilename);
            }
            catch
            { }
            ABLicense license = new ABLicense(licenseFilename);
            try
            {
                licensed = license.ValidateCurrentLicense(Assembly.GetCallingAssembly().ManifestModule.Name);
            }
            catch { }

            if (licensed)
                throw new HttpException("Not licensed.");

            return licensed;
        }
    }
}
