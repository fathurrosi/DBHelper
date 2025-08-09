using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;

namespace DataAccessLayer
{
    public class ClassBase<T> where T : class, new()
    {
        protected static string ConnectionString
        {
            get
            {
                Assembly asm = Assembly.GetAssembly(typeof(T));
                EntityElement entity = Configurations.Settings.Entities.GetAssembly(asm);
                return (entity != null) ? entity.ConnectionString : string.Empty;
            }
        }

        protected static DataProvider ProviderType
        {
            get
            {
                Assembly asm = Assembly.GetAssembly(typeof(T));
                EntityElement entity = Configurations.Settings.Entities.GetAssembly(asm);
                return (entity != null) ? entity.ProviderType : DataProvider.SqlServer;
            }
        }
    }
}
