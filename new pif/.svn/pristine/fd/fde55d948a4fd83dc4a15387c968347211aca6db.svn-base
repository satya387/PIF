using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security;
using Microsoft.SharePoint.Client;
using System.IO;
using System.Configuration;
using System.Net;
using System.Security.Authentication;

namespace Arc.SharepointService
{
    public class SharepointOps
    {
        public ClientContext clientContext = null;
        public ClientContext srcContext = null;
        public ClientContext destContext = null;
        // public string siteUrl = "https://emids.sharepoint.com/sites/integration";
        public string siteUrl = "https://emids.sharepoint.com", userName, password, relativeUrl = "/sites/emidsSharePointOnline/HR", rootFolderName;
        SecureString securePassword;
        public SharepointOps()
        {
            userName = ConfigurationManager.AppSettings["SharePointUserName"];
            password = ConfigurationManager.AppSettings["SharePointPassword"];
            siteUrl = ConfigurationManager.AppSettings["SharePointURL"];
            relativeUrl = ConfigurationManager.AppSettings["SharePointRelativeURL"];
            rootFolderName = ConfigurationManager.AppSettings["SharePointPIFRootFolder"];
            securePassword = new SecureString();
            siteUrl += relativeUrl;
            foreach (char c in password) securePassword.AppendChar(c);
        }

        public SharepointOps(string userName, string password, string siteUrl, string rootFolderName)
        {
            this.userName = userName;
            this.password = password;
            this.siteUrl = siteUrl;
            this.rootFolderName = rootFolderName;
        }

        //sample input UploadDoc("/INEMP2074/Travel_1/Airline", stream, Filename) stream is filestream , filename is name in which file is to be uploaded in Sharepoint
        public void UploadDoc(string DocumentPath, Stream stream, string DocumentName)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
            using (clientContext = new ClientContext(siteUrl))
            {
                clientContext.Credentials = new SharePointOnlineCredentials(userName, securePassword);
                Web web = clientContext.Web;

                clientContext.Load(web, w => w.AvailableContentTypes);

                // string documentListName = "HR Docs";
                string documentListName = rootFolderName;
                string[] folderpath = DocumentPath.Split('/');
                List docs = web.Lists.GetByTitle(documentListName);
                var folder = docs.RootFolder;
                clientContext.Load(folder);

                foreach (string folderName in folderpath)
                {
                    folder = folder.Folders.Add(folderName);
                }
                List documentsList = clientContext.Web.Lists.GetByTitle(documentListName);
                var fileCreationInformation = new FileCreationInformation();

                //FileStream stream = System.IO.File.Open(@"D:\\Emids\\Doc\\big.pdf", FileMode.Open);
                fileCreationInformation.ContentStream = stream;
                //Allow owerwrite of document
                fileCreationInformation.Overwrite = true;
                //Upload URL
                //fileCreationInformation.Url = siteURL + documentListURL + documentName;
                if (DocumentPath == string.Empty)
                {
                    fileCreationInformation.Url = siteUrl + "/" + documentListName + "/" + DocumentName;
                }
                else
                {
                    fileCreationInformation.Url = siteUrl + "/" + documentListName + "/" + DocumentPath + "/" + DocumentName;
                }

                //string folderPath = documentListName + "\\" + DocumentPath;
                string folderPath = documentListName + "/" + DocumentPath;

                var targetFolder = web.GetFolderByServerRelativeUrl(folderPath);
                var uploadFile = targetFolder.Files.Add(fileCreationInformation);
                const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
                const SecurityProtocolType Tls12 = (SecurityProtocolType)_Tls12;
                ServicePointManager.SecurityProtocol = Tls12;
                //  clientContext.
                clientContext.Load(uploadFile);
                clientContext.ExecuteQuery();

            }
        }

