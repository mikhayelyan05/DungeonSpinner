using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DungeonSpinnerWinForms
{
    // ---------- Игрок ----------
    public class Player
    {
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public int Gold { get; set; }
        public int AttackPower { get; set; }
        public List<Item> Inventory { get; private set; }
        public Item StartingItem { get; set; }

        // Бонусы для боя
        public bool HasShieldBonus { get; set; } = false;  // -10 к урону на весь бой
        public bool HasSwordBonus { get; set; } = false;   // +5 к атаке на весь бой
        public bool HasSekeraBonus { get; set; } = false;   // +7 к атаке на весь бой
        public bool HasMaceBonus { get; set; } = false;   // +10 к атаке на весь бой

        public Player()
        {
            MaxHealth = 100;
            Health = MaxHealth;
            Gold = 0;
            AttackPower = 12;
            Inventory = new List<Item>();
            StartingItem = null;
            HasShieldBonus = false;
            HasSwordBonus = false;
            HasSekeraBonus = false;
            HasMaceBonus = false;
        }

        public void Heal(int amount)
        {
            Health += amount;
            if (Health > MaxHealth) Health = MaxHealth;
        }

        public void TakeDamage(int amount)
        {
            // Если есть щит - уменьшаем урон на 10 (но не меньше 0)
            if (HasShieldBonus)
            {
                int reducedDamage = amount - 10;
                if (reducedDamage < 0) reducedDamage = 0;
                Health -= reducedDamage;
                if (Health < 0) Health = 0;
                return;
            }

            Health -= amount;
            if (Health < 0) Health = 0;
        }

        public int GetRandomDamage()
        {
            Random rand = new Random();
            int damage = rand.Next(AttackPower, AttackPower + 14);

            if (HasSwordBonus)
            {
                damage += 5;
            }

            if (HasSekeraBonus)
            {
                damage += 7;
            }

            if (HasMaceBonus)
            {
                damage += 10;
            }

            if (StartingItem is SwordItem sword && !sword.BonusApplied)
            {
                damage += 10;
                sword.BonusApplied = true;
            }
            return damage;
        }

        // Сброс бонусов после боя
        public void ResetBonuses()
        {
            HasShieldBonus = false;
            HasSwordBonus = false;
            HasSekeraBonus = false;
            HasMaceBonus = false;
        }
    }

    // ---------- Предметы ----------
    public abstract class Item
    {
        public string Name { get; protected set; }
    }

    public class SwordItem : Item
    {
        public bool BonusApplied { get; set; } = false;
        public SwordItem() { Name = "Меч ярости (+5 к атаке на бой)"; }
    }

    public class SekeraItem : Item
    {
        public bool BonusApplied { get; set; } = false;
        public SekeraItem() { Name = "Секира (+7 к атаке на бой)"; }
    }

    public class MaceItem : Item
    {
        public bool BonusApplied { get; set; } = false;
        public MaceItem() { Name = "Легендарная булава (+10 к атаке на бой)"; }
    }

    public class ShieldItem : Item
    {
        public bool Used { get; set; } = false;
        public ShieldItem() { Name = "Щит (-10 к урону на бой)"; }
    }

    // ---------- Враги ----------
    public abstract class Enemy
    {
        public string Name { get; protected set; }
        public string Icon { get; protected set; }
        public int Health { get; set; }
        public int MinDamage { get; protected set; }
        public int MaxDamage { get; protected set; }
        public int RewardGold { get; protected set; }
        public string SpecialAbility { get; protected set; } = "";
        public void TakeDamage(int amount) { Health -= amount; if (Health < 0) Health = 0; }
    }

    public class WeakMonster : Enemy
    {
        public WeakMonster() { Name = "Крыса"; Icon = "🐀"; Health = 20; MinDamage = 8; MaxDamage = 12; RewardGold = 15; }
    }
    public class PlanktonMonster : Enemy
    {
        public PlanktonMonster() { Name = "Планктон"; Icon = "🥒"; Health = 25; MinDamage = 10; MaxDamage = 15; RewardGold = 20; }
    }
    public class MediumMonster : Enemy
    {
        public MediumMonster() { Name = "Волк"; Icon = "🐺"; Health = 40; MinDamage = 12; MaxDamage = 18; RewardGold = 30; }
    }
    public class HerobrineMonster : Enemy
    {
        public HerobrineMonster() { Name = "Херобрин"; Icon = "🧊"; Health = 45; MinDamage = 13; MaxDamage = 20; RewardGold = 40; }
    }
    public class StrongMonster : Enemy
    {
        public StrongMonster() { Name = "Дракончик"; Icon = "🐉"; Health = 65; MinDamage = 18; MaxDamage = 25; RewardGold = 50; }
    }
    public class MegatronMonster : Enemy
    {
        public MegatronMonster() { Name = "Мегатрон"; Icon = "🤖"; Health = 70; MinDamage = 20; MaxDamage = 28; RewardGold = 60; }
    }

    // Боссы
    public class RottingKing : Enemy
    {
        public RottingKing() { Name = "Гнилой Король"; Icon = "👑"; Health = 60; MinDamage = 12; MaxDamage = 18; RewardGold = 100; }
    }
    public class FireElemental : Enemy
    {
        public FireElemental() { Name = "Огненный Элементаль"; Icon = "🔥"; Health = 85; MinDamage = 18; MaxDamage = 25; RewardGold = 150; SpecialAbility = "Каждые 3 хода +5 урона"; }
    }
    public class StoneGolem : Enemy
    {
        public StoneGolem() { Name = "Каменный Голем"; Icon = "🪨"; Health = 120; MinDamage = 20; MaxDamage = 30; RewardGold = 200; SpecialAbility = "Физический урон снижен вдвое"; }
    }
    public class IceDragon : Enemy
    {
        public IceDragon() { Name = "Ледяной Дракон"; Icon = "🐉"; Health = 150; MinDamage = 25; MaxDamage = 35; RewardGold = 250; SpecialAbility = "Может заморозить"; }
    }
    public class AbyssLord : Enemy
    {
        private bool revived = false;
        public AbyssLord() { Name = "Повелитель Бездны"; Icon = "🌑"; Health = 200; MinDamage = 30; MaxDamage = 40; RewardGold = 500; SpecialAbility = "Воскресает один раз с 30 HP"; }
        public void TryRevive() { if (!revived && Health <= 0) { Health = 30; revived = true; } }
    }

    // ---------- Фабрика врагов ----------
    public abstract class EnemyFactory
    {
        public abstract Enemy CreateMonster(int floor);
        public abstract Enemy CreateBoss(int floor);
    }

    public class DungeonEnemyFactory : EnemyFactory
    {
        private Random rand = new Random();
        public override Enemy CreateMonster(int floor)
        {
            int chance = rand.Next(100);
            if (floor == 1)
            {
                if (chance < 10) return new MediumMonster();
                if (chance < 70) return new WeakMonster();
                return new PlanktonMonster();
            }
            if (floor == 2)
            {
                if (chance < 20) return new WeakMonster();
                if (chance < 40) return new PlanktonMonster();
                if (chance < 70) return new MediumMonster();
                return new HerobrineMonster();
            }
            if (floor == 3)
            {
                if (chance < 10) return new WeakMonster();
                if (chance < 20) return new PlanktonMonster();
                if (chance < 40) return new MediumMonster();
                if (chance < 70) return new HerobrineMonster();
                return new StrongMonster();
            }
            if (floor == 4)
            {
                if (chance < 5) return new WeakMonster();
                if (chance < 10) return new PlanktonMonster();
                if (chance < 20) return new MediumMonster();
                if (chance < 35) return new HerobrineMonster();
                if (chance < 70) return new StrongMonster();
                return new MegatronMonster();
            }
            return chance < 50 ? new HerobrineMonster() : new MegatronMonster();
        }
        public override Enemy CreateBoss(int floor)
        {
            return floor switch
            {
                1 => new RottingKing(),
                2 => new FireElemental(),
                3 => new StoneGolem(),
                4 => new IceDragon(),
                5 => new AbyssLord(),
                _ => new RottingKing()
            };
        }
    }

    // ---------- Колесо удачи ----------
    public enum SpinResultType { Monster, Chest, Healer, Trap, Boss }
    public class SpinResult { public SpinResultType Type { get; set; } public Enemy Enemy { get; set; } }

    public class Spinner
    {
        private Game game;
        private Random rand = new Random();
        public Spinner(Game game) { this.game = game; }

        public SpinResult Spin()
        {
            int m = 35, c = 30, h = 20, t = 15;  // сундук 30%, босс отдельно
            int b = 0;

            int roll = rand.Next(100);
            if (roll < m) return new SpinResult { Type = SpinResultType.Monster, Enemy = game.EnemyFactory.CreateMonster(game.CurrentFloor) };
            roll -= m;
            if (roll < c) return new SpinResult { Type = SpinResultType.Chest };
            roll -= c;
            if (roll < h) return new SpinResult { Type = SpinResultType.Healer };
            roll -= h;
            if (roll < t) return new SpinResult { Type = SpinResultType.Trap };
            else return new SpinResult { Type = SpinResultType.Boss };
        }
    }

    // ---------- Паттерн Command ----------
    public interface ICommand { void Execute(Game game, Enemy enemy); }

    public class AttackCommand : ICommand
    {
        public void Execute(Game game, Enemy enemy)
        {
            int dmg = game.Player.GetRandomDamage();
            enemy.TakeDamage(dmg);
            game.RaiseLogEvent($"⚔️ Вы нанесли {dmg} урона.");
        }
    }

    public class HealCommand : ICommand
    {
        public void Execute(Game game, Enemy enemy)
        {
            if (game.Player.Gold >= 15)
            {
                game.Player.Gold -= 15;
                game.Player.Heal(15);
                game.RaiseLogEvent("💊 Вы восстановили 15 HP.");
            }
            else game.RaiseLogEvent("❌ Недостаточно золота для лечения! Нужно 15💰.");
        }
    }

    public class UseItemCommand : ICommand
    {
        private Item item;
        public UseItemCommand(Item item) { this.item = item; }
        public void Execute(Game game, Enemy enemy)
        {
            if (item is SwordItem)
            {
                game.RaiseLogEvent($"⚔️ {item.Name} активирован! +5 к атаке на этот бой.");
                game.Player.HasSwordBonus = true;
                game.RaiseBonusChanged(true, false, false, false);
            }
            else if (item is SekeraItem)
            {
                game.RaiseLogEvent($"𓌏 {item.Name} активирован! +7 к атаке на этот бой.");
                game.Player.HasSekeraBonus = true;
                game.RaiseBonusChanged(false, true, false, false);
            }
            else if (item is MaceItem)
            {
                game.RaiseLogEvent($"𓌉 {item.Name} активирован! +10 к атаке на этот бой.");
                game.Player.HasMaceBonus = true;
                game.RaiseBonusChanged(false, false, true, false);
            }
            else if (item is ShieldItem)
            {
                game.RaiseLogEvent($"🛡️ {item.Name} активирован! -10 к урону на этот бой.");
                game.Player.HasShieldBonus = true;
                game.RaiseBonusChanged(false, false, false, true);
            }
            else
                game.RaiseLogEvent($"🎒 Использован {item.Name}.");
            game.Player.Inventory.Remove(item);
        }
    }

    public class FleeCommand : ICommand
    {
        public void Execute(Game game, Enemy enemy)
        {
            game.Player.TakeDamage(50);
            game.RaiseLogEvent($"🏃 Вы сбежали с поля боя! -50 HP. Осталось {game.Player.Health} HP.");
            game.CurrentState.EndCombat(game, true, true);
        }
    }

    // ---------- Паттерн State ----------
    public abstract class GameState
    {
        public virtual void OnSpin(Game game) { }
        public virtual void OnCombatAction(Game game, string action) { }
        public virtual void EndCombat(Game game, bool victory, bool isFlee = false) { }
    }

    public class SpinState : GameState
    {
        public override void OnSpin(Game game)
        {
            // Проверяем, может ли выпасть босс (ТОЛЬКО после 3 побед)
            bool canSpawnBoss = game.VictoriesThisFloor >= 3;

            // Если можно, бросаем 33% шанс на босса (внезапно, до вращения колеса)
            if (canSpawnBoss)
            {
                Random rnd = new Random();
                if (rnd.Next(100) < 33)  // 33% шанс на босса
                {
                    game.RaiseLogEvent("👑 ВНЕЗАПНО! Босс решил явиться лично!");
                    var boss = game.EnemyFactory.CreateBoss(game.CurrentFloor);
                    game.CurrentState = new CombatState(boss, true);
                    game.RaiseCombatStateChanged(true);
                    game.RaiseUiUpdate();
                    return;
                }
            }

            // Если босс не выпал - крутим обычное колесо
            var spinner = new Spinner(game);
            var result = spinner.Spin();
            game.RaiseLogEvent($"🎡 Колесо показало: {result.Type}");

            switch (result.Type)
            {
                case SpinResultType.Monster:
                    game.RaiseLogEvent($"⚔️ Враг появился! Бой с {result.Enemy.Name}.");
                    game.CurrentState = new CombatState(result.Enemy, false);
                    game.RaiseCombatStateChanged(true);
                    game.RaiseUiUpdate();
                    break;

                case SpinResultType.Chest:
                    int gold = new Random().Next(10, 21);
                    game.Player.Gold += gold;
                    var chestRandom = new Random();
                    int chestChance = chestRandom.Next(100);

                    if (chestChance < 20)
                    {
                        int itemChance = chestRandom.Next(100);

                        if (itemChance < 50)
                        {
                            game.Player.Inventory.Add(new SwordItem());
                            game.RaiseLogEvent($"📦 Сундук! +{gold} золота и найден МЕЧ ЯРОСТИ!");
                        }
                        else if (itemChance < 80)
                        {
                            game.Player.Inventory.Add(new SekeraItem());
                            game.RaiseLogEvent($"📦 Сундук! +{gold} золота и найдена СЕКИРА!");
                        }
                        else if (itemChance < 90)
                        {
                            game.Player.Inventory.Add(new MaceItem());
                            game.RaiseLogEvent($"📦 Сундук! +{gold} золота и найдена ЛЕГЕНДАРНАЯ БУЛАВА!");
                        }
                        else
                        {
                            game.Player.Inventory.Add(new ShieldItem());
                            game.RaiseLogEvent($"📦 Сундук! +{gold} золота и найден ЩИТ!");
                        }
                    }
                    else
                        game.RaiseLogEvent($"📦 Сундук! +{gold} золота.");
                    game.SpinsSinceLastHeal++;
                    CheckFreeHeal(game);
                    game.RaiseUiUpdate();
                    break;

                case SpinResultType.Healer:
                    game.Player.Heal(10);
                    game.RaiseLogEvent($"💊 Лекарь восстановил 10 HP.");
                    game.SpinsSinceLastHeal = 0;
                    game.RaiseUiUpdate();
                    break;

                case SpinResultType.Trap:
                    game.Player.TakeDamage(20);
                    game.RaiseLogEvent($"⚡ Ловушка! -20 HP.");
                    game.SpinsSinceLastHeal++;
                    CheckFreeHeal(game);
                    game.RaiseUiUpdate();
                    if (game.Player.Health <= 0) game.CurrentState = new GameOverState();
                    break;

                case SpinResultType.Boss:
                    // Этот кейс не должен достигаться, но на всякий случай
                    if (game.VictoriesThisFloor >= 3)
                    {
                        game.RaiseLogEvent("👑 Босс! Готовься к битве.");
                        var boss = game.EnemyFactory.CreateBoss(game.CurrentFloor);
                        game.CurrentState = new CombatState(boss, true);
                        game.RaiseCombatStateChanged(true);
                        game.RaiseUiUpdate();
                    }
                    else
                    {
                        game.RaiseLogEvent("👑 Босс выпал, но ты ещё не набрал 3 победы! Вместо него монстр.");
                        var monster = game.EnemyFactory.CreateMonster(game.CurrentFloor);
                        game.CurrentState = new CombatState(monster, false);
                        game.RaiseCombatStateChanged(true);
                        game.RaiseUiUpdate();
                    }
                    break;
            }
        }

        private void CheckFreeHeal(Game game)
        {
            if (game.SpinsSinceLastHeal >= 3)
            {
                game.Player.Heal(20);
                game.RaiseLogEvent("✨ Бесплатное лечение (каждые 3 вращения) +20 HP.");
                game.SpinsSinceLastHeal = 0;
                game.RaiseUiUpdate();
            }
        }
    }

    public class CombatState : GameState
    {
        private Enemy enemy;
        private bool isBoss;

        public CombatState(Enemy enemy, bool isBoss)
        {
            this.enemy = enemy;
            this.isBoss = isBoss;
        }

        public Enemy GetEnemy() => enemy;

        public override void OnCombatAction(Game game, string action)
        {
            switch (action)
            {
                case "attack":
                    new AttackCommand().Execute(game, enemy);
                    game.RaiseUiUpdate();

                    if (enemy.Health <= 0)
                    {
                        EndCombat(game, true, false);
                        return;
                    }

                    int damage = new Random().Next(enemy.MinDamage, enemy.MaxDamage + 1);
                    game.Player.TakeDamage(damage);
                    game.RaiseLogEvent($"{enemy.Name} атакует! -{damage} HP.");
                    game.RaiseUiUpdate();

                    if (game.Player.Health <= 0)
                        EndCombat(game, false, false);
                    break;

                case "heal":
                    new HealCommand().Execute(game, enemy);
                    game.RaiseUiUpdate();
                    break;

                case "item":
                    if (game.Player.Inventory.Count > 0)
                    {
                        ShowInventoryAndUse(game);
                    }
                    break;

                case "flee":
                    if (!isBoss)
                    {
                        new FleeCommand().Execute(game, enemy);
                    }
                    break;
            }
        }

        // Отображение инвентаря с выбором предмета
        private void ShowInventoryAndUse(Game game)
        {
            if (game.Player.Inventory.Count == 0)
            {
                game.RaiseLogEvent("Инвентарь пуст!");
                return;
            }

            string message = "Выбери предмет для использования:\n\n";
            for (int i = 0; i < game.Player.Inventory.Count; i++)
            {
                message += $"{i + 1}. {game.Player.Inventory[i].Name}\n";
            }
            message += "\n0. Отмена";

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                message,
                "Инвентарь",
                "",
                -1, -1);

            if (int.TryParse(input, out int choice) && choice > 0 && choice <= game.Player.Inventory.Count)
            {
                Item selectedItem = game.Player.Inventory[choice - 1];
                new UseItemCommand(selectedItem).Execute(game, enemy);
            }
            else
            {
                game.RaiseLogEvent("Использование предмета отменено.");
            }
        }

        public override void EndCombat(Game game, bool victory, bool isFlee = false)
        {
            game.RaiseCombatStateChanged(false);

            if (victory)
            {
                if (!isFlee)
                {
                    game.Player.Gold += enemy.RewardGold;
                    game.RaiseLogEvent($"✅ Победа! +{enemy.RewardGold} золота.");
                }
                else
                {
                    game.RaiseLogEvent($"🏃 Вы сбежали, но победа над монстром засчитана!");
                }

                if (!isBoss)
                {
                    game.VictoriesThisFloor++;
                    if (game.VictoriesThisFloor >= 3)
                        game.RaiseLogEvent("🏆 Ты набрал 3 победы! Теперь можно вызвать босса.");
                }
                else
                {
                    game.CurrentFloor++;
                    game.VictoriesThisFloor = 0;

                    if (game.CurrentFloor > 5)
                    {
                        game.CurrentState = new VictoryState();
                        game.RaiseUiUpdate();
                        game.RaiseLogEvent("🎉 ПОЗДРАВЛЯЮ! Ты прошёл Dungeon Spinner!");
                        return;
                    }
                }

                // Сброс бонусов после боя
                game.Player.ResetBonuses();
                game.RaiseBonusChanged(false, false, false, false);

                if (game.Player.StartingItem is SwordItem sword) sword.BonusApplied = true;
                if (game.Player.StartingItem is ShieldItem shield) shield.Used = true;

                game.CurrentState = new SpinState();
                game.RaiseUiUpdate();
            }
            else
            {
                game.Player.ResetBonuses();
                game.RaiseBonusChanged(false, false, false, false);
                game.RaiseLogEvent("💀 Ты погиб... Игра окончена.");
                game.CurrentState = new GameOverState();
                game.RaiseUiUpdate();
            }
        }
    }

    public class GameOverState : GameState { }
    public class VictoryState : GameState { }
    public class MenuState : GameState { }

    // ---------- Ежедневные награды ----------
    public static class DailyRewardManager
    {
        private static Random rand = new Random();
        public static void GrantReward(Player player)
        {
            int r = rand.Next(100);
            if (r < 40)
            {
                int g = rand.Next(50, 101);
                player.Gold += g;
                System.Windows.Forms.MessageBox.Show($"Ежедневная награда! +{g} золота.");
            }
            else if (r < 85)
            {
                player.Inventory.Add(new SwordItem());
                System.Windows.Forms.MessageBox.Show($"Ежедневная награда! Вы получили МЕЧ ЯРОСТИ (+5 к атаке на бой)!");
            }
            else if (r < 95)
            {
                player.Inventory.Add(new SekeraItem());
                System.Windows.Forms.MessageBox.Show($"Ежедневная награда! Вы получили СЕКИРУ (+7 к атаке на бой)!");
            }
            else if (r < 99)
            {
                player.Inventory.Add(new ShieldItem());
                System.Windows.Forms.MessageBox.Show($"Ежедневная награда! Вы получили ЩИТ (-10 к урону на бой)!");
            }
            else
            {
                player.Inventory.Add(new MaceItem());
                System.Windows.Forms.MessageBox.Show($"Ежедневная награда! Вы получили ЛЕГЕНДАРНУЮ БУЛАВУ (+10 к атаке на бой)!");
            }
        }
    }

    // ---------- Главный класс Game ----------
    public class Game
    {
        public Player Player { get; private set; }
        public int CurrentFloor { get; set; } = 1;
        public int VictoriesThisFloor { get; set; } = 0;
        public int SpinsSinceLastHeal { get; set; } = 0;
        public EnemyFactory EnemyFactory { get; private set; }
        public bool CanGetDailyReward { get; set; } = true;
        public GameState CurrentState { get; set; }

        public event Action<Player, int, int, bool> UiUpdate;
        public event Action<string> LogEvent;
        public event Action<bool> CombatStateChanged;
        public event Action<bool, bool, bool, bool> BonusChanged;

        public Game()
        {
            EnemyFactory = new DungeonEnemyFactory();
            Player = new Player();
            CurrentState = new MenuState();
        }

        public void RaiseUiUpdate()
        {
            UiUpdate?.Invoke(Player, CurrentFloor, VictoriesThisFloor, CurrentState is CombatState);
        }

        public void RaiseLogEvent(string msg)
        {
            LogEvent?.Invoke(msg);
        }

        public void RaiseCombatStateChanged(bool inCombat)
        {
            CombatStateChanged?.Invoke(inCombat);
        }

        public void RaiseBonusChanged(bool hasSword, bool hasSekera, bool hasMace, bool hasShield)
        {
            BonusChanged?.Invoke(hasSword, hasSekera, hasMace, hasShield);
        }

        public void StartNewGame()
        {
            Player = new Player();
            CurrentFloor = 1;
            VictoriesThisFloor = 0;
            SpinsSinceLastHeal = 0;
            CanGetDailyReward = true;

            // Создаём форму выбора стартового предмета
            Form choiceForm = new Form();
            choiceForm.Text = "Стартовый предмет";
            choiceForm.Size = new System.Drawing.Size(300, 150);
            choiceForm.StartPosition = FormStartPosition.CenterParent;
            choiceForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            choiceForm.MaximizeBox = false;
            choiceForm.MinimizeBox = false;

            Button btnSword = new Button();
            btnSword.Text = "Меч (+5 к атаке)";
            btnSword.Size = new System.Drawing.Size(120, 40);
            btnSword.Location = new System.Drawing.Point(20, 20);
            btnSword.Click += (s, e) => {
                Player.Inventory.Add(new SwordItem());
                choiceForm.Close();
            };

            Button btnShield = new Button();
            btnShield.Text = "Щит (-10 к урону)";
            btnShield.Size = new System.Drawing.Size(120, 40);
            btnShield.Location = new System.Drawing.Point(150, 20);
            btnShield.Click += (s, e) => {
                Player.Inventory.Add(new ShieldItem());
                choiceForm.Close();
            };

            Button btnSkip = new Button();
            btnSkip.Text = "Пропустить";
            btnSkip.Size = new System.Drawing.Size(100, 30);
            btnSkip.Location = new System.Drawing.Point(90, 70);
            btnSkip.Click += (s, e) => {
                choiceForm.Close();
            };

            choiceForm.Controls.Add(btnSword);
            choiceForm.Controls.Add(btnShield);
            choiceForm.Controls.Add(btnSkip);
            choiceForm.ShowDialog();

            CurrentState = new SpinState();
            RaiseUiUpdate();
            RaiseLogEvent("Добро пожаловать в Dungeon Spinner!");
        }
    }
}
