using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Text;

namespace winforms_client
{
    public partial class Form1 : Form
    {
        static ListView lv = new ListView();
        static int verticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;

        static GroupBox groupBox1;
        static Button btn_Sirala;
        static Button btn_AlfabetikSirala;
         
        static GroupBox groupBox2;
        static Button btn_Ekle;
        static Label lbl_Isim;
        static TextBox txtbox_Isim;
        static Label lbl_Yas;
        static NumericUpDown nup_Yas;
         
        static GroupBox groupBox3;
        static Label lbl_ID;
        static Button btn_ID;
        static NumericUpDown nup_ID;
         
        static GroupBox groupBox4;
        static Label lbl_AdAra;
        static TextBox txtbox_AdAra;
        static Button btn_AdAra;

        static GroupBox groupBox5;
        static Label lbl_Sil;
        static Button btn_Sil;
        static NumericUpDown nup_Sil;

        static Color groupBoxColor = Color.White, buttonColor = Color.LightGray;

        void InitializeComponent()
        {
            this.SuspendLayout();

            groupBox1 = new GroupBox();
            btn_Sirala = new Button();
            btn_AlfabetikSirala = new Button();

            this.Controls.Add(groupBox1);
            groupBox1.Location = new Point(5, 5);
            groupBox1.Size = new Size((this.ClientSize.Width / 2) - 10, this.ClientSize.Height - 10);
            groupBox1.Controls.Add(btn_Sirala);
            groupBox1.Controls.Add(btn_AlfabetikSirala);

            btn_Sirala.Location = new Point(5, 5);
            float btn_SiralaHeightF = groupBox1.ClientSize.Height * 0.1f;
            int btn_SiralaHeight = (int)Math.Round(btn_SiralaHeightF, MidpointRounding.AwayFromZero);
            btn_Sirala.Size = new Size(groupBox1.ClientSize.Width - 10, btn_SiralaHeight);
            btn_Sirala.Text = "Kullanıcıları Sırala";
            btn_Sirala.Click += GetUsers;
            
            btn_AlfabetikSirala.Location = new Point(btn_Sirala.Left, btn_Sirala.Bottom + 3);
            btn_AlfabetikSirala.Size = btn_Sirala.Size;
            btn_AlfabetikSirala.Text = "Alfabetik Sırala";
            btn_AlfabetikSirala.Font = btn_Sirala.Font;
            btn_AlfabetikSirala.Click += GetUsersAlphabetical;

            groupBox2 = new GroupBox();
            lbl_Isim = new Label();
            txtbox_Isim = new TextBox();
            lbl_Yas = new Label();
            nup_Yas = new NumericUpDown();
            btn_Ekle = new Button();

            this.Controls.Add(groupBox2);
            groupBox2.Location = new Point(groupBox1.Right + 5, 5);
            groupBox2.Size = new Size(groupBox1.Width, 1);
            groupBox2.Controls.Add(lbl_Isim);
            groupBox2.Controls.Add(txtbox_Isim);
            groupBox2.Controls.Add(lbl_Yas);    
            groupBox2.Controls.Add(nup_Yas);
            groupBox2.Controls.Add(btn_Ekle);

            lbl_Isim.Text = "İsim:";
            lbl_Isim.Location = new Point(5, 5);

            txtbox_Isim.Location = new Point(lbl_Isim.Right + 5, 5);
            txtbox_Isim.Size = new Size(groupBox2.ClientSize.Width - txtbox_Isim.Left - 5, lbl_Isim.Height);
            txtbox_Isim.KeyDown += txtbox_Isim_KeyDown;

            lbl_Yas.Text = "Yaş:";
            lbl_Yas.Font = lbl_Isim.Font;
            lbl_Yas.Size = lbl_Isim.Size;
            lbl_Yas.Location = new Point(5, lbl_Isim.Bottom + 5);

            nup_Yas.Location = new Point(txtbox_Isim.Left, txtbox_Isim.Bottom + 5);
            nup_Yas.Size = txtbox_Isim.Size;
            nup_Yas.KeyDown += nup_Yas_KeyDown;

            btn_Ekle.Location = new Point(5, lbl_Yas.Bottom + 5);
            btn_Ekle.Size = new Size(groupBox2.ClientSize.Width - 10, lbl_Yas.Height);
            btn_Ekle.Text = "EKLE";
            btn_Ekle.Font = btn_Sirala.Font;
            btn_Ekle.Click += AddUser;

            groupBox2.ClientSize = new Size(groupBox2.ClientSize.Width, groupBox2.ClientSize.Height - (groupBox2.ClientSize.Height - (btn_Ekle.Bottom + 5)));

            groupBox3 = new GroupBox();
            lbl_ID = new Label();
            nup_ID = new NumericUpDown();
            btn_ID = new Button();

            this.Controls.Add(groupBox3);
            groupBox3.Location = new Point(groupBox2.Left, groupBox2.Bottom + 5);
            groupBox3.Size = groupBox2.Size;
            groupBox3.Controls.Add(lbl_ID);
            groupBox3.Controls.Add(nup_ID);
            groupBox3.Controls.Add(btn_ID);

            lbl_ID.Text = "ID:";
            lbl_ID.Location = new Point(5, 5);

            nup_ID.Location = new Point(nup_Yas.Left, 5);
            nup_ID.Size = nup_Yas.Size;
            nup_ID.KeyDown += nup_ID_KeyDown;

            btn_ID.Text = "ID ile Ara";
            btn_ID.Size = btn_Ekle.Size;
            btn_ID.Location = new Point(btn_Ekle.Left, nup_ID.Bottom + 5);
            btn_ID.Click += LookupID;

            groupBox3.ClientSize = new Size(groupBox3.ClientSize.Width, groupBox3.ClientSize.Height - (groupBox3.ClientSize.Height - (btn_ID.Bottom + 5)));

            groupBox4 = new GroupBox();
            lbl_AdAra = new Label();
            txtbox_AdAra = new TextBox();
            btn_AdAra = new Button();

            this.Controls.Add(groupBox4);
            groupBox4.Size = groupBox3.Size;
            groupBox4.Location = new Point(groupBox3.Left, groupBox3.Bottom + 5);
            groupBox4.Controls.Add(lbl_AdAra);
            groupBox4.Controls.Add(txtbox_AdAra);
            groupBox4.Controls.Add(btn_AdAra);

            lbl_AdAra.Text = "İsim:";
            lbl_AdAra.Location = new Point(5, 5);

            txtbox_AdAra.Location = new Point(txtbox_Isim.Left, 5);
            txtbox_AdAra.Size = txtbox_Isim.Size;
            txtbox_AdAra.KeyDown += txtbox_AdAra_KeyDown;

            btn_AdAra.Text = "İsim ile Ara";
            btn_AdAra.Size = btn_Ekle.Size;
            btn_AdAra.Location = new Point(5, lbl_AdAra.Bottom + 5);
            btn_AdAra.Click += SearchByName;

            groupBox4.ClientSize = new Size(groupBox4.ClientSize.Width, groupBox4.ClientSize.Height - (groupBox4.ClientSize.Height - (btn_AdAra.Bottom + 5)));

            groupBox5 = new GroupBox();
            lbl_Sil = new Label();
            nup_Sil = new NumericUpDown();
            btn_Sil = new Button();

            this.Controls.Add(groupBox5);
            groupBox5.Location = new Point(groupBox4.Left, groupBox4.Bottom + 5);
            groupBox5.Size = groupBox3.Size;
            groupBox5.Controls.Add(lbl_Sil);
            groupBox5.Controls.Add(nup_Sil);
            groupBox5.Controls.Add(btn_Sil);

            lbl_Sil.Text = "ID:";
            lbl_Sil.Location = new Point(5, 5);

            nup_Sil.Location = new Point(nup_ID.Left, 5);
            nup_Sil.Size = nup_ID.Size;
            nup_Sil.KeyDown += nup_Sil_KeyDown;

            btn_Sil.Text = "Kullanıcı Sil";
            btn_Sil.Size = btn_ID.Size;
            btn_Sil.Location = new Point(btn_ID.Left, nup_Sil.Bottom + 5);
            btn_Sil.Click += Delete;

            groupBox5.ClientSize = new Size(groupBox5.ClientSize.Width, groupBox5.ClientSize.Height - (groupBox5.ClientSize.Height - (btn_Sil.Bottom + 5)));


            foreach (GroupBox gb in this.Controls)
            {
                gb.BackColor = groupBoxColor;

                foreach (Control c in gb.Controls)
                {
                    if (c.GetType() == typeof(Button))
                    {
                        Button b = c as Button;

                        b.BackColor = buttonColor;
                    }
                }
            }

            this.ResumeLayout(true);
        }

