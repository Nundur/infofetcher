using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security;
using System.Management;
using System.ServiceProcess;
using System.Collections.Specialized;

namespace infofetcher
{
    internal class Program
    {
        static void Main(string[] args)
        {





            string[] parancsok = new string[] { 
            "ipconfig",
            "whoami",
            "whoami /groups",
            "whoami /priv",
            "whoami /all",
            "hostname",
            "nslookup baross-101",
            "nslookup baross-102",
            "nslookup baross-110",
            "nslookup baross-111",
            "nslookup baross-112",
            "nslookup baross-202",
            "ping 192.168.8.1",
            "systeminfo",
            "cmdkey /list",
            "netstat -ano",
            "Get-LocalGroupMember Rendszergazdák",
            "Get-LocalGroupMember Administrators",
            "Get-LocalGroup",
            "Get-LocalUser"
            };
            File.WriteAllText("output.txt", "");
            foreach (var command in parancsok)
            {
                File.AppendAllText("output.txt", "\n");
                try
                {
                    Console.WriteLine($"executing [{command}] ...");
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = "powershell.exe";
                    psi.Arguments = "/c " + command;
                    psi.RedirectStandardOutput = true;
                    psi.RedirectStandardError = true;
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = true;

                    using (Process p = Process.Start(psi))
                    {

                        string output = p.StandardOutput.ReadToEnd();
                        string errors = p.StandardError.ReadToEnd();

                        p.WaitForExit();
                        File.AppendAllText("output.txt", output);
                        if (!string.IsNullOrEmpty(errors))
                        {
                            File.AppendAllText("output.txt", errors);
                        }
                    }


                }
                catch (Exception)
                {
                    Console.WriteLine("idk");
                }
                File.AppendAllText("output.txt", "██████████████████████████████████████████████");

            }













            var searcher = new ManagementObjectSearcher("SELECT Name, Domain, LocalAccount, Disabled FROM Win32_UserAccount");

            List<user> users = new List<user>();
            foreach (ManagementObject user in searcher.Get())
            {
                string name = user["Name"]?.ToString();
                string domain = user["Domain"]?.ToString();
                bool local = (bool)user["LocalAccount"];
                bool disabled = (bool)user["Disabled"];

                // opcionális szűrés
                if (disabled) continue;
                if (name == "Administrator" || name == "Guest") continue;


                users.Add(new user()
                {
                    name = name,
                    domain = domain,
                    local = local
                });
            }
            string[] opciok = new string[users.Count()];
            for (int i = 0; i < users.Count(); i++)
            {
                //Console.WriteLine($"{(users[i].local ? "LOCAL " : "DOMAIN")} | {users[i].domain}\\{users[i].name}");
                opciok[i] = $"{(users[i].local ? "LOCAL " : "DOMAIN")} | {users[i].domain}\\{users[i].name}";
            }
            File.AppendAllText("output.txt", "\n");
            File.AppendAllText("output.txt", "================userek:=================");
            File.AppendAllText("output.txt", "\n");
            File.AppendAllLines("output.txt", opciok);


            File.AppendAllText("output.txt", "██████████████████████████████████████████████");
            File.AppendAllText("output.txt", "\n");
            File.AppendAllText("output.txt", "================processek amik futnak:=================");
            File.AppendAllText("output.txt", "\n");
            foreach (var procName in Process.GetProcesses())
            {
                File.AppendAllText("output.txt", $"\n{procName.ProcessName}");
            }







             
            File.AppendAllText("output.txt", "██████████████████████████████████████████████");
            File.AppendAllText("output.txt", "\n");
            File.AppendAllText("output.txt", "================services amik futnak:=================");
            File.AppendAllText("output.txt", "\n");
            ServiceController[] services = ServiceController.GetServices();
            Console.WriteLine("Futó szolgáltatások:");
            foreach (var service in services)
            {
                File.AppendAllText("output.txt", $"\n{service.ServiceName} - {service.DisplayName}");
            }

        }
    }
}
