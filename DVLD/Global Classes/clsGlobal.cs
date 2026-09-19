using DVLD_Business;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Global_Classes
{
    internal static class clsGlobal
    {
        public static clsUser currentUser;

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            string valueName = @"DVLD";
            //value data
            string loginInfo = Username + "#//#" + Password;
            if (Username == "")
            {
                RegistryKey key = Registry.CurrentUser.OpenSubKey( @"SOFTWARE\DVLD", true );

                if (key != null)
                {
                    key.DeleteValue(valueName, false);
                    key.Close();
                }

                return true;
            }

            try
            {
                Registry.SetValue(keyPath, valueName, loginInfo, RegistryValueKind.String);

                // Create a StreamWriter to write to the file

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
            return true;

        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            //this will get the stored username and password and will return true if found and false if not found.
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            string projectName = @"DVLD";

            try
            {
                //read value from registry
                string loginInfo = Registry.GetValue(keyPath, projectName, null) as string;

                if (loginInfo != null)
                {
                    string Line = loginInfo;
                    string[] result = Line.Split(new string[] { "#//#" }, StringSplitOptions.None);
                    Username = result[0];
                    Password = result[1];
                    return true;
                }
                else
                    return false;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }
    }
}
