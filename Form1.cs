using System.Diagnostics;

namespace DrinkOrder
{
    public partial class Form1 : Form
    {
        int cartTotal = 0;                          // 【新增】購物車合計，一開始是 0
        List<int> prices = new List<int>();         // 【新增】用清單記住每一杯的價錢
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            int price = 0;                              // 宣告變數 price 存杯型價錢，先設成 0
            int topping = 0;                            // 【新增】宣告變數 topping 存加料總價，先設成 0

            if (rdoMedium.Checked)                      // 如果有選中杯
            {
                price = 40;                             // 中杯價錢是 40 元
            }
            else if (rdoLarge.Checked)                  // 否則，如果有選大杯
            {
                price = 50;                             // 大杯價錢是 50 元
            }

            if (chkPearl.Checked)                       // 【新增】如果有勾珍珠
            {
                topping = topping + 10;                 // 【新增】加料總價加 10 元
            }
            if (chkCoconut.Checked)                     // 【新增】如果有勾椰果
            {
                topping = topping + 10;                 // 【新增】加料總價加 10 元
            }
            if (chkPudding.Checked)                     // 【新增】如果有勾布丁
            {
                topping = topping + 15;                 // 【新增】加料總價加 15 元
            }

            if (price == 0)                             // 如果杯型價錢還是 0，代表沒選杯型
            {
                lblTotal.Text = "請先選擇杯型";          // 提醒使用者先選杯型
            }
            else                                        // 否則就是有選杯型
            {
                int total = price + topping;            // 【新增】總價 = 杯型價錢 + 加料總價
                lblTotal.Text = "總價：" + total + " 元";  // 【修改】改成顯示 total
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int price = 0;                              // 【新增】杯型價錢，先設成 0
            int topping = 0;                            // 【新增】加料總價，先設成 0
            string cupName = "";                        // 【新增】這杯的描述文字，先設成空白

            if (rdoMedium.Checked)                      // 【新增】如果有選中杯
            {
                price = 40;                             // 【新增】中杯 40 元
                cupName = "中杯";                       // 【新增】描述寫「中杯」
            }
            else if (rdoLarge.Checked)                  // 【新增】否則，如果有選大杯
            {
                price = 50;                             // 【新增】大杯 50 元
                cupName = "大杯";                       // 【新增】描述寫「大杯」
            }

            if (chkPearl.Checked)                       // 【新增】如果有勾珍珠
            {
                topping = topping + 10;                 // 【新增】加料總價加 10
                cupName = cupName + " + 珍珠";          // 【新增】描述後面接上「 + 珍珠」
            }
            if (chkCoconut.Checked)                     // 【新增】如果有勾椰果
            {
                topping = topping + 10;                 // 【新增】加料總價加 10
                cupName = cupName + " + 椰果";          // 【新增】描述後面接上「 + 椰果」
            }
            if (chkPudding.Checked)                     // 【新增】如果有勾布丁
            {
                topping = topping + 15;                 // 【新增】加料總價加 15
                cupName = cupName + " + 布丁";          // 【新增】描述後面接上「 + 布丁」
            }

            if (price == 0)                             // 【新增】如果杯型價錢還是 0，代表沒選杯型
            {
                MessageBox.Show("請先選擇杯型");         // 【新增】跳出提醒視窗
            }
            else                                        // 【新增】否則就是有選杯型
            {
                int total = price + topping;            // 【新增】這杯的價錢 = 杯型 + 加料
                lstCart.Items.Add(cupName + "　" + total + " 元");   // 【新增】把這杯加進購物車清單
                prices.Add(total);                      // 【新增】把這杯的價錢記在價錢清單
                cartTotal = cartTotal + total;          // 【新增】購物車合計加上這杯
                lblCartTotal.Text = "購物車合計：" + cartTotal + " 元";   // 【新增】更新合計的顯示
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = lstCart.SelectedIndex;          // 【新增】取得選到第幾筆（第一筆是 0，沒選到是 -1）

            if (index == -1)                            // 【新增】如果沒有選任何一杯
            {
                MessageBox.Show("請先選取要刪除的那一杯");   // 【新增】跳出提醒視窗
            }
            else                                        // 【新增】否則就是有選到
            {
                cartTotal = cartTotal - prices[index];  // 【新增】合計先扣掉那一杯的價錢
                prices.RemoveAt(index);                 // 【新增】從價錢清單刪掉那一杯
                lstCart.Items.RemoveAt(index);          // 【新增】從畫面上的清單刪掉那一杯
                lblCartTotal.Text = "購物車合計：" + cartTotal + " 元";   // 【新增】更新合計的顯示
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
