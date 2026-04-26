using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DungeonSpinnerWinForms
{
    public partial class MainForm : Form
    {
        private Game game;
        private bool inCombat;

        private PictureBox picHero;
        private PictureBox picEnemy;
        private Label lblHealth;
        private Label lblGold;
        private Label lblAttack;
        private Label lblFloor;
        private Label lblProgress;
        private Label lblEvent;
        private Label lblEnemyStats;
        private Label lblActiveBonus;  // Единая метка для активного бонуса (меч или щит)
        private ListBox listBoxLog;

        private Button btnSpin;
        private Button btnAttack;
        private Button btnHeal;
        private Button btnUseItem;
        private Button btnFlee;
        private Button btnDaily;
        private Button btnNewGame;

        public MainForm()
        {
            this.DoubleBuffered = true;
            InitializeComponent();
            this.Load += MainForm_Load;
        }

        private void InitializeComponent()
        {
            this.Text = "Dungeon Spinner";
            this.WindowState = FormWindowState.Maximized;

            string bgPath = Path.Combine(Application.StartupPath, "Images", "background.png");
            if (File.Exists(bgPath))
            {
                this.BackgroundImage = Image.FromFile(bgPath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                this.BackColor = Color.DarkSlateGray;
            }

            picHero = new PictureBox
            {
                Size = new Size(128, 128),
                Location = new Point(50, 50),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent
            };
            LoadImage(picHero, "hero.png");

            lblEnemyStats = new Label
            {
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.Red,
                BackColor = Color.FromArgb(128, 0, 0, 0),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            // Единая метка для активного бонуса (в координатах x=50, y=180)
            lblActiveBonus = new Label
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(128, 0, 0, 0),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false,
                Location = new Point(50, 180)
            };

            picEnemy = new PictureBox
            {
                Size = new Size(256, 256),
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Visible = false,
                BackColor = Color.Transparent
            };

            Font labelFont = new Font("Segoe UI", 14, FontStyle.Bold);
            lblHealth = CreateLabel(labelFont, Color.White, 50, 220);
            lblGold = CreateLabel(labelFont, Color.Gold, 50, 260);
            lblAttack = CreateLabel(labelFont, Color.White, 50, 300);
            lblFloor = CreateLabel(labelFont, Color.White, 50, 340);
            lblProgress = CreateLabel(labelFont, Color.White, 50, 380);
            lblEvent = CreateLabel(new Font("Segoe UI", 12), Color.Yellow, 50, 440);

            listBoxLog = new ListBox
            {
                Font = new Font("Consolas", 10),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                Size = new Size(400, 150),
                Location = new Point(50, 500)
            };

            btnSpin = CreateStyledButton("spin_button.png");
            btnAttack = CreateStyledButton("attack_button.png");
            btnHeal = CreateStyledButton("heal_button.png");
            btnUseItem = CreateStyledButton("item_button.png");
            btnFlee = CreateStyledButton("flee_button.png");
            btnDaily = CreateStyledButton("daily_button.png");
            btnNewGame = CreateStyledButton("newgame_button.png");

            btnHeal.Text = "💊 Лечиться (15💰)";
            btnHeal.TextAlign = ContentAlignment.BottomCenter;
            btnHeal.ImageAlign = ContentAlignment.TopCenter;

            TableLayoutPanel centerButtonPanel = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 5,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 5; i++)
            {
                centerButtonPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            }
            centerButtonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));

            centerButtonPanel.Controls.Add(btnSpin, 0, 0);
            centerButtonPanel.Controls.Add(btnAttack, 0, 1);
            centerButtonPanel.Controls.Add(btnHeal, 0, 2);
            centerButtonPanel.Controls.Add(btnUseItem, 0, 3);
            centerButtonPanel.Controls.Add(btnFlee, 0, 4);

            centerButtonPanel.Location = new Point(this.ClientSize.Width / 2 - 50, 120);

            TableLayoutPanel rightButtonPanel = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 2,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent
            };

            rightButtonPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            rightButtonPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            rightButtonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));

            rightButtonPanel.Controls.Add(btnDaily, 0, 0);
            rightButtonPanel.Controls.Add(btnNewGame, 0, 1);

            rightButtonPanel.Location = new Point(this.ClientSize.Width - 150, 70);

            this.Controls.Add(picHero);
            this.Controls.Add(picEnemy);
            this.Controls.Add(lblEnemyStats);
            this.Controls.Add(lblActiveBonus);
            this.Controls.Add(lblHealth);
            this.Controls.Add(lblGold);
            this.Controls.Add(lblAttack);
            this.Controls.Add(lblFloor);
            this.Controls.Add(lblProgress);
            this.Controls.Add(lblEvent);
            this.Controls.Add(listBoxLog);
            this.Controls.Add(centerButtonPanel);
            this.Controls.Add(rightButtonPanel);

            btnSpin.Click += BtnSpin_Click;
            btnAttack.Click += BtnAttack_Click;
            btnHeal.Click += BtnHeal_Click;
            btnUseItem.Click += BtnUseItem_Click;
            btnFlee.Click += BtnFlee_Click;
            btnDaily.Click += BtnDaily_Click;
            btnNewGame.Click += BtnNewGame_Click;

            this.Resize += (s, e) => {
                UpdateEnemyPosition();
                centerButtonPanel.Location = new Point(this.ClientSize.Width / 2 - 50, 120);
                rightButtonPanel.Location = new Point(this.ClientSize.Width - 150, 70);
            };
        }

        private void UpdateEnemyPosition()
        {
            int leftPanelRight = (this.ClientSize.Width / 2 - 50) + 100;
            int rightPanelLeft = this.ClientSize.Width - 150;
            int availableWidth = rightPanelLeft - leftPanelRight;
            int iconCenter = leftPanelRight + availableWidth / 2;
            int iconX = iconCenter - 128;
            int iconY = this.ClientSize.Height / 2 - 128;

            picEnemy.Location = new Point(iconX, iconY);
            lblEnemyStats.Location = new Point(iconX + 128 - lblEnemyStats.Width / 2, iconY + 260);
        }

        private Label CreateLabel(Font font, Color foreColor, int x, int y)
        {
            return new Label
            {
                Font = font,
                ForeColor = foreColor,
                BackColor = Color.FromArgb(40, 40, 40),
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        private Button CreateStyledButton(string imageName)
        {
            Button btn = new Button
            {
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(90, 80),
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(70, 70, 70),
                ImageAlign = ContentAlignment.MiddleCenter
            };

            string path = Path.Combine(Application.StartupPath, "Images", imageName);
            if (File.Exists(path))
            {
                using (Image original = Image.FromFile(path))
                {
                    btn.Image = new Bitmap(original, new Size(70, 70));
                }
            }
            else
            {
                btn.Text = Path.GetFileNameWithoutExtension(imageName);
            }

            return btn;
        }

        private void LoadImage(PictureBox pb, string fileName)
        {
            string path = Path.Combine(Application.StartupPath, "Images", fileName);
            if (File.Exists(path))
                pb.Image = Image.FromFile(path);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            game = new Game();
            game.UiUpdate += UpdateUI;
            game.LogEvent += AddLogMessage;
            game.CombatStateChanged += (combat) => { inCombat = combat; UpdateButtons(); };
            game.BonusChanged += UpdateBonusDisplay;
            UpdateButtons();
            game.StartNewGame();
        }

        private void UpdateBonusDisplay(bool hasSword, bool hasSekera, bool hasMace, bool hasShield)
        {
            if (lblActiveBonus.InvokeRequired)
            {
                lblActiveBonus.Invoke(new Action(() =>
                {
                    if (hasSword)
                    {
                        lblActiveBonus.Text = "⚔️ МЕЧ АКТИВЕН +5 к атаке (весь бой)";
                        lblActiveBonus.ForeColor = Color.OrangeRed;
                        lblActiveBonus.Visible = true;
                    }
                    else if (hasSekera)
                    {
                        lblActiveBonus.Text = "𓌏 СЕКИРА АКТИВНА +7 к атаке (весь бой)";
                        lblActiveBonus.ForeColor = Color.HotPink;
                        lblActiveBonus.Visible = true;
                    }
                    else if (hasMace)
                    {
                        lblActiveBonus.Text = "𓌉 БУЛАВА АКТИВНА +10 к урону (весь бой)";
                        lblActiveBonus.ForeColor = Color.Red;
                        lblActiveBonus.Visible = true;
                    }
                    else if (hasShield)
                    {
                        lblActiveBonus.Text = "🛡️ ЩИТ АКТИВЕН -10 к урону (весь бой)";
                        lblActiveBonus.ForeColor = Color.LightGreen;
                        lblActiveBonus.Visible = true;
                    }
                    else
                    {
                        lblActiveBonus.Visible = false;
                    }
                }));
            }
            else
            {
                if (hasSword)
                {
                    lblActiveBonus.Text = "⚔️ МЕЧ АКТИВЕН +5 к атаке (весь бой)";
                    lblActiveBonus.ForeColor = Color.OrangeRed;
                    lblActiveBonus.Visible = true;
                }
                else if (hasSekera)
                {
                    lblActiveBonus.Text = "𓌏 СЕКИРА АКТИВНА +7 к атаке (весь бой)";
                    lblActiveBonus.ForeColor = Color.HotPink;
                    lblActiveBonus.Visible = true;
                }
                else if (hasMace)
                {
                    lblActiveBonus.Text = "𓌉 БУЛАВА АКТИВНА +10 к атаке (весь бой)";
                    lblActiveBonus.ForeColor = Color.Red;
                    lblActiveBonus.Visible = true;
                }
                else if (hasShield)
                {
                    lblActiveBonus.Text = "🛡️ ЩИТ АКТИВЕН -10 к урону (весь бой)";
                    lblActiveBonus.ForeColor = Color.LightGreen;
                    lblActiveBonus.Visible = true;
                }
                else
                {
                    lblActiveBonus.Visible = false;
                }
            }
        }

        private void UpdateUI(Player player, int floor, int victories, bool fight)
        {
            lblHealth.Text = $"❤️ Здоровье: {player.Health}/{player.MaxHealth}";
            lblGold.Text = $"🪙 Золото: {player.Gold}";

            string attackText = $"⚔️ Атака: {player.AttackPower}-{player.AttackPower + 13}";
            if (player.HasSwordBonus)
                attackText += " +5";
            lblAttack.Text = attackText;
            if (player.HasSwordBonus)
                lblAttack.ForeColor = Color.OrangeRed;
            else if (player.HasSekeraBonus)
                lblAttack.ForeColor = Color.HotPink;
            else if (player.HasMaceBonus)
                lblAttack.ForeColor = Color.Red;
            else
                lblAttack.ForeColor = Color.White;

            lblFloor.Text = $"📍 Этаж: {floor}";
            lblProgress.Text = $"🏆 Побед до босса: {victories}/3";
            lblEvent.Text = fight ? "⚔️ РЕЖИМ БОЯ" : "🎡 Крути колесо!";
            btnHeal.Text = $"💊 Лечиться (15💰)";

            if (fight && game.CurrentState is CombatState combatState)
            {
                var enemy = combatState.GetEnemy();
                if (enemy != null)
                {
                    string imgName = GetEnemyImageName(enemy);
                    string path = Path.Combine(Application.StartupPath, "Images", imgName);
                    if (File.Exists(path))
                    {
                        picEnemy.Image = Image.FromFile(path);
                        picEnemy.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    else
                    {
                        picEnemy.Image = null;
                    }
                    picEnemy.Visible = true;

                    lblEnemyStats.Text = $"❤️ {enemy.Health} HP | 💔 {enemy.MinDamage}-{enemy.MaxDamage}";
                    lblEnemyStats.Visible = true;

                    int iconX = picEnemy.Location.X;
                    int iconY = picEnemy.Location.Y;
                    lblEnemyStats.Location = new Point(iconX + 128 - lblEnemyStats.Width / 2, iconY + 260);
                }
            }
            else
            {
                picEnemy.Visible = false;
                lblEnemyStats.Visible = false;
            }
        }

        private string GetEnemyImageName(Enemy enemy)
        {
            if (enemy is WeakMonster) return "monster_weak.png";
            if (enemy is PlanktonMonster) return "plankton.png";
            if (enemy is MediumMonster) return "monster_medium.png";
            if (enemy is HerobrineMonster) return "herobrine.png";
            if (enemy is StrongMonster) return "monster_strong.png";
            if (enemy is MegatronMonster) return "megatron.png";
            if (enemy is RottingKing) return "boss1.png";
            if (enemy is FireElemental) return "boss2.png";
            if (enemy is StoneGolem) return "boss3.png";
            if (enemy is IceDragon) return "boss4.png";
            if (enemy is AbyssLord) return "boss5.png";
            return "monster_weak.png";
        }

        private void UpdateButtons()
        {
            btnSpin.Enabled = !inCombat;
            btnAttack.Enabled = inCombat;
            btnHeal.Enabled = inCombat;
            btnUseItem.Enabled = inCombat && game.Player.Inventory.Count > 0;
            btnFlee.Enabled = inCombat;
            btnDaily.Enabled = !inCombat && game.CanGetDailyReward;
            btnNewGame.Enabled = !inCombat;
        }

        private void AddLogMessage(string msg)
        {
            if (listBoxLog.InvokeRequired)
                listBoxLog.Invoke(new Action(() => listBoxLog.Items.Insert(0, msg)));
            else
                listBoxLog.Items.Insert(0, msg);
            if (listBoxLog.Items.Count > 50) listBoxLog.Items.RemoveAt(listBoxLog.Items.Count - 1);
        }

        private void BtnNewGame_Click(object sender, EventArgs e) => game.StartNewGame();
        private void BtnSpin_Click(object sender, EventArgs e) { if (!inCombat) game.CurrentState.OnSpin(game); }
        private void BtnAttack_Click(object sender, EventArgs e) { if (inCombat) game.CurrentState.OnCombatAction(game, "attack"); }
        private void BtnHeal_Click(object sender, EventArgs e) { if (inCombat) game.CurrentState.OnCombatAction(game, "heal"); }
        private void BtnUseItem_Click(object sender, EventArgs e) { if (inCombat && game.Player.Inventory.Count > 0) game.CurrentState.OnCombatAction(game, "item"); }
        private void BtnFlee_Click(object sender, EventArgs e) { if (inCombat) game.CurrentState.OnCombatAction(game, "flee"); }
        private void BtnDaily_Click(object sender, EventArgs e)
        {
            if (game.CanGetDailyReward)
            {
                DailyRewardManager.GrantReward(game.Player);
                game.CanGetDailyReward = false;
                AddLogMessage("🎁 Ежедневная награда получена!");
                UpdateUI(game.Player, game.CurrentFloor, game.VictoriesThisFloor, inCombat);
            }
            else
            {
                AddLogMessage("❌ Уже получал сегодня.");
            }
        }
    }
}