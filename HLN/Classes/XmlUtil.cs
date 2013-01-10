using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Globalization;

namespace HLN.Classes
{
    class XmlUtil
    {
        public static void SetValue(XElement parentElem, string subElemName, object value)
        {
            XElement subElem = parentElem.Element(subElemName);
            if (subElem != null)
            {
                subElem.SetValue(value);
            }
            else
            {
                subElem = new XElement(subElemName, value);
                parentElem.Add(subElem);
            }
        }

        public static string GetValue(XElement parentElem, string subElemName, string defaultVal = "")
        {            
            XElement subElem = parentElem.Element(subElemName);
            if (subElem != null)
            {
                return subElem.Value;
            }
            else
            {
                return defaultVal;
            }
        }

        public static int GetIntValue(XElement parentElem, string subElemName, int defaultVal = 0)
        {
            string value = XmlUtil.GetValue(parentElem, subElemName);
            return (value == "" ? defaultVal : Convert.ToInt32(value));
        }

        public static Double GetDoubleValue(XElement parentElem, string subElemName, Double defaultVal = 0)
        {
            string value = XmlUtil.GetValue(parentElem, subElemName);
            return (value == "" ? defaultVal : Convert.ToDouble(value));
        }

        public static DateTime GetDateValue(XElement parentElem, string subElemName)
        {          
            string value = XmlUtil.GetValue(parentElem, subElemName);
            return (value == "" ? DateTime.Now.Date : Utils.StringToDateTime(value));
        }

        public static bool GetBoolValue(XElement parentElem, string subElemName, bool defaultVal = false)
        {
            string value = XmlUtil.GetValue(parentElem, subElemName);
            return (value == "" ? defaultVal : (value == "true" ? true : false));
        }

        public static List<String> GetValueSplit(XElement parentElem, string subElemName, char seperator)
        {
            string value = XmlUtil.GetValue(parentElem, subElemName);
            return (value == "" ? new List<string>() : value.Split(',').ToList());
        }
        
    }
}