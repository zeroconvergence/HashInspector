using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
    
namespace HashInspectorApp.Algorithms
{
    public class Sha3Strategy : IHashStrategy
    {
        public string Name => "SHA3-256";

        public string ComputeHash(string filePath)
        {
            var digest = new Sha3Digest(256);

            using (var stream = File.OpenRead(filePath))
            {
                byte[] buffer = new byte[65536];
                int bytesRead;
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    digest.BlockUpdate(buffer, 0, bytesRead);
                }
            }

            byte[] result = new byte[digest.GetDigestSize()];
            digest.DoFinal(result, 0);

            return BitConverter.ToString(result).Replace("-", "").ToLowerInvariant();
        }
    }
}
