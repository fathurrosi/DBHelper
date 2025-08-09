using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Reflection;

namespace DataAccessLayer
{

    public class Configurations
    {
        public readonly static CustomSection Settings = CustomSection.GetSection();
    }

    public class CustomSection : ConfigurationSection
    {
        public static CustomSection GetSection()
        {

            return ConfigurationManager.GetSection("DBHelper") as CustomSection;
        }

        [ConfigurationProperty("Entities", IsRequired = true)]
        public EntitiesElement Entities
        {
            get
            {
                return (EntitiesElement)base["Entities"];
            }
        }

        [ConfigurationProperty("Default", IsRequired = true)]
        public DefaultElement Default
        {
            get
            {
                return (DefaultElement)base["Default"];
            }
        }
    }

    public class DefaultElement : ConfigurationElement
    {
        [ConfigurationProperty("applicationName", IsRequired = true, IsKey = true)]
        public string ApplicationName
        {
            get
            {
                return base["applicationName"] as string;
            }
            set
            {
                base["applicationName"] = value;
            }
        }

        [ConfigurationProperty("connectionStringName", IsRequired = true)]
        public string ConnectionStringName
        {
            get
            {
                return base["connectionStringName"] as string;
            }
            set
            {
                base["connectionStringName"] = value;
            }
        }

        public string ConnectionString
        {
            get
            {
                string connStringName = (string.IsNullOrEmpty(this.ConnectionStringName)) ? Configurations.Settings.Default.ConnectionStringName : this.ConnectionStringName;
                return ConfigurationManager.ConnectionStrings[connStringName].ConnectionString;
            }
        }

        public DataProvider ProviderType
        {
            get
            {
                string connStringName = (string.IsNullOrEmpty(this.ConnectionStringName)) ? Configurations.Settings.Default.ConnectionStringName : this.ConnectionStringName;
                string providerName = ConfigurationManager.ConnectionStrings[connStringName].ProviderName;
                DataProvider dataProvider;
                switch (providerName)
                {
                    case "System.Data.OleDb":
                        dataProvider = DataProvider.OleDb;
                        break;
                    case "System.Data.SqlClient":
                        dataProvider = DataProvider.SqlServer;
                        break;
                    case "System.Data.Odbc":
                        dataProvider = DataProvider.Odbc;
                        break;
                    case "MySql.Data.MySqlClient":
                        dataProvider = DataProvider.MySql;
                        break;
                    default:
                        dataProvider = DataProvider.SqlServer;
                        break;
                }
                return dataProvider;
            }
        }
    }

    public class EntitiesElement : ConfigurationElementCollection
    {
        protected override ConfigurationElement CreateNewElement()
        {
            return new EntityElement();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((EntityElement)element).Assembly;
        }

        public EntityElement GetAssembly(Assembly asm)
        {
            string assembly = asm.FullName.Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries)[0];
            return ((EntityElement)BaseGet(assembly));
        }

        public EntityElement this[int index]
        {
            get { return (EntityElement)BaseGet(index); }
            set
            {
                if (BaseGet(index) != null)
                    BaseRemoveAt(index);
                BaseAdd(index, value);
            }
        }
    }

    public class EntityElement : ConfigurationElement
    {
        [ConfigurationProperty("assembly", IsKey = true, IsRequired = true)]
        public string Assembly
        {
            get { return (string)base["assembly"]; }
            set { base["assembly"] = value; }
        }

        [ConfigurationProperty("connectionStringName", IsRequired = true)]
        public string ConnectionStringName
        {
            get
            {
                return base["connectionStringName"] as string;
            }
            set
            {
                base["connectionStringName"] = value;
            }
        }

        public string ConnectionString
        {
            get
            {
                string connStringName = (string.IsNullOrEmpty(this.ConnectionStringName)) ? Configurations.Settings.Default.ConnectionStringName : this.ConnectionStringName;
                return ConfigurationManager.ConnectionStrings[connStringName].ConnectionString;
            }
        }

        public DataProvider ProviderType
        {
            get
            {
                string connStringName = (string.IsNullOrEmpty(this.ConnectionStringName)) ? Configurations.Settings.Default.ConnectionStringName : this.ConnectionStringName;
                string providerName = ConfigurationManager.ConnectionStrings[connStringName].ProviderName;
                DataProvider dataProvider;
                switch (providerName)
                {
                    case "System.Data.OleDb":
                        dataProvider = DataProvider.OleDb;
                        break;
                    case "System.Data.SqlClient":
                        dataProvider = DataProvider.SqlServer;
                        break;
                    case "System.Data.Odbc":
                        dataProvider = DataProvider.Odbc;
                        break;
                    case "MySql.Data.MySqlClient":
                        dataProvider = DataProvider.MySql;
                        break;
                    default:
                        dataProvider = DataProvider.SqlServer;
                        break;
                }
                return dataProvider;
            }
        }
    }
}
