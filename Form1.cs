using System.Diagnostics;

namespace DrinkOrder
{
    public partial class Form1 : Form
    {
        int cartTotal = 0;                          // 宣告cartTotal，先把它設成 0
        List<int> prices = new List<int>();         // 用清單記住每一杯的價錢
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            int price = 0;                              // 宣告price 存杯型價錢，一樣先設成0
            int topping = 0;                            // 宣告topping存加料的total，先設成0

            if (rdoMedium.Checked)                      // 如果有選中杯
            {
                price = 40;                             // 中杯價錢40元
            }
            else if (rdoLarge.Checked)                  // 否則，如果有選大杯
            {
                price = 50;                             // 大杯價錢50元
            }

            if (chkPearl.Checked)                       // 如果有加珍珠
            {
                topping = topping + 10;                 // 在加料的總價那邊加10元
            }
            if (chkCoconut.Checked)                     // 如果有加椰果
            {
                topping = topping + 10;                 // 在加料的總價那邊加10元
            }
            if (chkPudding.Checked)                     // 如果有勾布丁
            {
                topping = topping + 15;                 // 在加料的總價那邊加15元
            }
            if (chkDouhua.Checked)                      // 如果有勾豆花
            {
                topping = topping + 15;                 // 在加料的總價那邊加15元
            }
            if (price == 0)                             // 如果杯型價錢是0，代表沒選杯型
            {
                lblTotal.Text = "請先選擇杯型";          // 就提醒使用者選杯型
            }
            else                                        // 否則就是有選杯型
            {
                int total = price + topping;            // 總價 = 杯型價錢+加料總價
                lblTotal.Text = "總價：" + total + " 元";  // 顯示total
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int price = 0;                              //  杯型價錢，一開始先設成 0
            int topping = 0;                            //  加料總價，一開始先設成 0
            string cupName = "";                        //  這杯的描述文字，一開始先設成空白 

            if (rdoMedium.Checked)                      //  如果有選了中杯
            {
                price = 40;                             //  把中杯定價成40元
                cupName = "中杯";                       //  把描述寫成「中杯」
            }
            else if (rdoLarge.Checked)                  //  否則，如果有選大杯
            {
                price = 50;                             //  把大杯定價成50元
                cupName = "大杯";                       //  把描述寫成「大杯」
            }

            if (chkPearl.Checked)                       //  如果有勾珍珠
            {
                topping = topping + 10;                 //  加料總價加10元
                cupName = cupName + " + 珍珠";          //  描述後面接上「+珍珠」
            }
            if (chkCoconut.Checked)                     //  如果有勾椰果就執行下面的code
            {
                topping = topping + 10;                 //  加料總價加10元
                cupName = cupName + " + 椰果";          //  描述後面接上「+椰果」
            }
            if (chkPudding.Checked)                     //  如果有勾布丁
            {
                topping = topping + 15;                 //  加料總價加15元
                cupName = cupName + " + 布丁";          //  描述後面接上「+布丁」
            }
            if (chkDouhua.Checked)                      //  如果有勾豆花
            {
                topping = topping + 15;                 //  加料總價加15元
                cupName = cupName + " + 豆花";          //  後面接上「+豆花」
            }
            if (price == 0)                             //  如果杯型價錢一樣是0，表示沒選杯型
            {
                MessageBox.Show("請先選擇杯型");         // 跳出提醒視窗
            }
            else                                        //  否則就是有選杯型
            {
                int total = price + topping;            //  這杯的價錢=杯型+加料
                lstCart.Items.Add(cupName + "　" + total + " 元");   // 把這杯加進購物車清單
                prices.Add(total);                      //  把這杯的價錢記在價錢清單
                cartTotal = cartTotal + total;          //  購物車合計加上這杯
                lblCartTotal.Text = "購物車合計：" + cartTotal + " 元";   // 更新合計的顯示
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = lstCart.SelectedIndex;          //  取得選到第幾筆

            if (index == -1)                            //  如果沒有選任何一杯
            {
                MessageBox.Show("請先選取要刪除的那一杯");   // 跳出提醒視窗
            }
            else                                        //  否則就是有選到
            {
                cartTotal = cartTotal - prices[index];  //  合計先扣掉選的那一杯的錢
                prices.RemoveAt(index);                 //  從價錢清單刪掉那一杯
                lstCart.Items.RemoveAt(index);          //  從畫面上的清單刪掉那一杯
                lblCartTotal.Text = "購物車合計：" + cartTotal + " 元";   // 更新合計的顯示
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            int pay = 0;                                //  宣告pay存付款金額，先設成0

            if (cartTotal == 0)                         //  如果購物車合計是0，代表購物車是空的
            {
                MessageBox.Show("購物車是空的，請先加入飲料");   //  跳出提醒視窗
            }
            else if (int.TryParse(txtPay.Text, out pay) == false)   // 把輸入的文字轉成數字，轉不成功就不是數字
            {
                MessageBox.Show("付款金額請輸入數字");   // 跳出提醒視窗
            }
            else if (pay < cartTotal)                   //  如果付的錢比購物車合計少
            {
                MessageBox.Show("金額不足，還差 " + (cartTotal - pay) + " 元");   // 提醒還差多少錢
            }
            else                                        //  否則就是錢夠了
            {
                int change = pay - cartTotal;           // 找零 = 付款金額 - 購物車合計
                lblChange.Text = "找零：" + change + " 元";   // 顯示找零
            }
        }

        private void chkPearl_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdoLarge_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblChange_Click(object sender, EventArgs e)
        {

        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            lstCart.Items.Clear();                      //  清空購物車清單
            prices.Clear();                             //  清空記價錢的清單
            cartTotal = 0;                              //  購物車合計歸零
            lblCartTotal.Text = "購物車合計：0 元";      // 合計的顯示歸零

            txtPay.Text = "";                           //  清空付款金額的輸入框
            lblChange.Text = "找零：0 元";              //  找零歸零
            lblTotal.Text = "總價：0 元";               //  左邊的單杯總價歸零

            rdoMedium.Checked = false;                  //  取消中杯的選取
            rdoLarge.Checked = false;                   //  取消大杯的選取
            chkPearl.Checked = false;                   //  取消珍珠的選取
            chkCoconut.Checked = false;                 //  取消椰果的選取
            chkPudding.Checked = false;                 //  取消布丁的選取
            chkDouhua.Checked = false;                  //  取消豆花的選取
        }
    }
}
