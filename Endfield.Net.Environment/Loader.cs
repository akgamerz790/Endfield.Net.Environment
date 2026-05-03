using System;

namespace Endfield.Net.Environment.Loader
{
    class Read
    {
        private static async Task<string> LoadFile(string _FilePath)
        {
            if (File.Exists(_FilePath))
            {
                string ENV_DATA = File.ReadAllText(_FilePath);
                return ENV_DATA;
            }
            else
            {
                throw new Exception("[!] File Doesn't exists or the supplied path is wrong!");
            }
        }

        public static async Task GetVariables()
        {
            
        }
    }
}