        //sample input DownloadDoc("/sites/integration/Travel Docs/INEMP2074/Travel_1/Airline", FileName) FileName is name of file which is to be downloaded
        public Stream DownloadDoc(string DocumentPath, string DocumentName)
        {
            using (clientContext = new ClientContext(siteUrl))
            {


                // SharePoint Online Credentials  
                clientContext.Credentials = new SharePointOnlineCredentials(userName, securePassword);

                Web web = clientContext.Web;
                clientContext.Load(web);
                clientContext.ExecuteQuery();
                string documentListName = rootFolderName;
                ListItemCollection listItems = null;
                List documentsList = web.Lists.GetByTitle(documentListName);
                CamlQuery camlQuery = new CamlQuery();
                camlQuery.ViewXml = @"<View scope = 'Recursive'>
                                                    <Query>
                                                       
                                                        <Where><Eq><FieldRef Name='FileLeafRef'/><Value Type='File'>" + DocumentName + @"</Value></Eq></Where>
                                                        
                                                    </Query>
                                                    </View>";
                //camlQuery.FolderServerRelativeUrl = DocumentPath;
                camlQuery.FolderServerRelativeUrl = relativeUrl + "/" + rootFolderName + "/" + DocumentPath;
                listItems = documentsList.GetItems(camlQuery);
                const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
                const SecurityProtocolType Tls12 = (SecurityProtocolType)_Tls12;
                ServicePointManager.SecurityProtocol = Tls12;
                clientContext.Load(listItems);
                clientContext.ExecuteQuery();
                FileInformation fInfo = Microsoft.SharePoint.Client.File.OpenBinaryDirect(
                            clientContext, listItems[0]["FileRef"].ToString());
                return fInfo.Stream;
            }
        }

        //DeleteFile(FileName, "/Travel Docs/INEMP2074/Travel_1/Airline")
        public void DeleteFile(string DocumentName, string DocumentPath)
        {
            using (clientContext = new ClientContext(siteUrl))
            {
                // SharePoint Online Credentials  
                clientContext.Credentials = new SharePointOnlineCredentials(userName, securePassword);

                Web web = clientContext.Web;

                //string siteurl = "/sites/integration";
                string documentListName = rootFolderName;
                List docs = web.Lists.GetByTitle(documentListName);
                string relativepath = string.Empty;
                if (DocumentPath == string.Empty)
                {
                    relativepath = "/" + documentListName + "/" + DocumentName;
                }
                else
                {
                    relativepath = DocumentPath + "/" + DocumentName;
                }
                Microsoft.SharePoint.Client.File f = web.GetFileByServerRelativeUrl(relativeUrl + "/" + rootFolderName + "/" + DocumentPath + "/" + DocumentName);
                clientContext.Load(f);

                f.DeleteObject();
                const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
                const SecurityProtocolType Tls12 = (SecurityProtocolType)_Tls12;
                ServicePointManager.SecurityProtocol = Tls12;
                clientContext.ExecuteQuery(); // Delete file here but throw Exception    
            }
            //Console.Write("deleted");
        }

        public List<string[]> ListFiles(string DocumentPath)
        {
            using (clientContext = new ClientContext(siteUrl))
            {


                // SharePoint Online Credentials  
                clientContext.Credentials = new SharePointOnlineCredentials(userName, securePassword);

                Web web = clientContext.Web;

                clientContext.Load(web);

                //clientContext.ExecuteQuery();

                string documentListName = rootFolderName;


                ListItemCollection listItems = null;
                List documentsList = web.Lists.GetByTitle(documentListName);

                CamlQuery camlQuery = new CamlQuery();

                camlQuery.ViewXml = @"<View scope = 'Recursive'>
                                                    <Query>
                                                    </Query>
                                                    </View>";

                camlQuery.FolderServerRelativeUrl = DocumentPath;
                listItems = documentsList.GetItems(camlQuery);
                clientContext.Load(listItems);

                try
                {
                    clientContext.ExecuteQuery();
                }
                catch (Exception e)
                {
                    string exception = e.InnerException.ToString();
                }
                List<string[]> fileList = new List<string[]>();

                foreach (var item in listItems)
                {
                    string[] fileinfo = new string[2];
                    if (item["FileRef"] != null)
                    {
                        fileinfo[0] = item["FileLeafRef"].ToString();
                        fileinfo[1] = DocumentPath;
                        fileList.Add(fileinfo);

                    }
                }
                return fileList;
            }
        }

