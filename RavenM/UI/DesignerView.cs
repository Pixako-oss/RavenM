using System.Collections.Generic;
using System.Linq;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// Where players put their own divisions together.
    /// </summary>
    public class DesignerView
    {
        private const float LIST_WIDTH = 420f;
        private const float PICKER_WIDTH = 460f;
        private static readonly string[] SLOT_NAMES = { "PRIMARY", "SECONDARY", "GEAR", "LARGE GEAR" };
        private static readonly Color SELECTED = new Color(0.2f, 0.45f, 1f, 0.6f);

        // To tell the groups of soldiers apart.
        internal static readonly Color[] GROUP_COLORS =
        {
            new Color(0.45f, 0.7f, 1f), new Color(1f, 0.75f, 0.3f), new Color(0.5f, 0.9f, 0.5f),
            new Color(1f, 0.5f, 0.45f), new Color(0.8f, 0.6f, 1f), new Color(0.4f, 0.9f, 0.9f),
        };
        private static readonly Color MISSING = new Color(1f, 1f, 1f, 0.12f);

        private DivisionDesign design;

        // The name under which it was saved, or null if it is new or ready-made.
        private string savedName;
        private bool hasChanged;
        private bool confirmDelete;
        private string message = string.Empty;
        private bool isError;
        private int group;
        private int slot;
        // Is the list for the icons open, and not the one for the weapons?
        private bool isChoosingIcon;
        private Vector2 listScroll, pickerScroll;

        public bool IsOpen { get; private set; }

        public void Open(StrategyModel model)
        {
            IsOpen = true;
            model.RefreshPictures();
            var first = model.OwnDesigns.FirstOrDefault();
            if (first != null)
                Load(first, first.Name);
            else
                StartNew(model, model.Designs[0]);
        }

        public void Close() => IsOpen = false;

        private void Load(DivisionDesign source, string name)
        {
            design = source.Copy();
            savedName = name;
            hasChanged = name == null;
            confirmDelete = false;
            message = string.Empty;
            group = slot = 0;
            isChoosingIcon = false;
            pickerScroll = Vector2.zero;
        }

        private void StartNew(StrategyModel model, DivisionDesign source)
        {
            Load(source, null);
            string name = source.Name;
            if (name.Length > DivisionDesign.MAX_NAME - 4)
                name = name.Substring(0, DivisionDesign.MAX_NAME - 4);
            int number = 2;
            while (model.Designs.Concat(model.OwnDesigns).Any(x => x.Name == $"{name} {number}"))
                number++;
            design.Name = $"{name} {number}";
        }

        private void Change()
        {
            // Each plane has one pilot.
            if (design.IsAir)
                design.Soldiers[0].Count = Mathf.Max(1, design.VehicleCount);
            hasChanged = true;
            message = string.Empty;
        }

        public void Draw(StrategyModel model)
        {
            design.UpdatePrices(model.Arsenal);
            float bottom = MenuGui.Height - 190f;
            MenuGui.Label(new Rect(24f, 14f, 800f, 56f), "MY DIVISIONS", 42, MenuGui.TEXT);

            if (DrawList(model, new Rect(24f, 84f, LIST_WIDTH, bottom - 84f)))
                return;
            float x = 24f + LIST_WIDTH + 30f;
            float pickerX = MenuGui.Width - PICKER_WIDTH - 24f;
            DrawDesign(model, x, 84f, pickerX - x - 30f);
            var picker = new Rect(pickerX, 84f, PICKER_WIDTH, bottom - 84f);
            if (isChoosingIcon)
                DrawIconPicker(picker);
            else
                DrawPicker(model, picker);

            if (MenuGui.Button(new Rect(MenuGui.Width - 284f, MenuGui.Height - 72f, 260f, 54f), "BACK TO THE MAP", 22))
                Close();
        }

        /// <returns>did another design get opened?</returns>
        private bool DrawList(StrategyModel model, Rect area)
        {
            float height = 84f + (model.Designs.Count + model.OwnDesigns.Count) * 60f + (model.OwnDesigns.Count == 0 ? 50f : 0f);
            float width = area.width - 24f;
            listScroll = MenuGui.BeginScroll(area, listScroll, height);
            float y = 0f;
            DivisionDesign clicked = null;
            bool isOwn = false;

            MenuGui.Label(new Rect(0f, y, width, 36f), "YOUR DESIGNS", 20, MenuGui.DIM);
            y += 40f;
            if (model.OwnDesigns.Count == 0)
            {
                MenuGui.Label(new Rect(0f, y, width, 46f), "None yet. Change one and press SAVE. They stay for all later games.", 17, MenuGui.DIM, TextAnchor.UpperLeft, wrap: true);
                y += 50f;
            }
            foreach (var other in model.OwnDesigns)
            {
                if (StrategyView.DrawDesign(new Rect(0f, y, width, 56f), other, true, other.Name == savedName))
                {
                    clicked = other;
                    isOwn = true;
                }
                y += 60f;
            }
            MenuGui.Label(new Rect(0f, y, width, 36f), "READY-MADE, CLICK TO COPY", 20, MenuGui.DIM);
            y += 40f;
            foreach (var other in model.Designs)
            {
                if (StrategyView.DrawDesign(new Rect(0f, y, width, 56f), other, true))
                    clicked = other;
                y += 60f;
            }
            MenuGui.EndScroll();

            if (clicked == null)
                return false;
            if (isOwn)
                Load(clicked, clicked.Name);
            else
                StartNew(model, clicked);
            return true;
        }

        private static bool Small(float x, float y, string text, bool enabled) => MenuGui.Button(new Rect(x, y, 40f, 44f), text, 24, enabled);

        private void DrawDesign(StrategyModel model, float x, float y, float width)
        {
            var sign = new Rect(x, y, 66f, 50f);
            MenuGui.Fill(sign, isChoosingIcon ? SELECTED : MenuGui.BAR);
            DivisionIcons.Draw(new Rect(x + 6f, y + 6f, 54f, 38f), design, Color.white);
            if (MenuGui.Clickable(sign))
            {
                isChoosingIcon = true;
                pickerScroll = Vector2.zero;
            }
            string name = MenuGui.TextField(new Rect(x + 72f, y, width - 422f, 50f), design.Name, DivisionDesign.MAX_NAME, "Name", "RavenM.DivisionName");
            if (name != design.Name)
            {
                design.Name = name;
                Change();
            }
            for (int i = 0; i < 3; i++)
            {
                bool isNaval = i == 1, isAir = i == 2;
                bool isCurrent = design.IsNaval == isNaval && design.IsAir == isAir;
                if (MenuGui.Button(new Rect(x + width - 340f + i * 115f, y, 110f, 50f), isNaval ? "NAVAL" : isAir ? "AIR" : "LAND", 20, true, isCurrent ? SELECTED : (Color?)null) && !isCurrent)
                {
                    // Never more than one of them, so the old vehicles go.
                    if (isAir || design.IsAir)
                    {
                        design.Soldiers.Clear();
                        design.Soldiers.Add(isAir ? DivisionDesign.Pilots(1) : new SoldierGroup { Count = 10, Weapons = new[] { "@ASSAULT", "@HANDGUNS", "@GRENADES", string.Empty } });
                        group = slot = 0;
                    }
                    design.IsNaval = isNaval;
                    design.IsAir = isAir;
                    design.Vehicles.Clear();
                    if (isNaval || isAir)
                        design.Vehicles.Add(new VehicleGroup { Kind = Arsenal.Vehicles.First(design.Fits).Id });
                    Change();
                }
            }
            y += 66f;

            int soldiers = design.SoldierCount;
            int maxSoldiers = design.IsAir ? DivisionDesign.MAX_PLANES : DivisionDesign.MAX_SOLDIERS;
            MenuGui.Label(new Rect(x, y, width, 34f), design.IsAir ? "PILOTS: ONE FOR EACH PLANE" : $"SOLDIERS: {soldiers} OF {maxSoldiers}", 21, MenuGui.TEXT);
            // All soldiers next to each other.
            for (int i = 0, first = 0; i <= design.Soldiers.Count; i++)
            {
                int end = i < design.Soldiers.Count ? first + design.Soldiers[i].Count : maxSoldiers;
                for (; first < end && first < maxSoldiers; first++)
                    Icons.Draw(new Rect(x + (design.IsAir ? 340f : 262f) + first * 17f, y + 5f, 24f, 24f), "soldier", i < design.Soldiers.Count ? GROUP_COLORS[i % GROUP_COLORS.Length] : MISSING);
            }
            MenuGui.Label(new Rect(x + width - 110f, y, 60f, 34f), "EACH", 15, MenuGui.DIM, TextAnchor.MiddleRight);
            y += 38f;
            float slotsX = x + 182f;
            float slotWidth = (width - 182f - 104f) / 4f;
            for (int i = 0; i < design.Soldiers.Count; i++)
            {
                var item = design.Soldiers[i];
                if (!design.IsAir && Small(x, y + 8f, "-", item.Count > 1))
                {
                    item.Count--;
                    Change();
                }
                MenuGui.Label(new Rect(x + 42f, y + 8f, 44f, 44f), item.Count.ToString(), 22, MenuGui.TEXT, TextAnchor.MiddleCenter);
                if (!design.IsAir && Small(x + 88f, y + 8f, "+", soldiers < DivisionDesign.MAX_SOLDIERS))
                {
                    item.Count++;
                    Change();
                }
                Icons.Draw(new Rect(x + 138f, y + 13f, 34f, 34f), Icons.GetRole(item, model.Arsenal, out _), GROUP_COLORS[i % GROUP_COLORS.Length]);
                for (int j = 0; j < 4; j++)
                {
                    var weapon = model.Arsenal.FindWeapon(item.Weapons[j]);
                    bool isMissing = weapon == null && item.Weapons[j] != string.Empty;
                    var cell = new Rect(slotsX + j * slotWidth, y, slotWidth - 5f, 60f);
                    bool isSelected = !isChoosingIcon && group == i && slot == j;
                    MenuGui.Fill(cell, isSelected ? SELECTED : MenuGui.BAR);
                    if (weapon != null)
                        DrawWeapon(model, weapon, new Rect(cell.x + 6f, cell.y + 3f, cell.width - 12f, 36f));
                    MenuGui.Label(new Rect(cell.x + 2f, cell.y + 39f, cell.width - 4f, 20f), isMissing ? item.Weapons[j] + "?" : weapon?.Name ?? "-", 12, isMissing ? MenuGui.RED : MenuGui.DIM,
                        TextAnchor.MiddleCenter);
                    if (MenuGui.Clickable(cell))
                    {
                        group = i;
                        slot = j;
                        isChoosingIcon = false;
                        pickerScroll = Vector2.zero;
                    }
                }
                MenuGui.Label(new Rect(x + width - 110f, y, 60f, 60f), $"${item.Price}", 18, MenuGui.YELLOW, TextAnchor.MiddleRight);
                if (!design.IsAir && Small(x + width - 42f, y + 8f, "x", design.Soldiers.Count > 1))
                {
                    design.Soldiers.RemoveAt(i);
                    group = Mathf.Clamp(group, 0, design.Soldiers.Count - 1);
                    Change();
                    return;
                }
                y += 64f;
            }
            if (!design.IsAir && design.Soldiers.Count < DivisionDesign.MAX_GROUPS)
            {
                if (MenuGui.Button(new Rect(x, y, 300f, 44f), "ADD OTHER SOLDIERS", 18))
                {
                    // One of the others takes the new weapons if there is no space.
                    if (soldiers >= DivisionDesign.MAX_SOLDIERS)
                        design.Soldiers.OrderByDescending(s => s.Count).First().Count--;
                    design.Soldiers.Add(new SoldierGroup { Count = 1, Weapons = new[] { "@ASSAULT", "@HANDGUNS", "@GRENADES", string.Empty } });
                    group = design.Soldiers.Count - 1;
                    slot = 0;
                    Change();
                }
                y += 50f;
            }
            y += 2f;

            int vehicles = design.VehicleCount;
            MenuGui.Label(new Rect(x, y, width, 34f), $"{(design.IsNaval ? "SHIPS" : design.IsAir ? "PLANES" : "VEHICLES")}: {vehicles} OF {design.MaxVehicles}", 21, MenuGui.TEXT);
            y += 38f;
            const int COLUMNS = 4;
            float column = (width + 6f) / COLUMNS;
            var kinds = Arsenal.Vehicles.Where(design.Fits).ToList();
            for (int i = 0; i < kinds.Count; i++)
            {
                var kind = kinds[i];
                var card = new Rect(x + i % COLUMNS * column, y + i / COLUMNS * 98f, column - 6f, 92f);
                var item = design.Vehicles.Find(v => v.Kind == kind.Id);
                int count = item?.Count ?? 0;
                MenuGui.Fill(card, count > 0 ? new Color(0.2f, 0.45f, 1f, 0.28f) : new Color(1f, 1f, 1f, 0.06f));
                MenuGui.Label(new Rect(card.x + 8f, card.y + 2f, card.width - 60f, 24f), kind.Name, 15, count > 0 ? MenuGui.TEXT : MenuGui.DIM);
                MenuGui.Label(new Rect(card.xMax - 58f, card.y + 2f, 50f, 24f), $"${kind.Price}", 16, MenuGui.YELLOW, TextAnchor.MiddleRight);
                var place = new Rect(card.x + 4f, card.y + 26f, card.width - 100f, 62f);
                var tint = count > 0 ? Color.white : new Color(1f, 1f, 1f, 0.6f);
                var photo = model.GetVehiclePicture(kind);
                if (photo != null)
                    photo.Draw(place, tint);
                else
                    Icons.Draw(new Rect(place.x + 4f, place.y + 4f, place.width - 8f, place.height - 8f), kind.Id, tint);

                float buttons = card.xMax - 94f;
                if (MenuGui.Button(new Rect(buttons, card.y + 40f, 30f, 40f), "-", 22, count > 0))
                {
                    if (--item.Count == 0)
                        design.Vehicles.Remove(item);
                    Change();
                    return;
                }
                MenuGui.Label(new Rect(buttons + 30f, card.y + 40f, 28f, 40f), count.ToString(), 22, count > 0 ? MenuGui.TEXT : MenuGui.DIM, TextAnchor.MiddleCenter);
                if (MenuGui.Button(new Rect(buttons + 58f, card.y + 40f, 30f, 40f), "+", 22, vehicles < design.MaxVehicles))
                {
                    if (item == null)
                        design.Vehicles.Add(new VehicleGroup { Kind = kind.Id });
                    else
                        item.Count++;
                    Change();
                    return;
                }
            }

            DrawResult(model, x, MenuGui.Height - 190f - 64f, width);
        }

        internal static void DrawWeapon(StrategyModel model, WeaponKind weapon, Rect area)
        {
            var picture = model.GetWeaponPicture(weapon);
            if (picture != null)
                picture.Draw(area, Color.white);
            else
                Icons.Draw(area, weapon.Kind, new Color(0.85f, 0.87f, 0.9f));
        }

        private void DrawResult(StrategyModel model, float x, float y, float width)
        {
            MenuGui.Label(new Rect(x, y, 170f, 54f), $"${design.Price}", 36, MenuGui.YELLOW);
            string error = design.Check(model.Arsenal);
            string text = error ?? (message != string.Empty ? message : $"Takes {Mathf.CeilToInt(StrategyState.GetBuildTime(design))} seconds to build");
            MenuGui.Label(new Rect(x + 180f, y, width - 530f, 54f), text, 17, error != null || message != string.Empty && isError ? MenuGui.YELLOW : message != string.Empty ? MenuGui.GREEN : MenuGui.DIM,
                TextAnchor.MiddleLeft, wrap: true);

            if (savedName != null && MenuGui.Button(new Rect(x + width - 340f, y, 160f, 54f), confirmDelete ? "REALLY?" : "DELETE", 20))
            {
                if (!confirmDelete)
                {
                    confirmDelete = true;
                    return;
                }
                string problem = model.DeleteDesign(savedName);
                savedName = null;
                confirmDelete = false;
                hasChanged = true;
                isError = problem != null;
                message = problem ?? "Deleted. Divisions that you have built stay.";
            }
            if (MenuGui.Button(new Rect(x + width - 170f, y, 170f, 54f), "SAVE", 22, error == null && hasChanged, new Color(0.12f, 0.35f, 0.14f)))
            {
                string problem = model.SaveDesign(design, savedName);
                isError = problem != null;
                message = problem ?? "Saved. You can build it in every game.";
                if (problem == null)
                {
                    savedName = design.Name;
                    hasChanged = false;
                }
            }
        }

        private void DrawIconPicker(Rect area)
        {
            const int COLUMNS = 6;
            const float TITLE = 36f;
            MenuGui.Label(new Rect(area.x, area.y, area.width, 40f), "CHOOSE: ICON", 22, MenuGui.TEXT);
            float width = area.width - 24f;
            float cell = (width + 6f) / COLUMNS;
            float height = 60f + DivisionIcons.GROUPS.Sum(x => TITLE + (x.Icons.Length + COLUMNS - 1) / COLUMNS * cell + 8f);
            pickerScroll = MenuGui.BeginScroll(new Rect(area.x, area.y + 48f, area.width, area.height - 48f), pickerScroll, height);

            var automatic = new Rect(0f, 0f, width, 54f);
            MenuGui.Fill(automatic, design.Icon == string.Empty ? SELECTED : new Color(1f, 1f, 1f, 0.06f));
            DivisionIcons.Draw(new Rect(8f, 8f, 52f, 38f), DivisionIcons.GetUsual(design), Color.white);
            MenuGui.Label(new Rect(76f, 0f, width - 80f, 54f), "Automatic, by what it is made of", 18, MenuGui.GREEN);
            if (MenuGui.Clickable(automatic))
                SetIcon(string.Empty);

            float y = 60f;
            foreach (var part in DivisionIcons.GROUPS)
            {
                MenuGui.Label(new Rect(0f, y, width, TITLE), part.Name, 18, MenuGui.DIM);
                y += TITLE;
                for (int i = 0; i < part.Icons.Length; i++)
                {
                    var place = new Rect(i % COLUMNS * cell, y + i / COLUMNS * cell, cell - 6f, cell - 6f);
                    MenuGui.Fill(place, design.Icon == part.Icons[i] ? SELECTED : new Color(1f, 1f, 1f, 0.06f));
                    DivisionIcons.Draw(new Rect(place.x + 9f, place.y + 9f, place.width - 18f, place.height - 18f), part.Icons[i], Color.white);
                    if (MenuGui.Clickable(place))
                        SetIcon(part.Icons[i]);
                }
                y += (part.Icons.Length + COLUMNS - 1) / COLUMNS * cell + 8f;
            }
            MenuGui.EndScroll();
        }

        private void SetIcon(string icon)
        {
            if (design.Icon == icon)
                return;
            design.Icon = icon;
            Change();
        }

        private void DrawPicker(StrategyModel model, Rect area)
        {
            var item = design.Soldiers[Mathf.Clamp(group, 0, design.Soldiers.Count - 1)];
            // Who gets it.
            string role = Icons.GetRole(item, model.Arsenal, out string roleName);
            var color = GROUP_COLORS[Mathf.Clamp(group, 0, GROUP_COLORS.Length - 1)];
            var face = new Rect(area.x, area.y, 84f, 84f);
            MenuGui.Fill(face, MenuGui.BAR);
            var portrait = model.GetSoldierPicture();
            if (portrait != null)
                portrait.Draw(face, Color.white);
            else
                Icons.Draw(new Rect(face.x + 10f, face.y + 10f, 64f, 64f), "soldier", color);
            Icons.Draw(new Rect(area.x + 100f, area.y + 6f, 32f, 32f), role, color);
            MenuGui.Label(new Rect(area.x + 142f, area.y + 2f, area.width - 142f, 40f), $"{item.Count} x {(design.IsAir ? "Pilot" : roleName)}", 22, MenuGui.TEXT);
            MenuGui.Label(new Rect(area.x + 100f, area.y + 44f, area.width - 100f, 36f), $"CHOOSE: {SLOT_NAMES[slot]}", 20, MenuGui.DIM);

            const float ROW = 62f;
            var weapons = new List<WeaponKind> { new WeaponKind { Name = "Nothing" } };
            weapons.AddRange(model.Arsenal.Weapons.Where(x => (int)x.Slot == slot).OrderBy(x => x.IsAny ? 0 : 1).ThenBy(x => x.Name));
            pickerScroll = MenuGui.BeginScroll(new Rect(area.x, area.y + 94f, area.width, area.height - 94f), pickerScroll, weapons.Count * ROW);
            for (int i = 0; i < weapons.Count; i++)
            {
                var row = new Rect(0f, i * ROW, area.width - 24f, ROW - 4f);
                MenuGui.Fill(row, item.Weapons[slot] == weapons[i].Id ? SELECTED : new Color(1f, 1f, 1f, 0.06f));
                // Mods can add hundreds of them.
                bool isVisible = row.yMax * MenuGui.Scale > pickerScroll.y && row.y * MenuGui.Scale < pickerScroll.y + area.height * MenuGui.Scale;
                if (isVisible && weapons[i].Id != string.Empty)
                    DrawWeapon(model, weapons[i], new Rect(8f, row.y + 5f, 116f, row.height - 10f));
                MenuGui.Label(new Rect(136f, row.y, row.width - 200f, row.height), weapons[i].Name, 18, weapons[i].IsAny ? MenuGui.GREEN : MenuGui.TEXT, TextAnchor.MiddleLeft, wrap: true);
                if (weapons[i].Price > 0)
                    MenuGui.Label(new Rect(row.xMax - 60f, row.y, 50f, row.height), $"${weapons[i].Price}", 18, MenuGui.YELLOW, TextAnchor.MiddleRight);
                if (MenuGui.Clickable(row) && item.Weapons[slot] != weapons[i].Id)
                {
                    item.Weapons[slot] = weapons[i].Id;
                    Change();
                }
            }
            MenuGui.EndScroll();
        }
    }
}
