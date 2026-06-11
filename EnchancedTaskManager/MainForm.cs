using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using NStandard;
using NWin32;
using NWin32.NativeTypes;

namespace EnchancedTaskManager
{
    public partial class MainForm : Form
    {
        private bool isProcessFilter = true;

        private string sortedColumnName = string.Empty;
        private SortOrder sortOrder = SortOrder.Ascending;

        public const UInt32 STANDARD_RIGHTS_REQUIRED = 0x000F0000;
        public const UInt32 STANDARD_RIGHTS_READ = 0x00020000;
        public const UInt32 TOKEN_ASSIGN_PRIMARY = 0x0001;
        public const UInt32 TOKEN_DUPLICATE = 0x0002;
        public const UInt32 TOKEN_IMPERSONATE = 0x0004;
        public const UInt32 TOKEN_QUERY = 0x0008;
        public const UInt32 TOKEN_QUERY_SOURCE = 0x0010;
        public const UInt32 TOKEN_ADJUST_PRIVILEGES = 0x0020;
        public const UInt32 TOKEN_ADJUST_GROUPS = 0x0040;
        public const UInt32 TOKEN_ADJUST_DEFAULT = 0x0080;
        public const UInt32 TOKEN_ADJUST_SESSIONID = 0x0100;
        public const UInt32 TOKEN_READ = (STANDARD_RIGHTS_READ | TOKEN_QUERY);
        public const UInt32 TOKEN_ALL_ACCESS = (STANDARD_RIGHTS_REQUIRED | TOKEN_ASSIGN_PRIMARY |
                                                TOKEN_DUPLICATE | TOKEN_IMPERSONATE | TOKEN_QUERY | TOKEN_QUERY_SOURCE |
                                                TOKEN_ADJUST_PRIVILEGES | TOKEN_ADJUST_GROUPS | TOKEN_ADJUST_DEFAULT |
                                                TOKEN_ADJUST_SESSIONID);

        public MainForm()
        {
            InitializeComponent();
            Processes_DataGridView.AutoGenerateColumns = true;
            Processes_DataGridView.DataError += Processes_DataGridViewOnDataError;
            Processes_DataGridView.DataBindingComplete += Processes_DataGridViewOnDataBindingComplete;
            Processes_DataGridView.Sorted += Processes_DataGridViewOnSorted;
            Processes_DataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                DataPropertyName = "Name",
                HeaderText = "Name",
                Width = 200
            });
            Processes_DataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "User",
                DataPropertyName = "User",
                HeaderText = "User",
                Width = 200
            });
            Processes_DataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "Id",
                Width = 80
            });

            foreach (DataGridViewColumn column in Processes_DataGridView.Columns)
                column.SortMode = DataGridViewColumnSortMode.Automatic;

            RefreshDataGridData();
        }

        private void Processes_DataGridViewOnSorted(object sender, EventArgs e)
        {
            var dataGridView = sender as DataGridView;

            sortedColumnName = dataGridView.SortedColumn.Name;
            sortOrder = dataGridView.SortedColumn.HeaderCell.SortGlyphDirection;
        }

        private void Processes_DataGridViewOnDataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var dataGridView = sender as DataGridView;
            foreach (DataGridViewColumn column in dataGridView.Columns)
                column.SortMode = DataGridViewColumnSortMode.Automatic;
        }

        private void Processes_DataGridViewOnDataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool GetTokenInformation(IntPtr TokenHandle, TOKEN_INFORMATION_CLASS TokenInformationClass, IntPtr TokenInformation, uint TokenInformationLength, out uint ReturnLength);

        public TOKEN_OWNER GetTokenUser(IntPtr processHandle)
        {
            if (!NativeMethods.OpenProcessToken(processHandle, TOKEN_QUERY, out var tokenHandle))
                throw new ApplicationException("Could not get process token.  Win32 Error Code: " + Marshal.GetLastWin32Error());

            GetTokenInformation(tokenHandle, TOKEN_INFORMATION_CLASS.TokenOwner, IntPtr.Zero, 0, out var tokenInfoLength);
            var tokenInfo = Marshal.AllocHGlobal((int)tokenInfoLength);
            var result = GetTokenInformation(tokenHandle, TOKEN_INFORMATION_CLASS.TokenOwner, tokenInfo, tokenInfoLength, out tokenInfoLength);
            if (!result)
                throw new ApplicationException("Could not get process token.  Win32 Error Code: " + Marshal.GetLastWin32Error());

            NativeMethods.CloseHandle(tokenHandle);
            return (TOKEN_OWNER)Marshal.PtrToStructure(tokenInfo, typeof(TOKEN_OWNER));
        }

        private List<ProcessData> GatherProcessData(bool isProcessFilter)
        {
            var processes = new List<ProcessData>();
            var currentProcesses = Process.GetProcesses();

            foreach (var process in currentProcesses)
            {
                if (isProcessFilter && !ProcessName_TextBox.Text.IsEmpty() && !process.ProcessName.Contains(ProcessName_TextBox.Text))
                    continue;

                var name = new StringBuilder();
                var domain = new StringBuilder();
                try
                {
                    var tokenUser = GetTokenUser(process.Handle);
                    uint nameLength = 0;
                    uint domainLength = 0;

                    NativeMethods.LookupAccountSidA(null, tokenUser.Owner, name, ref nameLength, domain, ref domainLength, out _);
                    name.Append(nameLength);
                    domain.Append(domainLength);
                    NativeMethods.LookupAccountSidA(null, tokenUser.Owner, name, ref nameLength, domain, ref domainLength, out _);
                }
                catch
                {
                    // ignored
                }

                if (!isProcessFilter && !UserName_TextBox.Text.IsEmpty() && !name.ToString().Contains(UserName_TextBox.Text))
                    continue;

                processes.Add(new ProcessData(process.Id, process.ProcessName, name.ToString()));
            }
            return processes;
        }

        private void RefreshDataGridData()
        {
            Processes_DataGridView.DataSource = new SortableBindingList<ProcessData>(GatherProcessData(isProcessFilter));
            if (!sortedColumnName.IsEmpty())
                Processes_DataGridView.Sort(Processes_DataGridView.Columns[sortedColumnName], sortOrder == SortOrder.Ascending ? ListSortDirection.Ascending : ListSortDirection.Descending);
        }

        private void FindDataByProcessName_Button_Click(object sender, EventArgs e)
        {
            isProcessFilter = true;
            RefreshDataGridData();
        }

        private void KillProcesses_Button_Click(object sender, EventArgs e)
        {
            var items = Processes_DataGridView.SelectedCells;
            var rows = new HashSet<DataGridViewRow>();
            foreach (DataGridViewCell item in items)
                rows.Add(item.OwningRow);

            foreach (var row in rows)
            {
                try
                {
                    Process.GetProcessById(((ProcessData)row.DataBoundItem).Id).Kill();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }

            RefreshDataGridData();
        }

        private void FindDataByUserName_Button_Click(object sender, EventArgs e)
        {
            isProcessFilter = false;
            RefreshDataGridData();
        }

        private void ClearProcess_Button_Click(object sender, EventArgs e)
        {
            ProcessName_TextBox.Text = "";
            isProcessFilter = true;
            RefreshDataGridData();
        }

        private void ClearUser_Button_Click(object sender, EventArgs e)
        {
            UserName_TextBox.Text = "";
            isProcessFilter = false;
            RefreshDataGridData();
        }
    }
}

