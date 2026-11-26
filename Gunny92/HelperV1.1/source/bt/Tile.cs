// Decompiled with JetBrains decompiler
// Type: bt.Tile
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.Drawing;
using System.IO;

namespace bt
{
  internal class Tile
  {
    private int _bh;
    private int _bw;
    private byte[] _data;
    private bool _digable;
    private int _height;
    private Rectangle _rect;
    private int _width;

    public Tile(Bitmap bitmap, bool digable)
    {
      this._width = bitmap.Width;
      this._height = bitmap.Height;
      this._bw = this._width / 8 + 1;
      this._bh = this._height;
      this._data = new byte[this._bw * this._bh];
      this._digable = digable;
      for (int y = 0; y < bitmap.Height; ++y)
      {
        for (int x = 0; x < bitmap.Width; ++x)
        {
          byte num = bitmap.GetPixel(x, y).A <= (byte) 100 ? (byte) 0 : (byte) 1;
          this._data[y * this._bw + x / 8] = (byte) ((uint) this._data[y * this._bw + x / 8] | (uint) (byte) ((uint) num << 7 - x % 8));
        }
      }
      this._rect = new Rectangle(0, 0, this._width, this._height);
    }

    public Tile(string file, bool digable)
    {
      BinaryReader binaryReader = new BinaryReader((Stream) File.Open(file, FileMode.Open));
      this._width = binaryReader.ReadInt32();
      this._height = binaryReader.ReadInt32();
      this._bw = this._width / 8 + 1;
      this._bh = this._height;
      this._data = binaryReader.ReadBytes(this._bw * this._bh);
      this._digable = digable;
      this._rect = new Rectangle(0, 0, this._width, this._height);
      binaryReader.Close();
    }

    public Tile(byte[] data, int width, int height, bool digable)
    {
      this._data = data;
      this._width = width;
      this._height = height;
      this._digable = digable;
      this._bw = this._width / 8 + 1;
      this._bh = this._height;
      this._rect = new Rectangle(0, 0, this._width, this._height);
    }

    protected void Add(int x, int y, Tile tile)
    {
      byte[] data = tile._data;
      Rectangle bound = tile.Bound;
      bound.Offset(x, y);
      bound.Intersect(this._rect);
      if ((bound.Width == 0 ? 1 : (bound.Height == 0 ? 1 : 0)) != 0)
        return;
      bound.Offset(-x, -y);
      int num1 = bound.X / 8;
      int num2 = (bound.X + x) / 8;
      int y1 = bound.Y;
      int num3 = (int) Math.Floor((double) bound.Width / 8.0);
      int height = bound.Height;
      int num4 = bound.X % 8;
      int num5 = 0;
      for (int index1 = 0; index1 < height; ++index1)
      {
        num5 = 0;
        int num6 = 0;
        for (int index2 = 0; index2 < num3; ++index2)
        {
          int index3 = (index1 + y + y1) * this._bw + index2 + num2;
          int index4 = (index1 + y1) * tile._bw + index2 + num1;
          int num7 = (int) data[index4];
          int num8 = num7 >> num4;
          this._data[index3] = (byte) ((uint) this._data[index3] | (uint) (byte) num8);
          this._data[index3] = (byte) ((uint) this._data[index3] | (uint) (byte) num6);
          num6 = num7 << 8 - num4;
        }
      }
    }

    public Tile Clone() => new Tile(this._data.Clone() as byte[], this._width, this._height, this._digable);

    public void Dig(int cx, int cy, Tile surface, Tile border)
    {
      if ((!this._digable ? 1 : (surface == null ? 1 : 0)) != 0)
        return;
      this.Remove(cx - surface.Width / 2, cy - surface.Height / 2, surface);
      if (border == null)
        return;
      this.Add(cx - border.Width / 2, cy - border.Height / 2, surface);
    }

