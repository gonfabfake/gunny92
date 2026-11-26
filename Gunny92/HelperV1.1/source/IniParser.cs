// Decompiled with JetBrains decompiler
// Type: IniParser
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.Collections;
using System.IO;

public class IniParser
{
  private Hashtable keyPairs = new Hashtable();
  private string iniFilePath;

  public IniParser(string iniPath)
  {
    TextReader textReader = (TextReader) null;
    string str1 = (string) null;
    this.iniFilePath = iniPath;
    if (!File.Exists(iniPath))
      throw new FileNotFoundException("Unable to locate " + iniPath);
    try
    {
      textReader = (TextReader) new StreamReader(iniPath);
      for (string str2 = textReader.ReadLine(); str2 != null; str2 = textReader.ReadLine())
      {
        string str3 = str2.Trim();
        if (str3 != "")
        {
          if ((!str3.StartsWith("[") ? 1 : (!str3.EndsWith("]") ? 1 : 0)) == 0)
          {
            str1 = str3.Substring(1, str3.Length - 2);
          }
          else
          {
            string[] strArray = str3.Split(new char[1]
            {
              '='
            }, 2);
            string str4 = (string) null;
            if (str1 == null)
              str1 = "ROOT";
            IniParser.SectionPair sectionPair;
            sectionPair.Section = str1;
            sectionPair.Key = strArray[0];
            if (strArray.Length > 1)
              str4 = strArray[1];
            this.keyPairs.Add((object) sectionPair, (object) str4);
          }
        }
      }
    }
    catch (Exception ex)
    {
      throw ex;
    }
    finally
    {
      textReader?.Close();
    }
  }

  public string GetSetting(string sectionName, string settingName)
  {
    IniParser.SectionPair sectionPair;
    sectionPair.Section = sectionName;
    sectionPair.Key = settingName;
    return (string) this.keyPairs[(object) sectionPair];
  }

  public string[] EnumSection(string sectionName)
  {
    ArrayList arrayList = new ArrayList();
    foreach (IniParser.SectionPair key in (IEnumerable) this.keyPairs.Keys)
    {
      if (key.Section == sectionName)
        arrayList.Add((object) key.Key);
    }
    return (string[]) arrayList.ToArray(typeof (string));
  }

  public void AddSetting(string sectionName, string settingName, string settingValue)
  {
    IniParser.SectionPair sectionPair;
    sectionPair.Section = sectionName;
    sectionPair.Key = settingName;
    if (this.keyPairs.ContainsKey((object) sectionPair))
      this.keyPairs.Remove((object) sectionPair);
    this.keyPairs.Add((object) sectionPair, (object) settingValue);
  }

  public void AddSetting(string sectionName, string settingName) => this.AddSetting(sectionName, settingName, (string) null);

  public void DeleteSetting(string sectionName, string settingName)
  {
    IniParser.SectionPair sectionPair;
    sectionPair.Section = sectionName;
    sectionPair.Key = settingName;
    if (!this.keyPairs.ContainsKey((object) sectionPair))
      return;
    this.keyPairs.Remove((object) sectionPair);
  }

  public void SaveSettings(string newFilePath)
  {
    ArrayList arrayList = new ArrayList();
    string str1 = "";
    foreach (IniParser.SectionPair key in (IEnumerable) this.keyPairs.Keys)
    {
      if (!arrayList.Contains((object) key.Section))
        arrayList.Add((object) key.Section);
    }
    foreach (string str2 in arrayList)
    {
      str1 = str1 + "[" + str2 + "]\r\n";
      foreach (IniParser.SectionPair key in (IEnumerable) this.keyPairs.Keys)
      {
        if (key.Section == str2)
        {
          string str3 = (string) this.keyPairs[(object) key];
          if (str3 != null)
            str3 = "=" + str3;
          str1 = str1 + key.Key + str3 + "\r\n";
        }
      }
      str1 += "\r\n";
    }
    try
    {
      TextWriter textWriter = (TextWriter) new StreamWriter(newFilePath);
      textWriter.Write(str1);
      textWriter.Close();
    }
    catch (Exception ex)
    {
      throw ex;
    }
  }

  public void SaveSettings() => this.SaveSettings(this.iniFilePath);

  private struct SectionPair
  {
    public string Section;
    public string Key;
  }
}
