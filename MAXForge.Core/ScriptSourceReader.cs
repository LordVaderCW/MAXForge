using System;
using System.IO;
using System.Text;

namespace MAXForge.Core
{
    public sealed class LoadedScriptSource
    {
        public string FullPath { get; internal set; }
        public string Text { get; internal set; }
        public string EncodingName { get; internal set; }
        public ProjectSources Sources { get; internal set; }
    }

    /// <summary>Reads source as data only, preserving decoded text and line endings.</summary>
    public static class ScriptSourceReader
    {
        public static LoadedScriptSource Read(string path)
        {
            string fullPath = Path.GetFullPath(path);
            string extension = Path.GetExtension(fullPath);
            if (!String.Equals(extension, ".ms", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(extension, ".mcr", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Choose a .ms or .mcr source file.");
            byte[] data;
            using (FileStream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length > 16 * 1024 * 1024) throw new InvalidDataException("Source files larger than 16 MB are not supported by this editor workflow.");
                data = new byte[(int)stream.Length];
                int offset = 0;
                while (offset < data.Length)
                {
                    int read = stream.Read(data, offset, data.Length - offset);
                    if (read == 0) throw new EndOfStreamException("The source file changed while being read.");
                    offset += read;
                }
            }
            Encoding encoding = new UTF8Encoding(false, true);
            string name = "UTF-8";
            int skip = 0;
            if (Starts(data, new byte[] { 0xff, 0xfe, 0, 0 })) { encoding = new UTF32Encoding(false, false, true); skip = 4; name = "UTF-32 LE"; }
            else if (Starts(data, new byte[] { 0, 0, 0xfe, 0xff })) { encoding = new UTF32Encoding(true, false, true); skip = 4; name = "UTF-32 BE"; }
            else if (Starts(data, new byte[] { 0xff, 0xfe })) { encoding = new UnicodeEncoding(false, false, true); skip = 2; name = "UTF-16 LE"; }
            else if (Starts(data, new byte[] { 0xfe, 0xff })) { encoding = new UnicodeEncoding(true, false, true); skip = 2; name = "UTF-16 BE"; }
            else if (Starts(data, new byte[] { 0xef, 0xbb, 0xbf })) skip = 3;
            string text;
            try { text = encoding.GetString(data, skip, data.Length - skip); }
            catch (DecoderFallbackException)
            {
                if (skip != 0) throw new InvalidDataException("The source file contains invalid Unicode for its byte-order mark.");
                text = Encoding.GetEncoding(1252, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback).GetString(data);
                name = "Windows-1252 (legacy fallback; verify non-ASCII text)";
            }
            if (text.IndexOf('\0') >= 0) throw new InvalidDataException("The file contains NUL characters. Binary/encrypted scripts and Unicode without a byte-order mark are not supported.");
            return new LoadedScriptSource { FullPath = fullPath, Text = text, EncodingName = name };
        }
        private static bool Starts(byte[] data, byte[] prefix)
        {
            if (data.Length < prefix.Length) return false;
            for (int i = 0; i < prefix.Length; i++) if (data[i] != prefix[i]) return false;
            return true;
        }
    }
}
