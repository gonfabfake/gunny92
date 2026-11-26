// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.BallInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class BallInfo
  {
    public int ID { set; get; }

    public string Name { set; get; }

    public string Crater { set; get; }

    public int AttackResponse { set; get; }

    public double Power { set; get; }

    public int Radii { set; get; }

    public int Amount { set; get; }

    public string FlyingPartical { set; get; }

    public string BombPartical { set; get; }

    public bool IsSpin { set; get; }

    public int Mass { set; get; }

    public double SpinVA { set; get; }

    public int SpinV { set; get; }

    public int Wind { set; get; }

    public int DragIndex { set; get; }

    public int Weight { set; get; }

    public bool Shake { set; get; }

    public int Delay { set; get; }

    public string ShootSound { get; set; }

    public string BombSound { get; set; }

    public int ActionType { get; set; }

    public bool HasTunnel { get; set; }

    public bool IsSpecial()
    {
      switch (this.ID)
      {
        case 1:
        case 3:
        case 5:
        case 16:
        case 59:
        case 64:
        case 97:
        case 98:
        case 110:
        case 117:
        case 10001:
        case 10002:
        case 10003:
        case 10004:
        case 10005:
        case 10006:
        case 10007:
        case 10008:
        case 10009:
        case 10010:
        case 10011:
        case 10012:
        case 10013:
        case 10014:
        case 10015:
        case 10016:
        case 10017:
        case 10018:
        case 10019:
        case 10020:
          return true;
        default:
          return false;
      }
    }
  }
}