        public Form1() : base()
        {
            Rectangle ScreenRect = Screen.PrimaryScreen.WorkingArea;
            float FormHeightF = ScreenRect.Height * 0.7f;
            int FormHeight = (int)Math.Round(FormHeightF, MidpointRounding.AwayFromZero);
            this.ClientSize = new Size(ScreenRect.Width / 2, FormHeight);

            InitializeComponent();
        }

        static bool HasVerticalScrollBar(ListView LV)
        {
            int visibleItems = LV.ClientSize.Height / LV.GetItemRect(0).Height;
            return LV.Items.Count > visibleItems;
        }

        void createLV(List<User> users)
        {
            groupBox1.Controls.Remove(lv);
            lv.Dispose();

            lv = new ListView();
            lv.View = View.Details;

            lv.TabStop = false;

            lv.Left = btn_Sirala.Left;
            lv.Top = btn_AlfabetikSirala.Bottom + 10;

            lv.Width = btn_Sirala.Width;
            lv.Height = this.ClientSize.Height - lv.Top - 20;

            lv.Font = btn_Sirala.Font;

            ColumnHeader gorunmez = new ColumnHeader();
            gorunmez.Width = 0;
            gorunmez.Text = "";
            lv.Columns.Add(gorunmez);

            foreach (User user in users)
                lv.Items.Add(new ListViewItem(new[] { "", user.isim, user.yas.ToString(), user.ID.ToString() }));

            ColumnHeader isim = new ColumnHeader();
            isim.TextAlign = HorizontalAlignment.Center;
            isim.Width = HasVerticalScrollBar(lv) ? ((lv.ClientSize.Width - verticalScrollBarWidth) / 3) : (lv.ClientSize.Width / 3);
            isim.Text = "İsim";

            ColumnHeader yas = new ColumnHeader();
            yas.TextAlign = HorizontalAlignment.Center;
            yas.Width = HasVerticalScrollBar(lv) ? ((lv.ClientSize.Width - verticalScrollBarWidth) / 3) : (lv.ClientSize.Width / 3);
            yas.Text = "Yaş";

            ColumnHeader ID = new ColumnHeader();
            ID.TextAlign = HorizontalAlignment.Center;
            ID.Width = HasVerticalScrollBar(lv) ? ((lv.ClientSize.Width - verticalScrollBarWidth) / 3) : (lv.ClientSize.Width / 3);
            ID.Text = "ID";

            lv.Columns.Add(isim);
            lv.Columns.Add(yas);
            lv.Columns.Add(ID);

            groupBox1.Controls.Add(lv);
        }

