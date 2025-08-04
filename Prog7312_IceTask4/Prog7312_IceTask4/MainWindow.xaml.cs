using System.Windows;
using System.Linq;

namespace Prog7312_IceTask4
{
    public partial class MainWindow : Window
    {
        private CustomDictionary<string, SmartDevice> smartDevices = new();

        public MainWindow()
        {
            InitializeComponent();
            RefreshDeviceList();
        }

        private void AddDevice_Click(object sender, RoutedEventArgs e)
        {
            string name = txtDeviceName.Text.Trim();
            string status = txtStatus.Text.Trim();

            if (!string.IsNullOrWhiteSpace(name))
            {
                var success = smartDevices.Add(name, new SmartDevice { Name = name, Status = status });

                if (success)
                {
                    txtMessage.Text = "Device added.";
                }
                else
                {
                    txtMessage.Text = "Device ID already exists!";
                }

                RefreshDeviceList();
            }
            else
            {
                txtMessage.Text = "Please enter a device name.";
            }
        }


        private void UpdateDevice_Click(object sender, RoutedEventArgs e)
        {
            string name = txtDeviceName.Text;
            string status = txtStatus.Text;

            if (smartDevices.ContainsKey(name))
            {
                smartDevices.Update(name, new SmartDevice { Name = name, Status = status });
                RefreshDeviceList();
            }
        }

        private void RemoveDevice_Click(object sender, RoutedEventArgs e)
        {
            string name = txtDeviceName.Text;

            if (smartDevices.ContainsKey(name))
            {
                smartDevices.Remove(name);
                RefreshDeviceList();
            }
        }

        private void RefreshDeviceList()
        {
            lstDevices.Items.Clear();
            foreach (var item in smartDevices.GetAllItems())
            {
                lstDevices.Items.Add(item.Value.ToString());
            }
        }
    }
}
