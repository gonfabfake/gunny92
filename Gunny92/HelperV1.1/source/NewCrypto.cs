using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDTank_Helper
{
    public static class NewCrypto
    {
        private const string Flag = "^_^";

        public static byte[] Decry(byte[] data)
        {
            if (!IsEncrypted(data))
            {
                return data;
            }

            using (MemoryStream ms = new MemoryStream(data))
            {
                BinaryReader reader = new BinaryReader(ms);

                string flag = ReadAS3String(reader);

                byte[] loc4 = reader.ReadBytes(16);

                byte loc5 = (byte)~reader.ReadByte();

                byte[] loc3 = reader.ReadBytes((int)(ms.Length - ms.Position));

                using (MemoryStream result = new MemoryStream())
                {
                    result.Write(loc4, 0, loc4.Length);
                    result.WriteByte(loc5);
                    result.Write(loc3, 0, loc3.Length);
                    return result.ToArray();
                }
            }
        }

        public static bool IsEncrypted(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                BinaryReader reader = new BinaryReader(ms);
                try
                {
                    string flag = ReadAS3String(reader);
                    return flag == Flag;
                }
                catch
                {
                    return false;
                }
            }
        }

        private static string ReadAS3String(BinaryReader reader)
        {
            ushort length = (ushort)((reader.ReadByte() << 8) | reader.ReadByte());
            byte[] strBytes = reader.ReadBytes(length);
            return Encoding.UTF8.GetString(strBytes);
        }
    }
}
