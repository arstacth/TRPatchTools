using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace TRPatchTools
{
    /// <summary>
    /// Same rules as original TRPatch_Tool.exe, one sequential read per .pkg.
    /// .pkg → checksum / TOC.  .zip → inner files as type 1.
    /// Source files are listed in Directory.GetFiles order (original), which on NTFS
    /// matches ordinal names (char1, char10, char101…).
    /// </summary>
    internal static class FileListBuilder
    {
        const int BufSize = 1024 * 1024;

        public static void Write(string clientDir, string listName, string listPath, Action<int, int, string> progress)
        {
            string header = "<" + listName + ">";
            var hashSrc = new StringBuilder(256 * 1024);
            var body = new StringBuilder(256 * 1024);
            hashSrc.Append(header);
            body.Append(header);
            body.Append("\r\n");

            string[] paths = Directory.GetFiles(clientDir);
            var work = new List<string>(paths.Length);
            foreach (string path in paths)
            {
                string name = Path.GetFileName(path);
                if (name.Equals("filelist.txt", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (name.EndsWith(".pkg", StringComparison.OrdinalIgnoreCase) ||
                    name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    work.Add(path);
            }

            int total = Math.Max(1, work.Count);
            if (progress != null)
                progress(0, total, "");

            for (int i = 0; i < work.Count; i++)
            {
                string path = work[i];
                string name = Path.GetFileName(path);
                if (progress != null)
                    progress(i + 1, work.Count, name);
                if (name.EndsWith(".pkg", StringComparison.OrdinalIgnoreCase))
                {
                    string line = BuildPkgLine(path, name);
                    if (line != null)
                        AppendLine(hashSrc, body, line);
                }
                else
                {
                    BuildZipLines(path, hashSrc, body);
                }
            }

            using (var md5 = new MD5CryptoServiceProvider())
            {
                byte[] endHash = md5.ComputeHash(Encoding.ASCII.GetBytes(hashSrc.ToString()));
                body.Append("<end:");
                AppendHex(body, endHash);
                body.Append(">\r\n");
            }

            File.WriteAllText(listPath, body.ToString(), Encoding.ASCII);
        }

        static void AppendLine(StringBuilder hashSrc, StringBuilder body, string line)
        {
            hashSrc.Append(line);
            body.Append(line);
            body.Append("\r\n");
        }

        static string BuildPkgLine(string path, string name)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, BufSize, FileOptions.SequentialScan))
            {
                long length = fs.Length;
                if (length < 24)
                    return null;
                var hdr = new byte[24];
                if (fs.Read(hdr, 0, 24) < 24)
                    return null;
                int checksum = BitConverter.ToInt32(hdr, 0x10);
                int dataBegin = BitConverter.ToInt32(hdr, 0x14);
                if (dataBegin < 24 || dataBegin >= length)
                    return null;

                using (var fileMd5 = new MD5CryptoServiceProvider())
                using (var tocMd5 = new MD5CryptoServiceProvider())
                {
                    fileMd5.TransformBlock(hdr, 0, 24, null, 0);
                    var buf = new byte[BufSize];
                    long pos = 24;
                    while (pos < length)
                    {
                        int n = fs.Read(buf, 0, buf.Length);
                        if (n <= 0)
                            break;
                        int off = 0;
                        if (pos < dataBegin)
                        {
                            int before = (int)Math.Min(n, dataBegin - pos);
                            fileMd5.TransformBlock(buf, 0, before, null, 0);
                            off = before;
                            pos += before;
                        }
                        if (off < n)
                        {
                            int rest = n - off;
                            fileMd5.TransformBlock(buf, off, rest, null, 0);
                            tocMd5.TransformBlock(buf, off, rest, null, 0);
                            pos += rest;
                        }
                    }
                    fileMd5.TransformFinalBlock(new byte[0], 0, 0);
                    tocMd5.TransformFinalBlock(new byte[0], 0, 0);
                    long tocSize = length - dataBegin;
                    return string.Format("<{0}:{1},{1},{2},0,2,{3},{4},{5},{6}>",
                        name, length, ToHex(fileMd5.Hash), checksum, dataBegin, tocSize, ToHex(tocMd5.Hash));
                }
            }
        }

        static void BuildZipLines(string zipPath, StringBuilder hashSrc, StringBuilder body)
        {
            long zipLen = new FileInfo(zipPath).Length;
            using (ZipArchive zip = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in zip.Entries)
                {
                    if (string.IsNullOrEmpty(entry.Name))
                        continue;
                    string inner = Path.GetFileName(entry.FullName);
                    if (inner.Length == 0)
                        continue;
                    string md5 = HashZipEntry(entry);
                    AppendLine(hashSrc, body, string.Format("<{0}:{1},{2},{3},1,0,0,0,0,>",
                        inner, zipLen, entry.Length, md5));
                }
            }
        }

        static string HashZipEntry(ZipArchiveEntry entry)
        {
            using (var md5 = new MD5CryptoServiceProvider())
            using (Stream s = entry.Open())
            {
                var buf = new byte[BufSize];
                int n;
                while ((n = s.Read(buf, 0, buf.Length)) > 0)
                    md5.TransformBlock(buf, 0, n, null, 0);
                md5.TransformFinalBlock(new byte[0], 0, 0);
                return ToHex(md5.Hash);
            }
        }

        static string ToHex(byte[] hash)
        {
            var sb = new StringBuilder(hash.Length * 2);
            AppendHex(sb, hash);
            return sb.ToString();
        }

        static void AppendHex(StringBuilder sb, byte[] hash)
        {
            for (int i = 0; i < hash.Length; i++)
                sb.Append(hash[i].ToString("x2"));
        }
    }
}
