using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace Essence_graphics
{
    class CBinaryWriter
    {
        FileStream fs;
        BinaryWriter bw;
        private long length { get; set; }
        private long position { get; set; }
        char[] trash = new char[4] { (char)0, (char)0, (char)0, (char)16 };

        public void openBinaryFile(string fileName)
        {
            fs = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.Read);
            bw = new BinaryWriter(fs, System.Text.Encoding.GetEncoding(1251));
            length = fs.Length;
            position = 0;
        }

        public void closeBinaryFile()
        {
            bw.Close();
            fs.Close();
            length = 0;
            position = 0;
        }

        public void WriteHeader(CHeader header)
        {
            WriteTrash();
            WriteString(header.Name);
            WriteInt32((Int32)header.Count);
            WriteString(header.Type, 4);
            WriteTrash();
        }

        public void WriteHeader(string Name, int count, string type)
        {
            WriteTrash();
            WriteString(Name);
            WriteInt32(count);
            WriteString(type, 4);
            WriteTrash();
        }

        void WriteTrash()
        {
            bw.Write(trash);   
        }

        void WriteString(string str, int Length)
        {
            if (str == null) str = "    ";
            while (str.Length < Length)
                str = str + " ";
            bw.Write(str.ToCharArray());
        }

        void WriteString(string str)
        {
            while (str.Length < 8)
                str = str + " ";
            bw.Write(str.ToCharArray());
        }

        public void WriteStringList(string[] str)
        {
            int index = 0;
            int block = str.Length / 105;
            int mod = str.Length - block * 105;
            
            while (block > 0)
            {
                WriteInt32(105 * 8);
                for (int iw = 0; iw < 105; ++iw)
                    WriteString(str[index++], 8);
                WriteInt32(105 * 8);
                block--;
            }
            if (mod > 0)
            {
                int tmp = mod;
                WriteInt32(tmp * 8);
                while (mod > 0)
                {
                    WriteString(str[index++], 8);
                    mod--;
                }
                WriteInt32(tmp * 8);
            }
        }

        public void WriteIntList(int[] array)
        {
            int index = 0;
            int block = array.Length / 1000;
            int mod = array.Length - block * 1000;

            while (block > 0)
            {
                WriteInt32(1000*4);
                for (int iw = 0; iw < 1000; ++iw)
                    WriteInt32(array[index++]);
                WriteInt32(1000*4);
                block--;
            }

            if (mod > 0)
            {
                int tmp = mod * 4;
                WriteInt32(tmp);
                while (mod > 0)
                {
                    WriteInt32(array[index++]);
                    mod--;
                }
                WriteInt32(tmp);
            }
        }
        
        public void WriteFloatList(float[] array)
        {
            int index = 0;
            int block = array.Length / 1000;
            int mod = array.Length - block * 1000;
            
            while (block > 0)
            {
                WriteInt32(1000*4);

                for (int iw = 0; iw < 1000; ++iw)
                    WriteFloat(array[index++]);
                WriteInt32(1000 * 4);
                block--;
            }

            if (mod > 0)
            {
                int tmp = mod * 4;
                WriteInt32(tmp);
                while (mod > 0)
                {
                    WriteFloat(array[index++]);
                    mod--;
                }
                WriteInt32(tmp);
            }
        }

        public void WriteDoubleList(double[] array)
        {
            int index = 0;
            int block = array.Length / 1000;
            int mod = array.Length - block * 1000;

            while (block > 0)
            {
                WriteInt32(1000 * 8);
                for (int iw = 0; iw < 1000; ++iw)
                    WriteDouble(array[index++]);
                WriteInt32(1000 * 8);
                block--;
            }
            if (mod > 0)
            {
                int tmp = mod * 8;
                WriteInt32(tmp);
                while (mod > 0)
                {
                    WriteDouble(array[index++]);
                    mod--;
                }
                WriteInt32(tmp);
            }
        }

        public void WriteDoubleList(float[] array)
        {
            int index = 0;
            int block = array.Length / 1000;
            int mod = array.Length - block * 1000;

            while (block > 0)
            {
                WriteInt32(1000 * 8);
                for (int iw = 0; iw < 1000; ++iw)
                    WriteDouble((double)array[index++]);
                WriteInt32(1000 * 8);
                block--;
            }
            if (mod > 0)
            {
                int tmp = mod * 8;
                WriteInt32(tmp);
                while (mod > 0)
                {
                    WriteDouble((double)array[index++]);
                    mod--;
                }
                WriteInt32(tmp);
            }
        }

        Int16 SwapInt16(short value)
        {
            return (short)(((value & 0xff) << 8) | ((value >> 8) & 0xff));
        }

        Int32 SwapInt32(int value)
        {
            return (int)(((SwapInt16((short)value) & 0xffff) << 0x10) | (SwapInt16((short)(value >> 0x10)) & 0xffff));
        }

        Int64 SwapInt64(long value)
        {
            return (Int64)(((SwapInt32((int)value) & 0xffffffffL) << 0x20) | (SwapInt32((int)(value >> 0x20)) & 0xffffffffL));
        }

        void WriteInt32(Int32 num)
        {
            bw.Write(SwapInt32(num));
        }

        void WriteInt64(Int64 num)
        {
            bw.Write(SwapInt64(num));
        }

        unsafe void WriteFloat(float num)
        {
            Int32 Num = SwapInt32(*(Int32*)&num);
            bw.Write(Num);
        }

        unsafe void WriteDouble(double num)
        {
            Int64 Num = SwapInt64(*(Int64*)&num);
            bw.Write(Num);
        }
    }
}