    public Point FindNotEmptyPoint(int x, int y, int h)
    {
      Point point;
      if ((x < 0 ? 1 : (x >= this._width ? 1 : 0)) == 0)
      {
        y = y < 0 ? 0 : y;
        h = y + h > this._height ? this._height - y : h;
        for (int index = 0; index < h; ++index)
        {
          if (!this.IsEmpty(x, y + index))
          {
            point = new Point(x, y + index);
            goto label_7;
          }
        }
      }
      point = new Point(-1, -1);
label_7:
      return point;
    }

    public bool IsEmpty(int x, int y)
    {
      bool flag;
      if ((x < 0 || x >= this._width ? 1 : (y < 0 ? 1 : (y >= this._height ? 1 : 0))) == 0)
      {
        byte num = (byte) (1 << 7 - x % 8);
        flag = ((int) this._data[y * this._width + x / 8] & (int) num) == 0;
      }
      else
        flag = true;
      return flag;
    }

    public bool IsRectangleEmptyQuick(Rectangle rect)
    {
      rect.Intersect(this._rect);
      return this.IsEmpty(rect.Right, rect.Bottom) && this.IsEmpty(rect.Left, rect.Bottom) && this.IsEmpty(rect.Right, rect.Top) && this.IsEmpty(rect.Left, rect.Top);
    }

    public bool IsYLineEmtpy(int x, int y, int h)
    {
      bool flag;
      if ((x < 0 ? 1 : (x >= this._width ? 1 : 0)) == 0)
      {
        y = y < 0 ? 0 : y;
        h = y + h > this._height ? this._height - y : h;
        for (int index = 0; index < h; ++index)
        {
          if (!this.IsEmpty(x, y + index))
          {
            flag = false;
            goto label_7;
          }
        }
      }
      flag = true;
label_7:
      return flag;
    }

    protected void Remove(int x, int y, Tile tile)
    {
      byte[] data = tile._data;
      Rectangle bound = tile.Bound;
      bound.Offset(x, y);
      bound.Intersect(this._rect);
      if ((bound.Width == 0 ? 1 : (bound.Height == 0 ? 1 : 0)) != 0)
        return;
      bound.Offset(-x, -y);
      int num1 = bound.X / 8;
      int num2 = (bound.X + x) / 8;
      int y1 = bound.Y;
      int num3 = (int) Math.Floor((double) bound.Width / 8.0);
      int height = bound.Height;
      int num4 = bound.X % 8;
      int num5 = 0;
      for (int index1 = 0; index1 < height; ++index1)
      {
        num5 = 0;
        int num6 = 0;
        for (int index2 = 0; index2 < num3; ++index2)
        {
          int index3 = (index1 + y + y1) * this._bw + index2 + num2;
          int index4 = (index1 + y1) * tile._bw + index2 + num1;
          int num7 = (int) data[index4];
          int num8 = num7 >> num4;
          int num9 = (int) this._data[index3];
          int num10 = num9 & ~(num9 & num8);
          if (num6 != 0)
            num10 &= ~(num10 & num6);
          this._data[index3] = (byte) num10;
          num6 = num7 << 8 - num4;
        }
      }
    }

    public Bitmap ToBitmap()
    {
      Bitmap bitmap = new Bitmap(this._width, this._height);
      for (int y = 0; y < this._height; ++y)
      {
        for (int x = 0; x < this._width; ++x)
        {
          int num1 = x / 8;
          byte num2 = (byte) (1 << 7 - x % 8);
          if (((int) this._data[y * this._bw + num1] & (int) num2) == 0)
            bitmap.SetPixel(x, y, Color.FromArgb(0, 0, 0, 0));
          else
            bitmap.SetPixel(x, y, Color.FromArgb((int) byte.MaxValue, 0, 0, 0));
        }
      }
      return bitmap;
    }

    public Rectangle Bound => this._rect;

    public byte[] Data => this._data;

    public int Height => this._height;

    public int Width => this._width;
  }
}
