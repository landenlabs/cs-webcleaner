using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using System.Threading;
using System.Text.RegularExpressions;

namespace WebCleanerNS
{
#if false
    /// <summary>
    /// Directory routines.
    ///
    /// // ------ Get File List ------
    /// DirItem dirItem = GetDirItem();
    /// string[] files = GetFileList(dirItem, @"pub\", false);
    ///
    /// 
    /// // ------ Get full file tree(hierarchy)  ------
    /// DirItem dirItem = GetDirItem();
    /// string[] fileTree = GetFileTree(dirItem, @"pub\");
    /// foreach (string fileParts in fileTree)
    /// {
    ///      string[] fileParts = path.Split('|');
    ///      //  fileParts[0] = fullFilePath
    ///      //  fileParts[1] = size
    ///      //  fileParts[2] = date
    /// }
    /// 
    /// Author: Dennis Lang - 2011
    /// https://landenlabs.com/
    /// </summary>
    class DirUtil  
    {
        public class DirItem
        {
            public bool m_abort = false;
            public List<string> m_fileList = new List<string>();
        };

        /// <summary>
        /// Create Dir info object
        /// </summary>
        /// <returns></returns>
        static public DirItem GetDirItem()
        {
            return new DirItem();
        }


        /// <summary>
        /// Fetch list of files from baseDir. 
        /// </summary>
        /// <param name="baseDir">base directory</param>
        /// <returns></returns>
        static public FileInfo[] GetFileList(DirItem dirItem, string baseDir)
        {
            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(baseDir);
                return dirInfo.GetFiles();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    
        /// <summary>
        /// Fetch full file tree (hierarchy) from FTP site starting as baseDir.
        /// </summary>
        /// <param name="dirItem">Connectino info</param>
        /// <param name="baseDir">base directory</param>
        static public void GetFileTree(DirItem dirItem, string baseDir)
        {
            Queue<string> dirList = new Queue<string>();
            dirList.Enqueue(baseDir);

            while (dirList.Count != 0)
            {
                if (dirItem.m_abort)
                    break;

                baseDir = dirList.Dequeue();
                System.Diagnostics.Debug.WriteLine("Ftp " + baseDir);
                string[] detailList = GetFileList(dirItem, baseDir, true);
                if (detailList != null)
                {
                    string baseDirSlash = (baseDir == null || baseDir.Length == 0) ? "" : baseDir + "//";
                    lock (dirItem.m_fileList)
                    {
                        foreach (string dirStr in detailList)
                        {
                            Match match = regFtp.Match(dirStr);
                            if (match != null && match.Groups.Count >= 6)
                            {
                                string flag = match.Groups[1].Value;
                                string size = match.Groups[5].Value;
                                string date = match.Groups[6].Value;
                                string file = match.Groups[7].Value;
                                if (flag.StartsWith("d"))
                                    dirList.Enqueue(baseDirSlash + file);
                                else
                                {
                                    string pipe = "|";
                                    dirItem.m_fileList.Add(baseDirSlash + file + pipe + size + pipe + date);
                                }
                            }
                        }
                    }
                }
            }
        }
      
        static public void Download(DirItem dirItem, string getFile, string saveAsFile)
        {                       
            string uri = "ftp://" + dirItem.m_host + "/" + getFile;
            Uri serverUri = new Uri(uri);
            if (serverUri.Scheme != Uri.UriSchemeFtp)
            {
                return;
            }       
            FtpWebRequest reqFTP;
            reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri("ftp://" + dirItem.m_host + "/" + getFile));                                
            reqFTP.Credentials = new NetworkCredential(dirItem.m_user, dirItem.m_password);                
            reqFTP.KeepAlive = false;                
            reqFTP.Method = WebRequestMethods.Ftp.DownloadFile;                                
            reqFTP.UseBinary = true;
            reqFTP.Proxy = null;                 
            reqFTP.UsePassive = false;
            FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
            Stream responseStream = response.GetResponseStream();
            FileStream writeStream = new FileStream(saveAsFile, FileMode.Create);                
            int Length = 2048;
            Byte[] buffer = new Byte[Length];
            int bytesRead = responseStream.Read(buffer, 0, Length);               
            while (bytesRead > 0)
            {
                writeStream.Write(buffer, 0, bytesRead);
                bytesRead = responseStream.Read(buffer, 0, Length);
            }                
            writeStream.Close();
            response.Close(); 
        }

        public class ThreadItem
        {
            public Thread thread;
            public DirItem dirItem = new DirItem();
            private bool done = false;
            public bool IsDone
            {
                get { return done || !thread.IsAlive; }
                set { done = value; }
            }
        };

        List<ThreadItem> threads = new List<ThreadItem>();

        public void AbortAllThreads()
        {
            try
            {
                foreach (ThreadItem threadItem in threads)
                {
                    threadItem.dirItem.m_abort = true;
                    if (threadItem.thread.IsAlive)
                    {
                        threadItem.thread.Abort();
                        threadItem.thread.Join();
                    }
                }
            }
            catch (Exception) { }
        }

        public ThreadItem GetFileTreeByThread(DirItem ftp_Info, string baseDir)
        {
            ThreadItem threadItem = new ThreadItem() { dirItem = ftp_Info };
            ThreadStart ts = delegate() 
            { 
                GetFileTree(threadItem.dirItem, baseDir);
                threadItem.IsDone = true;
            };
            threadItem.thread = new Thread(ts);
            threads.Add(threadItem);
            threadItem.thread.Start();
            return threadItem;
        }

    }
#endif
}
