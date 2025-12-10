using EPDM.Interop.epdm;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BatchListingConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BatchListingTest("Sandbox", "");

            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        private static void BatchListingTest(string vaultName, string searchString)
        {
            try
            {
                var vault = new EdmVault5() as IEdmVault21;

                vault.LoginAuto(vaultName, 0);

                if (!vault.IsLoggedIn)
                {
                    Console.WriteLine("Login failed");
                    return;
                }

                var searchResult = default(IEdmSearchResult5);
                var search = vault.CreateSearch2() as IEdmSearch10;

                search.StartFolderID = vault.RootFolderID;
                search.SetToken(EdmSearchToken.Edmstok_FindFiles, true);
                search.SetToken(EdmSearchToken.Edmstok_FindFolders, true);
                search.SetToken(EdmSearchToken.Edmstok_Recursive, true);
                search.SetToken(EdmSearchToken.Edmstok_Name, searchString);

                var batchListing = vault.CreateUtility(EdmUtility.EdmUtil_BatchList) as IEdmBatchListing4;

                searchResult = search.GetFirstResult() as IEdmSearchResult5;

                while (searchResult != null)
                {
                    if (searchResult.ObjectType == EdmObjectType.EdmObject_Folder)
                    {
                        batchListing.AddFolder(searchResult.ID, 0, (int)EdmListFolderFlags.EdmListFolder_Nothing);
                    }
                    else
                    {
                        batchListing.AddFile(searchResult.ID, (DateTime)searchResult.FileDate, 0, (int)EdmListFileFlags.EdmList_Nothing);
                    }

                    searchResult = search.GetNextResult() as IEdmSearchResult5;
                }

                var ppoColumns = default(EdmListCol[]);

                batchListing.CreateListEx("Name\nDescription", (int)EdmCreateListExFlags.Edmclef_Nothing, ref ppoColumns);

                var ppoFiles = default(EdmListFile2[]);
                batchListing.GetFiles2(ref ppoFiles);

                Console.WriteLine($"Found {ppoFiles?.Length ?? 0} file(s)");

                var ppoFolders = default(EdmListFolder[]);
                batchListing.GetFolders(ref ppoFolders);

                Console.WriteLine($"Found {ppoFolders?.Length ?? 0} folder(s)");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message + "\r\n" + ex.Source + "\r\n" + ex.StackTrace);
            }
        }
    }
}
