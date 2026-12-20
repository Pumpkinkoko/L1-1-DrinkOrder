using System;
using System.Windows.Forms;

namespace _123
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 表單載入時，自動幫甜度與冰塊下拉選單加入選項
        private void Form1_Load(object? sender, EventArgs e)
        {
            cboSugar.Items.Clear();
            cboSugar.Items.Add("全糖");
            cboSugar.Items.Add("少糖");
            cboSugar.Items.Add("半糖");
            cboSugar.Items.Add("無糖");
            cboSugar.SelectedIndex = 0; 

            cboIce.Items.Clear();
            cboIce.Items.Add("多冰");
            cboIce.Items.Add("少冰");
            cboIce.Items.Add("微冰");
            cboIce.Items.Add("去冰");
            cboIce.SelectedIndex = 0; 

            cboTea.Items.Clear();
            cboTea.Items.Add("紅茶");
            cboTea.Items.Add("綠茶");
            cboTea.Items.Add("青茶");
            cboTea.SelectedIndex = 0; // 預設選「紅茶」

            // 預設先選中杯，避免沒選到杯型
            rdoMedium.Checked = true;
        }

        // 按下「計算」按鈕
        private void btnCalc_Click(object? sender, EventArgs e)
        {
            int total = 0;
            string sizeName = "";
            string toppings = "";

            // --- 功能 1：判斷杯型 ---
            if (rdoMedium.Checked)
            {
                total = total + 40;
                sizeName = "中杯";
            }
            else if (rdoLarge.Checked)
            {
                total = total + 55;
                sizeName = "大杯";
            }
            else
            {
                MessageBox.Show("請先選擇杯型（中杯或大杯）！");
                return;
            }

            // --- 功能 2：判斷加料 ---
            if (chkPearl.Checked)
            {
                total = total + 10;
                toppings = toppings + "珍珠 ";
            }
            if (chkCoconut.Checked)
            {
                total = total + 10;
                toppings = toppings + "椰果 ";
            }
            if (chkPudding.Checked)
            {
                total = total + 15;
                toppings = toppings + "布丁 ";
            }
            if (chktofu.Checked)
            {
                total = total + 15;
                toppings = toppings + "豆花 ";
            }

            // 如果什麼料都沒加
            if (toppings == "")
            {
                toppings = "無加料";
            }

            // --- 功能 3：讀取茶種、甜度與冰塊 ---
            string tea = cboTea.SelectedItem?.ToString() ?? "未選茶種";
            string sugar = cboSugar.SelectedItem?.ToString() ?? "未選甜度";
            string ice = cboIce.SelectedItem?.ToString() ?? "未選冰塊";

            // --- 顯示總價與訂單說明 ---
            lblTotal.Text = "總價：" + total + " 元\n"
                          + "訂單說明：" + tea + " / " + sizeName + " / " + sugar + " / " + ice + "\n"
                          + "加料：" + toppings;
        }
    }
}