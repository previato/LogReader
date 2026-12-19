using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.ServiceProcess;
using System.Windows.Forms;

namespace LogReader
{
    internal partial class FormSelectService : Form
    {
        private sealed class ServiceListItem(string serviceName, string displayName)
        {
            public string ServiceName { get; } = serviceName;

            public string DisplayName { get; } = displayName;

            public override string ToString()
            {
                return $"{DisplayName} [{ServiceName}]";
            }
        }

        private ServiceController[] _allServices = Array.Empty<ServiceController>();

        public string SelectedServiceName { get; private set; }

        public string SelectedServiceDisplayName { get; private set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string InitialFilter { get; set; } = string.Empty;

        public FormSelectService()
        {
            InitializeComponent();
        }

        private void FormSelectService_Load(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                _allServices = ServiceController.GetServices();
                Array.Sort(_allServices, (a, b) =>
                    string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Erro ao obter a lista de serviços:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            txtFilter.Text = InitialFilter;
        }

        private void TxtFilter_TextChanged(object sender, EventArgs e)
        {
            PopulateServiceList(txtFilter.Text.Trim());
        }

        private void PopulateServiceList(string filter)
        {
            lstServices.BeginUpdate();
            lstServices.Items.Clear();

            IEnumerable<ServiceController> filtered = string.IsNullOrEmpty(filter)
                ? _allServices
                : _allServices.Where(s =>
                    s.DisplayName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    s.ServiceName.Contains(filter, StringComparison.OrdinalIgnoreCase));

            foreach (var svc in filtered)
            {
                lstServices.Items.Add(new ServiceListItem(svc.ServiceName, svc.DisplayName));
            }

            lstServices.EndUpdate();
            lblServiceCount.Text = $"{lstServices.Items.Count} serviço(s) encontrado(s)";
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (lstServices.SelectedItem is not ServiceListItem item)
            {
                MessageBox.Show(this, "Selecione um serviço da lista.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            SelectedServiceName = item.ServiceName;
            SelectedServiceDisplayName = item.DisplayName;
            DialogResult = DialogResult.OK;
        }

        private void LstServices_DoubleClick(object sender, EventArgs e)
        {
            if (lstServices.SelectedItem is ServiceListItem)
            {
                BtnOk_Click(sender, e);
            }
        }
    }
}