        //ListFiles("/sites/integration/Travel Docs/INEMP2074/Travel_1/Airline")
        public List<string[]> ListFilesbyName(string DocumentPath, string documentType)
        {
            using (clientContext = new ClientContext(siteUrl))
            {


                // SharePoint Online Credentials  
                clientContext.Credentials = new SharePointOnlineCredentials(userName, securePassword);

                Web web = clientContext.Web;

                clientContext.Load(web);

                //clientContext.ExecuteQuery();

                string documentListName = rootFolderName;


                ListItemCollection listItems = null;
                List documentsList = web.Lists.GetByTitle(documentListName);

                CamlQuery camlQuery = new CamlQuery();

                camlQuery.ViewXml = @"<View scope = 'FilesOnly'><Query><Where><Contains><FieldRef Name='FileLeafRef'/><Value Type='File'>" + documentType + "_</Value></Contains></Where></Query></View>";
                //"<Where><Eq><FieldRef Name='FileLeafRef'/><Value Type='File'>" + docname + "</Value></Eq></Where>"
                camlQuery.FolderServerRelativeUrl = DocumentPath;
                listItems = documentsList.GetItems(camlQuery);

                //clientContext.Load(documentsList);
                clientContext.Load(listItems);

                try
                {
                    clientContext.ExecuteQuery();
                }
                catch (Exception e)
                {
                    string exception = e.InnerException.ToString();
                }
                List<string[]> fileList = new List<string[]>();

                foreach (var item in listItems)
                {
                    string[] fileinfo = new string[2];
                    if (item["FileRef"] != null)
                    {
                        fileinfo[0] = item["FileLeafRef"].ToString();
                        fileinfo[1] = DocumentPath;
                        fileList.Add(fileinfo);

                    }
                }
                return fileList;
                //return listItems[0];
            }
        }

        public void OpenDoc(string DocumentPath, string DocumentName)
        {
            //FileInformation fileInfo = Microsoft.SharePoint.Client.File.OpenBinaryDirect(clientContext, DocumentPath + "/" + DocumentName);

            //System.IO.Stream stream = fileInfo.Stream;

            //FileStream outputFile = new System.IO.FileStream(DocumentName, System.IO.FileMode.Create, System.IO.FileAccess.Write);
            //outputFile.Write(fileInfo.Stream, 0, stream.Length);
            //outputFile.Close();

            //System.Diagnostics.Process.Start(Directory.GetCurrentDirectory() + "\\TempFile." + fExtension);



            //using (StreamReader r = new StreamReader(stream))
            //{

            //    string line;
            //    while ((line = r.ReadLine()) != null)
            //    {
            //        System.Console.WriteLine(line);
            //    }
            //}


        }

        public Stream DownloadDocPIF(string DocumentPath, string DocumentName)
        {
            using (clientContext = new ClientContext(siteUrl))
            {
                // SharePoint Online Credentials 
                SecureString securePassword = new SecureString();
                foreach (char c in password) securePassword.AppendChar(c);
                clientContext.Credentials = new SharePointOnlineCredentials(userName, securePassword);

                Web web = clientContext.Web;
                clientContext.Load(web);
                clientContext.ExecuteQuery();
                string documentListName = rootFolderName;

                ListItemCollection listItems = null;
                List documentsList = web.Lists.GetByTitle(documentListName);

                CamlQuery camlQuery = new CamlQuery();
                camlQuery.ViewXml = @"<View scope = 'Recursive'>
                                                    <Query>                                                      
                                                        <Where><Eq><FieldRef Name='FileLeafRef'/><Value Type='File'>" + DocumentName + @"</Value></Eq></Where>                                                       
                                                    </Query>
                                                    </View>";

                camlQuery.FolderServerRelativeUrl = relativeUrl + "/" + rootFolderName + "/" + DocumentPath;
                listItems = documentsList.GetItems(camlQuery);
                clientContext.Load(listItems);
                clientContext.ExecuteQuery();

                FileInformation fInfo = Microsoft.SharePoint.Client.File.OpenBinaryDirect(
                            clientContext, listItems[0]["FileRef"].ToString());
                return fInfo.Stream;
            }
        }

