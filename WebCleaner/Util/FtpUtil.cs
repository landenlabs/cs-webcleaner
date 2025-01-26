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
    /// <summary>
    /// FTP transfer routines.
    ///
    /// // ------ Get File List ------
    /// FtpInfo ftpInfo = GetFtpInfo("dummy", "dummy.com", "johnDoe", "noPasswd");
    /// string[] files = GetFileList(ftpInfo, @"pub\", false);
    ///
    /// // ------ Download Files ------
    /// foreach (string file in files)
    /// {
    ///    Download(ftpInfo, @"pub\" + file, "\tmp\" + file);
    /// }
    /// 
    /// // ------ Get full file tree(hierarchy)  ------
    /// FtpInfo ftpInfo = GetFtpInfo("comcast", "upload.comcast.net", "johnDoe", "noPasswd");
    /// string[] fileTree = GetFileTree(ftpInfo, @"pub\");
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
    class FtpUtil  
    {
        public class FtpInfo
        {
            public string m_nameId;
            public string m_host;
            public string m_user;
            public string m_password;
            public bool m_abort = false;
            
            public List<string> m_fileList = new List<string>();
            public FtpWebRequest m_reqFTP = null;
        };

        /// <summary>
        /// Create FTP connection info object
        /// </summary>
        /// <param name="nameId">connection name</param>
        /// <param name="host">host name or ip string</param>
        /// <param name="user"></param>
        /// <param name="passwd"></param>
        /// <returns></returns>
        static public FtpInfo GetFtpInfo(string nameId, string host, string user, string passwd)
        {
            return new FtpInfo() { m_nameId = nameId, m_host = host, m_user = user, m_password = passwd};
        }


        /// <summary>
        /// Fetch list of files from ftp site at baseDir. 
        /// </summary>
        /// <param name="ftpInfo">Connection info</param>
        /// <param name="baseDir">base directory</param>
        /// <param name="detail">If (true) return path|size|date else just path</param>
        /// <returns></returns>
        static public string[] GetFileList(FtpInfo ftpInfo, string baseDir, bool detail)
        {
            string[] fileList;
            StringBuilder result = new StringBuilder();
            WebResponse response = null;
            StreamReader reader = null;

            try
            {
                ftpInfo.m_reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri("ftp://" + ftpInfo.m_host + "/" + baseDir));
                ftpInfo.m_reqFTP.UseBinary = true;
                ftpInfo.m_reqFTP.Credentials = new NetworkCredential(ftpInfo.m_user, ftpInfo.m_password);
                ftpInfo.m_reqFTP.Method = detail ?
                    WebRequestMethods.Ftp.ListDirectoryDetails :
                    WebRequestMethods.Ftp.ListDirectory;
                ftpInfo.m_reqFTP.Proxy = null;
                ftpInfo.m_reqFTP.KeepAlive = false;
                ftpInfo.m_reqFTP.UsePassive = false;

                response = ftpInfo.m_reqFTP.GetResponse();
                reader = new StreamReader(response.GetResponseStream());
                string line = reader.ReadLine();

                while (line != null && !ftpInfo.m_abort)
                {
                    result.Append(line);
                    result.Append("\n");
                    line = reader.ReadLine();
                }

                // to remove the trailing '\n'
                result.Remove(result.ToString().LastIndexOf('\n'), 1);
                return result.ToString().Split('\n');
            }
            catch (Exception ex)
            {
                if (reader != null)
                {
                    reader.Close();
                }
                if (response != null)
                {
                    response.Close();
                }                
                fileList = null;
                return fileList;
            }
        }

    
        /// <summary>
        /// Fetch full file tree (hierarchy) from FTP site starting as baseDir.
        /// </summary>
        /// <param name="ftpInfo">Connectino info</param>
        /// <param name="baseDir">base directory</param>
        static public void GetFileTree(FtpInfo ftpInfo, string baseDir)
        {
            //                      
            //                            drwxr-xr-x  2         360664    1001      4096      Dec     21    04:10  .tmp_sess_dir 
            //                            -rw-r--r--  1         360664    1001        68      Apr      9    2008   counter.html
            Regex regFtp = new Regex(@" *([drwx-]+) +([0-9]+) +([0-9]+) +([0-9]+) +([0-9]+) +([A-Za-z]+ +[0-9]+ +[^ ]+) +(.*)");
            Queue<string> dirList = new Queue<string>();
            dirList.Enqueue(baseDir);

            while (dirList.Count != 0)
            {
                if (ftpInfo.m_abort)
                    break;

                baseDir = dirList.Dequeue();
                System.Diagnostics.Debug.WriteLine("Ftp " + baseDir);
                string[] detailList = GetFileList(ftpInfo, baseDir, true);
                if (detailList != null)
                {
                    string baseDirSlash = (baseDir == null || baseDir.Length == 0) ? "" : baseDir + "//";
                    lock (ftpInfo.m_fileList)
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
                                    ftpInfo.m_fileList.Add(baseDirSlash + file + pipe + size + pipe + date);
                                }
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine("Unknown FTP file " + dirStr);
                            }
                        }
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("no files in FTP " + baseDir);
                }
            }
        }
      
        static public void Download(FtpInfo ftpInfo, string getFile, string saveAsFile)
        {                       
            string uri = "ftp://" + ftpInfo.m_host + "/" + getFile;
            Uri serverUri = new Uri(uri);
            if (serverUri.Scheme != Uri.UriSchemeFtp)
            {
                return;
            }       
            FtpWebRequest reqFTP;
            reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri("ftp://" + ftpInfo.m_host + "/" + getFile));                                
            reqFTP.Credentials = new NetworkCredential(ftpInfo.m_user, ftpInfo.m_password);                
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
            public FtpInfo ftpInfo = new FtpInfo();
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
                    threadItem.ftpInfo.m_abort = true;
                    if (threadItem.thread.IsAlive)
                    {
                        threadItem.thread.Abort();
                        threadItem.thread.Join();
                    }
                }
            }
            catch (Exception) { }
        }

        public ThreadItem GetFileTreeByThread(FtpInfo ftp_Info, string baseDir)
        {
            ThreadItem threadItem = new ThreadItem() { ftpInfo = ftp_Info };
            ThreadStart ts = delegate() 
            { 
                GetFileTree(threadItem.ftpInfo, baseDir);
                threadItem.IsDone = true;
            };
            threadItem.thread = new Thread(ts);
            threads.Add(threadItem);
            threadItem.thread.Start();
            return threadItem;
        }

    }
}
