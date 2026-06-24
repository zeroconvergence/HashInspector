using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Algorithms
{
    public class Crc32Strategy : IHashStrategy
    {
        public string Name => "CRC32";
        private static readonly uint[] CrcTable = GenerateCrcTable();

        public string ComputeHash(string filePath)
        {
            uint crc = 0xFFFFFFFF;

            using (var stream = File.OpenRead(filePath))
            {
                byte[] buffer = new byte[65536]; 
                int bytesRead;
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    for (int i = 0; i < bytesRead; i++)
                    {
                        byte index = (byte)((crc ^ buffer[i]) & 0xFF);
                        crc = (crc >> 8) ^ CrcTable[index];
                    }
                }
            }

            return (crc ^ 0xFFFFFFFF).ToString("x8");
        }

        private static uint[] GenerateCrcTable()
        {
            uint[] table = new uint[256];
            const uint poly = 0xEDB88320;

            for (uint i = 0; i < 256; i++)
            {
                uint temp = i;
                for (int j = 0; j < 8; j++)
                {
                    if ((temp & 1) == 1)
                        temp = (temp >> 1) ^ poly;
                    else
                        temp >>= 1;
                }
                table[i] = temp;
            }
            return table;
        }
    }
}