        private async void GetUsers(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string btnText = btn.Text;
            btn.Text = "Yükleniyor...";

            List<User> users = new List<User>();

            try
            {
                users = await DataWorker.GetUsers(false);

                if (users.Count == 0)
                {
                    MessageBox.Show("Kullanıcı yok.");
                }

                else createLV(users);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            btn.Text = btnText;
        }

        private async void GetUsersAlphabetical(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string btnText = btn.Text;
            btn.Text = "Yükleniyor...";

            List<User> users = new List<User>();

            try
            {
                users = await DataWorker.GetUsers(true);

                if (users.Count == 0)
                {
                    MessageBox.Show("Kullanıcı yok.");
                }

                else createLV(users);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            btn.Text = btnText;
        }

        private async void AddUser(object sender, EventArgs e)
        {
            if (nup_Yas.Value < 0 || string.IsNullOrEmpty(txtbox_Isim.Text) || string.IsNullOrWhiteSpace(txtbox_Isim.Text))
            {
                MessageBox.Show("Lütfen \"İsim\" kısmına bir metin, \"Yaş\" kısmına bir sayı girdiğinizden emin olun.");
            }

            else
            {
                Button btn = sender as Button;
                string btnText = btn.Text;
                btn.Text = "Yükleniyor...";

                User user = new User();

                user.isim = txtbox_Isim.Text;
                user.yas = (long)nup_Yas.Value;

                try
                {
                    await DataWorker.AddUser(user);
                    GetUsers(btn_Sirala, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                txtbox_Isim.Text = "";
                nup_Yas.Value = 0;

                btn.Text = btnText;
            }
        }

        private async void LookupID(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string btnText = btn.Text;
            btn.Text = "Yükleniyor...";

            User user = new User();

            try
            {
                user = await DataWorker.GetByID((long)nup_ID.Value);

                if (user == null)
                {
                    MessageBox.Show("Kullanıcı bulunamadı.");
                }

                else createLV(new List<User>() { user });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            nup_ID.Value = 0;

            btn.Text = btnText;
        }

        private async void SearchByName(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string btnText = btn.Text;
            btn.Text = "Yükleniyor...";

            if (string.IsNullOrEmpty(txtbox_AdAra.Text) || string.IsNullOrWhiteSpace(txtbox_AdAra.Text) || string.IsNullOrWhiteSpace(txtbox_AdAra.Text[0].ToString()))
            {
                MessageBox.Show("Lütfen \"İsim\" kısmına bir metin girdiğinizden emin olun.");
            }
            else
            {
                User user = new User();

                try
                {
                    user = await DataWorker.SearchByName(txtbox_AdAra.Text);

                    if (user == null)
                    {
                        MessageBox.Show("Kullanıcı bulunamadı.");
                    }

                    else createLV(new List<User>() { user });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            txtbox_AdAra.Text = "";

            btn.Text = btnText;
        }

        private async void Delete(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string btnText = btn.Text;
            btn.Text = "Yükleniyor...";

            try
            {
                await DataWorker.Delete((long)nup_Sil.Value);
                GetUsers(btn_Sirala, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            nup_Sil.Value = 0;

            btn.Text = btnText;
        }

        private void txtbox_Isim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) AddUser(btn_Ekle, e);
        }

        private void nup_Yas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) AddUser(btn_Ekle, e);
        }

        private void txtbox_AdAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SearchByName(btn_AdAra, e);
        }

        private void nup_ID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) LookupID(btn_ID, e);
        }

        private void nup_Sil_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) Delete(btn_Sil, e);
        }
    }
}
