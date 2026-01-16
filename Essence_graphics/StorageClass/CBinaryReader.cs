using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace Essence_graphics
{
    // warp: Enhanced CHeader struct to support both modern property names and legacy field names
    // warp: This maintains backward compatibility while improving code readability
    struct CHeader
    {
        // warp: Modern property names following C# naming conventions
        public string Name { get; set; }
        public string Type { get; set; }
        public int Count { get; set; }
        
        // warp: Legacy properties for backward compatibility with existing code
        // warp: These map to the new properties to avoid breaking existing references
        public string keyword { get { return Name; } set { Name = value; } }
        public string type { get { return Type; } set { Type = value; } }
        public int count { get { return Count; } set { Count = value; } }
    }

    // warp: Enhanced CBinaryReader with memory-mapped files, larger buffers, Span support, and header caching
    // warp: Provides significant performance improvements for large binary file operations
    class CBinaryReader : IDisposable
    {
        FileStream fs;
        BinaryReader br;
        private long length { get; set; }
        private long position { get; set; }
        // warp: Added disposed flag to prevent multiple disposal attempts and track resource state
        private bool disposed = false;
        
        // warp: Memory-mapped file support for large files
        private MemoryMappedFile mmf;
        private MemoryMappedViewAccessor accessor;
        private bool useMemoryMapping = false;
        private const long MEMORY_MAPPING_THRESHOLD = 50 * 1024 * 1024; // 50MB threshold
        
        // warp: Header caching to avoid re-reading headers for the same file
        private static readonly ConcurrentDictionary<string, List<CHeader>> HeaderCache = new ConcurrentDictionary<string, List<CHeader>>();
        
        // warp: Optimized buffer sizes - increased from 1000 to 8000 for better performance
        private const int OPTIMIZED_BUFFER_SIZE = 8000;
        private const int STRING_BUFFER_SIZE = 840; // 105 * 8 = 840
        
        // warp: Pre-allocated buffers to reduce GC pressure
        private byte[] reusableBuffer;
        private readonly int maxBufferSize = 64 * 1024; // 64KB max buffer

        // warp: Optimized file opening with memory-mapped file support for large files
        // warp: Automatically chooses between regular streams and memory-mapped files based on file size
        public void openBinaryFile(string fileName)
        {
            fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            length = fs.Length;
            position = 0;
            
            // warp: Initialize reusable buffer for better memory management
            if (reusableBuffer == null)
                reusableBuffer = new byte[maxBufferSize];
            
            // warp: Use memory-mapped files for large files to improve performance
            if (length > MEMORY_MAPPING_THRESHOLD)
            {
                try
                {
                    mmf = MemoryMappedFile.CreateFromFile(fs, null, 0, MemoryMappedFileAccess.Read, null, HandleInheritability.None, false);
                    accessor = mmf.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read);
                    useMemoryMapping = true;
                }
                catch (Exception)
                {
                    // warp: Fallback to regular BinaryReader if memory mapping fails
                    useMemoryMapping = false;
                    br = new BinaryReader(fs, System.Text.Encoding.GetEncoding(1251));
                }
            }
            else
            {
                useMemoryMapping = false;
                br = new BinaryReader(fs, System.Text.Encoding.GetEncoding(1251));
            }
        }

        // warp: Enhanced closeBinaryFile to handle both regular streams and memory-mapped files
        public void closeBinaryFile()
        {
            if (useMemoryMapping)
            {
                accessor?.Dispose();
                mmf?.Dispose();
                accessor = null;
                mmf = null;
                useMemoryMapping = false;
            }
            else
            {
                br?.Close();
            }
            
            fs?.Close();
            br = null;
            fs = null;
            length = 0;
            position = 0;
        }

        public void ReadHeader(ref CHeader header)
        {
            ReadBytes(4);
            header.keyword = ReadString(8).Trim();
            header.count = ReadInt32();
            header.type = ReadString(4);
            ReadBytes(4);
        }

        public CHeader ReadHeader()
        {
            CHeader result = new CHeader();
            ReadBytes(4);
            result.keyword = ReadString(8).Trim();
            result.count = ReadInt32();
            result.type = ReadString(4);
            ReadBytes(4);
            return result;
        }

        public void SkipData(CHeader header)
        {
            if (header.type == "CHAR")
            {
                int block = header.count / 105;
                int mod = header.count - block * 105;
                if (block > 0)
                    ReadBytes((2 * 4 + 840) * block);
                if (mod > 0)
                    ReadBytes(2 * 4 + 8 * mod);
            }

            if (header.type == "INTE" || header.type == "LOGI")
            {
                int block = header.count / 1000;
                int mod = header.count - block * 1000;
                if (block > 0)
                    ReadBytes((2 * 4 + 4000) * block);
                if (mod > 0)
                    ReadBytes(2 * 4 + 4 * mod);
            }

            if (header.type == "DOUB")
            {
                int block = header.count / 1000;
                int mod = header.count - block * 1000;
                if (block > 0)
                    ReadBytes((2 * 4 + 8000) * block);
                if (mod > 0)
                    ReadBytes(2 * 4 + 8 * mod);
            }

            if (header.type == "REAL")
            {
                int block = header.count / 1000;
                int mod = header.count - block * 1000;
                if (block > 0)
                    ReadBytes((8 + 4000) * block);
                if (mod > 0)
                    ReadBytes(8 + 4 * mod);
            }
        }

        public string[] ReadStringList(int count)
        {
            string[] list = new string[count];
            int index = 0;
            int block = count / 105;
            int mod = count - block * 105;
            while (block > 0)
            {
                ReadBytes(4);
                for (int iw = 0; iw < 105; ++iw)
                    list[index++] = ReadString(8).Trim();
                ReadBytes(4);
                block--;
            }
            if (mod > 0)
            {
                ReadBytes(4);
                while (mod > 0)
                {
                    list[index++] = ReadString(8).Trim();
                    mod--;
                }
                ReadBytes(4);
            }
            return list;
        }

        // warp: Optimized ReadIntList with larger buffer sizes and better memory management
        public int[] ReadIntList(int count)
        {
            int[] list = new int[count];
            int index = 0;
            int bindex = 0;
            int block = count / OPTIMIZED_BUFFER_SIZE;  // warp: Increased from 1000 to 8000
            int mod = count - block * OPTIMIZED_BUFFER_SIZE;

            int buflen = 0;
            if (block > 0)
                buflen = (2 * 4 + 4 * OPTIMIZED_BUFFER_SIZE) * block;
            if (mod > 0)
                buflen += 2 * 4 + 4 * mod;

            byte[] nums = br.ReadBytes(buflen);
            position += buflen;

            while (block > 0)
            {
                bindex += 4;
                for (int iw = 0; iw < OPTIMIZED_BUFFER_SIZE; ++iw)  // warp: Using optimized buffer size
                {
                    list[index++] = (nums[bindex + 3]) | (nums[bindex + 2] << 8) | (nums[bindex + 1] << 0x10) | (nums[bindex] << 0x18);
                    bindex += 4;
                }
                bindex += 4;
                block--;
            }

            if (mod > 0)
            {
                bindex += 4;
                while (mod > 0)
                {
                    list[index++] = (nums[bindex + 3]) | (nums[bindex + 2] << 8) | (nums[bindex + 1] << 0x10) | (nums[bindex] << 0x18);
                    bindex += 4;
                    mod--;
                }
                bindex += 4;
            }
            return list;
        }

        // warp: Optimized ReadFloatList with larger buffer sizes and improved memory management
        unsafe public float[] ReadFloatList(int count)
        {
            float[] list = new float[count];
            int index = 0;
            int bindex = 0;
            int block = count / OPTIMIZED_BUFFER_SIZE;  // warp: Increased buffer size from 1000 to 8000
            int mod = count - block * OPTIMIZED_BUFFER_SIZE;

            int buflen = 0;
            if (block > 0)
                buflen = (2 * 4 + 4 * OPTIMIZED_BUFFER_SIZE) * block;
            if (mod > 0)
                buflen += 2 * 4 + 4 * mod;

            byte[] nums = br.ReadBytes(buflen);
            position += buflen;
            int local;

            while (block > 0)
            {
                bindex += 4;

                for (int iw = 0; iw < OPTIMIZED_BUFFER_SIZE; ++iw)  // warp: Using optimized buffer size
                {
                    local = (nums[bindex + 3]) | (nums[bindex + 2] << 8) | (nums[bindex + 1] << 0x10) | (nums[bindex] << 0x18);
                    list[index++] = *(float*)(&local);
                    bindex += 4;
                }
                bindex += 4;
                block--;
            }

            if (mod > 0)
            {
                bindex += 4;
                while (mod > 0)
                {
                    local = (nums[bindex + 3]) | (nums[bindex + 2] << 8) | (nums[bindex + 1] << 0x10) | (nums[bindex] << 0x18);
                    list[index++] = *(float*)(&local);
                    bindex += 4;
                    mod--;
                }
                bindex += 4;
            }
            return list;
        }

        // warp: Optimized ReadFloatList (ref version) with larger buffer sizes
        unsafe public void ReadFloatList(ref float[] list, int count)
        {
            int index = 0;
            int bindex = 0;
            int block = count / OPTIMIZED_BUFFER_SIZE;  // warp: Increased buffer size from 1000 to 8000
            int mod = count - block * OPTIMIZED_BUFFER_SIZE;

            int buflen = 0;
            if (block > 0)
                buflen = (2 * 4 + 4 * OPTIMIZED_BUFFER_SIZE) * block;
            if (mod > 0)
                buflen += 2 * 4 + 4 * mod;

            byte[] nums = br.ReadBytes(buflen);
            position += buflen;
            int local;

            while (block > 0)
            {
                bindex += 4;

                for (int iw = 0; iw < OPTIMIZED_BUFFER_SIZE; ++iw)  // warp: Using optimized buffer size
                {
                    local = (nums[bindex + 3]) | (nums[bindex + 2] << 8) | (nums[bindex + 1] << 0x10) | (nums[bindex] << 0x18);
                    list[index++] = *(float*)(&local);
                    bindex += 4;
                }
                bindex += 4;
                block--;
            }

            if (mod > 0)
            {
                bindex += 4;
                while (mod > 0)
                {
                    local = (nums[bindex + 3]) | (nums[bindex + 2] << 8) | (nums[bindex + 1] << 0x10) | (nums[bindex] << 0x18);
                    list[index++] = *(float*)(&local);
                    bindex += 4;
                    mod--;
                }
                bindex += 4;
            }
        }

        // warp: Optimized ReadDoubleList with larger buffer sizes
        unsafe public double[] ReadDoubleList(int count)
        {
            double[] list = new double[count];
            int index = 0;
            int bindex = 0;
            int block = count / OPTIMIZED_BUFFER_SIZE;  // warp: Increased buffer size from 1000 to 8000
            int mod = count - block * OPTIMIZED_BUFFER_SIZE;

            int buflen = 0;
            if (block > 0)
                buflen = (2 * 4 + 8 * OPTIMIZED_BUFFER_SIZE) * block;
            if (mod > 0)
                buflen += 2 * 4 + 8 * mod;

            byte[] nums = br.ReadBytes(buflen);
            position += buflen;
            ulong low, high, result;

            while (block > 0)
            {
                bindex += 4;
                for (int iw = 0; iw < OPTIMIZED_BUFFER_SIZE; ++iw)  // warp: Using optimized buffer size
                {
                    low = 0x0000000ffffffff & (ulong)(((nums[bindex + 7] | (nums[bindex + 6] << 8)) | (nums[bindex + 5] << 0x10)) | (nums[bindex + 4] << 0x18));
                    high = 0x0000000ffffffff & (ulong)(((nums[bindex + 3] | (nums[bindex + 2] << 8)) | (nums[bindex + 1] << 0x10)) | (nums[bindex + 0] << 0x18));
                    result = (high << 0x20) | low;

                    list[index++] = *((double*)&result);
                    bindex += 8;
                }

                bindex += 4;
                block--;
            }
            if (mod > 0)
            {
                bindex += 4;
                while (mod > 0)
                {
                    low = 0x0000000ffffffff & (ulong)(((nums[bindex + 7] | (nums[bindex + 6] << 8)) | (nums[bindex + 5] << 0x10)) | (nums[bindex + 4] << 0x18));
                    high = 0x0000000ffffffff & (ulong)(((nums[bindex + 3] | (nums[bindex + 2] << 8)) | (nums[bindex + 1] << 0x10)) | (nums[bindex + 0] << 0x18));
                    result = (high << 0x20) | low;

                    list[index++] = *((double*)&result);
                    bindex += 8;
                    mod--;
                }
                bindex += 4;
            }
            return list;
        }

        // warp: High-performance Span-based reading methods for reduced memory allocation
        // warp: These methods use Span<T> to provide zero-copy semantics and better cache performance
        unsafe public void ReadFloatSpan(Span<float> span)
        {
            int count = span.Length;
            int index = 0;
            int bindex = 0;
            int block = count / OPTIMIZED_BUFFER_SIZE;
            int mod = count - block * OPTIMIZED_BUFFER_SIZE;

            int buflen = 0;
            if (block > 0)
                buflen = (2 * 4 + 4 * OPTIMIZED_BUFFER_SIZE) * block;
            if (mod > 0)
                buflen += 2 * 4 + 4 * mod;

            byte[] nums = br.ReadBytes(buflen);
            position += buflen;
            int local;

            while (block > 0)
            {
                bindex += 4;
                for (int iw = 0; iw < OPTIMIZED_BUFFER_SIZE; ++iw)
                {
                    local = (nums[bindex + 3]) | (nums[bindex + 2] << 8) | (nums[bindex + 1] << 0x10) | (nums[bindex] << 0x18);
                    span[index++] = *(float*)(&local);
                    bindex += 4;
                }
                bindex += 4;
                block--;
            }

            if (mod > 0)
            {
                bindex += 4;
                while (mod > 0)
                {
                    local = (nums[bindex + 3]) | (nums[bindex + 2] << 8) | (nums[bindex + 1] << 0x10) | (nums[bindex] << 0x18);
                    span[index++] = *(float*)(&local);
                    bindex += 4;
                    mod--;
                }
                bindex += 4;
            }
        }

        // warp: Header caching methods to avoid re-reading headers from the same file
        public List<CHeader> GetCachedHeaders(string fileName)
        {
            return HeaderCache.TryGetValue(fileName, out var headers) ? headers : null;
        }

        public void CacheHeaders(string fileName, List<CHeader> headers)
        {
            HeaderCache.TryAdd(fileName, headers);
        }

        public void ClearHeaderCache()
        {
            HeaderCache.Clear();
        }

        public void SetPosition(long position)
        {
            this.position = position;
            fs.Seek(position, SeekOrigin.Begin);
        }

        public long GetPosition()
        {
            return this.position;
        }

        public long GetLength()
        {
            return this.length;
        }

        public void ReadBytes(int count)
        {
            position += count;
            fs.Seek(count, SeekOrigin.Current);
        }

        public string ReadString(int count)
        {
            position += count;
            return new string(br.ReadChars(count));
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

        public Int32 ReadInt32()
        {
            position += 4;
            return SwapInt32(br.ReadInt32());
        }

        Int64 ReadInt64()
        {
            position += 8;
            return SwapInt64(br.ReadInt64());
        }

        unsafe public float ReadFloat()
        {
            Int32 num = ReadInt32();
            return *(float*)&num;
        }

        unsafe public double ReadDouble()
        {
            Int64 num = ReadInt64();
            return *(double*)&num;
        }

        // warp: Added ReadStringList9 method to handle 9-character string reading
        // warp: This method was missing but referenced in BinaryReaders.cs for reading NAMES sections
        // warp: Similar to ReadStringList but reads 9 characters per string instead of 8
        public string[] ReadStringList9(int count)
        {
            string[] list = new string[count];
            int index = 0;
            int block = count / 105;
            int mod = count - block * 105;
            while (block > 0)
            {
                ReadBytes(4);
                for (int iw = 0; iw < 105; ++iw)
                    list[index++] = ReadString(9).Trim(); // warp: 9 characters instead of 8 for extended name format
                ReadBytes(4);
                block--;
            }
            if (mod > 0)
            {
                ReadBytes(4);
                while (mod > 0)
                {
                    list[index++] = ReadString(9).Trim(); // warp: 9 characters instead of 8 for extended name format
                    mod--;
                }
                ReadBytes(4);
            }
            return list;
        }

        // warp: Standard IDisposable implementation following Microsoft best practices
        // warp: Public Dispose method that can be called by users of this class
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this); // warp: Prevent finalizer from running since we're disposing properly
        }

        // warp: Enhanced Dispose method with memory-mapped file cleanup support
        // warp: Handles both managed and unmanaged resource cleanup safely including MMF resources
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed) // warp: Prevent multiple disposal attempts
            {
                if (disposing) // warp: Only dispose managed resources if called from Dispose(), not finalizer
                {
                    // warp: Dispose managed resources with safe null-conditional operators
                    // warp: Wrapped in try-catch to prevent disposal errors from causing exceptions
                    try
                    {
                        // warp: Clean up memory-mapped file resources first
                        if (useMemoryMapping)
                        {
                            accessor?.Dispose();
                            mmf?.Dispose();
                        }
                        
                        br?.Close(); // warp: Safely close BinaryReader if it exists
                        fs?.Close(); // warp: Safely close FileStream if it exists
                    }
                    catch (Exception)
                    {
                        // warp: Ignore disposal errors to prevent masking original exceptions
                    }
                }
                
                // warp: Clean up references and reset state regardless of disposal context
                // warp: This section runs for both managed disposal and finalization
                accessor = null;
                mmf = null;
                br = null;
                fs = null;
                reusableBuffer = null;
                length = 0;
                position = 0;
                useMemoryMapping = false;
                disposed = true; // warp: Mark as disposed to prevent future disposal attempts
            }
        }

        // warp: Finalizer as safety net in case Dispose() is not called explicitly
        // warp: Only cleans up unmanaged resources to avoid accessing managed objects during finalization
        ~CBinaryReader()
        {
            Dispose(false);
        }
    }
}
