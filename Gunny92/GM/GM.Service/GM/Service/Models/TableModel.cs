// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.TableModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using MvcPaging;
using SqlDataProvider.Data;
using System.Collections.Generic;

namespace GM.Service.Models
{
  public class TableModel
  {
    public TableInfo Info { get; set; }

    public List<TableDesignInfo> Designs { get; set; }

    public IPagedList<TableDesignInfo> DesignPages { get; set; }

    public TableModel()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
