using System;
using System.Net;
using System.Windows.Forms;

namespace MrezniPomocnik
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // required - wired in designer, leave empty
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // required - wired in designer, leave empty
        private void txtIPv4Address_TextChanged(object sender, EventArgs e)
        {
        }

        // ── converts uint to "192.168.1.0" format ─────────────────────────
        private string UintToIp(uint ip)
        {
            return $"{(ip >> 24) & 0xFF}." +
                   $"{(ip >> 16) & 0xFF}." +
                   $"{(ip >> 8) & 0xFF}." +
                   $"{ip & 0xFF}";
        }

        // ── validates IP and CIDR input ────────────────────────────────────
        private bool ValidateIPv4(out uint ipUint, out int cidr)
        {
            ipUint = 0;
            cidr = 0;

            string ipText = txtIPv4Address.Text.Trim();
            string cidrText = txtIPv4CIDR.Text.Trim();

            // check CIDR
            if (!int.TryParse(cidrText, out cidr) || cidr < 0 || cidr > 32)
            {
                MessageBox.Show("CIDR mora biti broj između 0 i 32.\nPrimjer: 24",
                                "Neispravan unos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }

            // check IP has 4 parts
            string[] parts = ipText.Split('.');
            if (parts.Length != 4)
            {
                MessageBox.Show("IP adresa mora imati točno 4 dijela odvojena točkama.\nPrimjer: 192.168.1.0",
                                "Neispravan unos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }

            // check each octet is 0-255
            foreach (string part in parts)
            {
                if (!int.TryParse(part, out int octet) || octet < 0 || octet > 255)
                {
                    MessageBox.Show($"'{part}' nije ispravan oktet.\nSvaki dio mora biti broj od 0 do 255.",
                                    "Neispravan unos",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return false;
                }
                ipUint = (ipUint << 8) | (uint)octet;
            }

            return true;
        }

        // ── subnet math ────────────────────────────────────────────────────
        private void CalculateIPv4(uint ipUint, int cidr)
        {
            uint mask = cidr == 0 ? 0u : (~0u << (32 - cidr));
            uint network = ipUint & mask;
            uint broadcast = network | ~mask;
            uint firstHost = network + 1;
            uint lastHost = broadcast - 1;

            string firstStr = cidr >= 31 ? "N/A" : UintToIp(firstHost);
            string lastStr = cidr >= 31 ? "N/A" : UintToIp(lastHost);

            lblResultNetwork.Text = "Mrežna adresa:  " + UintToIp(network);
            lblResultBroadcast.Text = "Broadcast:      " + UintToIp(broadcast);
            lblResultFirstHost.Text = "Prvi host:      " + firstStr;
            lblResultLastHost.Text = "Zadnji host:    " + lastStr;
        }

        // ── Izracunaj button ───────────────────────────────────────────────
        private void btnIPv4Calculate_Click(object sender, EventArgs e)
        {
            if (!ValidateIPv4(out uint ipUint, out int cidr))
                return;

            CalculateIPv4(ipUint, cidr);
        }

        // ── Skrati button (Phase 6 - already included for you) ─────────────
        private void btnIPv6Shorten_Click(object sender, EventArgs e)
        {
            string input = txtIPv6Input.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Unesite IPv6 adresu.",
                                "Neispravan unos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var addr = IPAddress.Parse(input);
                lblResultIPv6Shortened.Text = "Skraćena adresa:  " + addr.ToString();
            }
            catch
            {
                MessageBox.Show("Neispravna IPv6 adresa.\nPrimjer: 2001:0db8:0000:0000:0000:0000:0000:0001",
                                "Neispravan unos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }
    }
}