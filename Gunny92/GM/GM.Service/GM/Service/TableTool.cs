// Decompiled with JetBrains decompiler
// Type: GM.Service.TableTool
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GM.Service
{
  public class TableTool
  {
    public static string BuildHeaderVar(string[] keys, List<TableDesignInfo> designs)
    {
      string str = "";
      foreach (TableDesignInfo design in designs)
      {
        if (((IEnumerable<string>) keys).Contains<string>(design.Name))
        {
          str = str + TableTool.GetDataType(design.Type) + " " + TableTool.LowerFirstChar(design.Name);
          if (keys.Length > 1)
            str += ", ";
        }
      }
      return keys.Length <= 1 ? str : str.Substring(0, str.Length - 2);
    }

    public static string BuildWhere(string[] keys)
    {
      string str = "";
      foreach (string key in keys)
      {
        str = str + "[" + key + "] = @" + key;
        if (keys.Length > 1)
          str += " AND ";
      }
      return keys.Length <= 1 ? str : str.Substring(0, str.Length - 5);
    }

    public static string LowerFirstChar(string str) => str.Length != 2 ? str.Substring(0, 1).ToLower() + str.Substring(1) : str.ToLower();

    public static string[] SplitWhitespace(string input)
    {
      char[] chArray = new char[2]{ ' ', '\t' };
      return input.Split(chArray);
    }

    public static string GetDataType(string type)
    {
      if (type.Contains("nvarchar"))
        type = "nvarchar";
      if (type.Contains("numeric"))
        type = "numeric";
      string str = type;
      return str == "numeric" ? "decimal" : (str == "datetime" ? "DateTime" : (str == "bit" ? "bool" : (str == "nvarchar" ? "string" : type)));
    }

    public static string GetDefaultValue(string type)
    {
      type = type.Contains("nvarchar") ? "nvarchar" : type;
      string str = type;
      return str == "datetime" ? "getdate()" : (str == "nvarchar" ? "N''" : "(0)");
    }

    public static string GetValue(string type, string value)
    {
      type = type.Contains("varbinary") ? "varbinary" : type;
      string str = type;
      return str == "int" ? value : (str == "datetime" ? (!string.IsNullOrEmpty(value) ? "CAST(N'" + DateTime.Parse(value).ToString("yyyy-MM-dd HH:mm:ss") + "' AS DateTime)" : "NULL") : (str == "varbinary" ? "0x" + value : "N'" + value.Replace("'", "''") + "'"));
    }

    public static string PlusNumber(string number, int max) => !string.IsNullOrEmpty(number) ? (int.Parse(number) + max).ToString() : number;

    public static string PlusActiveNumber(string code, int max)
    {
      string str;
      if (!TableTool.IsActiveNumber(code))
      {
        str = code == null ? "" : code;
      }
      else
      {
        string[] strArray = code.Split('-');
        int num = int.Parse(strArray[2]) + max;
        str = strArray[0] + "-" + strArray[1] + "-" + (object) num;
      }
      return str;
    }

    public static bool IsActiveNumber(string code)
    {
      bool flag;
      if (string.IsNullOrEmpty(code))
        flag = false;
      else
        flag = code.Split('-').Length == 3;
      return flag;
    }

    public TableTool()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