        // /sites/integration/, NewJoinerPIF/priya_48, EmployeePIF/2017/09/09-03-2017/INEMP3333 , HR Docs
        public void CopyFileForPIF(string docLibraryName, string sourcePath, string destinationPath, string documentListName)
        {
            string folderNames = "Personal,Contact,Education,Work,Others,Photograph";
            string[] newfolderpath = folderNames.Split(',');
            string destinationFolderPath;
            foreach (string folderNameDetail in newfolderpath)
            {
                if (folderNameDetail == "Contact")
                {
                    //Contact in pif is still stored inside Personal folder
                    destinationFolderPath = destinationPath + "/" + "Personal";
                }
                if (folderNameDetail == "Work")
                {
                    destinationFolderPath = destinationPath + "/" + "Employment";
                }

                destinationFolderPath = destinationPath + "/" + folderNameDetail;

                using (srcContext = new ClientContext(siteUrl))
                {
                    // SharePoint Online Credentials 
                    SecureString securePassword = new SecureString();
                    foreach (char c in password) securePassword.AppendChar(c);

                    srcContext.Credentials = new SharePointOnlineCredentials(userName, securePassword);

                    Web web = srcContext.Web;
                    srcContext.Load(web);

                    List srcList = web.Lists.GetByTitle(documentListName);

                    CamlQuery camlQuery = new CamlQuery();
                    camlQuery.ViewXml = @"<View scope = 'Recursive'><Query>
                                    </Query></View>";
                    camlQuery.FolderServerRelativeUrl = docLibraryName + documentListName + "/" + sourcePath + "/" + folderNameDetail;
                    ListItemCollection col = srcList.GetItems(camlQuery);
                    srcContext.Load(col);

                    srcContext.ExecuteQuery();

                    destContext = new ClientContext(siteUrl);
                    destContext.Credentials = new SharePointOnlineCredentials(userName, securePassword);

                    Web destWeb = destContext.Web;
                    destContext.Load(destWeb);
                    List destList = destWeb.Lists.GetByTitle(documentListName);

                    var folder = destList.RootFolder;
                    destContext.Load(folder);

                    string[] folderpath = destinationPath.Split('/');

                    foreach (string folderName in folderpath)
                    {
                        folder = folder.Folders.Add(folderName);
                    }
                    folder = folder.Folders.Add(folderNameDetail);

                    destContext.ExecuteQuery();

                    foreach (var doc in col)
                    {
                        try
                        {
                            if (doc.FileSystemObjectType == FileSystemObjectType.File)
                            {
                                Microsoft.SharePoint.Client.File f = doc.File;
                                srcContext.Load(f);
                                srcContext.ExecuteQuery();

                                string nLocation = destWeb.ServerRelativeUrl.TrimEnd('/') + "/" + documentListName + "/" + destinationFolderPath + "/" + f.Name;//.Substring(f.Name.IndexOf('_'));

                                FileInformation fileInfo = Microsoft.SharePoint.Client.File.OpenBinaryDirect(srcContext, f.ServerRelativeUrl);
                                Microsoft.SharePoint.Client.File.SaveBinaryDirect(destContext, nLocation, fileInfo.Stream, true);

                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                }
            }
        }
    }
}



