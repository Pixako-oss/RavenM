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

        private readonly UnitSymbols symbols = new UnitSymbols();
        private DivisionDesign design;

        // The name under which it was saved, or null if it is new or ready-made.
        private string savedName;
        private bool hasChanged;
        private bool confirmDelete;
        private string message = string.Empty;
        private bool isError;
        private int group;
        private int slot;
        private Vector2 listScroll, pickerScroll;

        public bool IsOpen { get; private set; }

        public void Open(StrategyModel model)
        {
            IsOpen = true;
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
            DrawPicker(model, new Rect(pickerX, 84f, PICKER_WIDTH, bottom - 84f));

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
                if (StrategyView.DrawDesign(new Rect(0f, y, width, 56f), other, symbols, true, other.Name == savedName))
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
                if (StrategyView.DrawDesign(new Rect(0f, y, width, 56f), other, symbols, true))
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
            string name = MenuGui.TextField(new Rect(x, y, width - 320f, 50f), design.Name, DivisionDesign.MAX_NAME, "Name", "RavenM.DivisionName");
            if (name != design.Name)
            {
                design.Name = name;
                Change();
            }
            for (int i = 0; i < 2; i++)
            {
                bool isNaval = i == 1;
                if (MenuGui.Button(new Rect(x + width - 310f + i * 158f, y, 152f, 50f), isNaval ? "NAVAL" : "LAND", 20, true, design.IsNaval == isNaval ? SELECTED : (Color?)null)
                    && design.IsNaval != isNaval)
                {
                    // Never both, so the old vehicles go.
                    design.IsNaval = isNaval;
                    design.Vehicles.Clear();
                    if (isNaval)
                        design.Vehicles.Add(new VehicleGroup { Kind = Arsenal.Vehicles.First(v => v.IsNaval).Id });
                    Change();
                }
            }
            y += 66f;

            int soldiers = design.SoldierCount;
            MenuGui.Label(new Rect(x, y, width, 34f), $"SOLDIERS: {soldiers} OF {DivisionDesign.MAX_SOLDIERS}", 21, MenuGui.TEXT);
            MenuGui.Label(new Rect(x + width - 110f, y, 60f, 34f), "EACH", 15, MenuGui.DIM, TextAnchor.MiddleRight);
            y += 38f;
            float slotsX = x + 136f;
            float slotWidth = (width - 136f - 110f) / 4f;
            for (int i = 0; i < design.Soldiers.Count; i++)
            {
                var item = design.Soldiers[i];
                if (Small(x, y, "-", item.Count > 1))
                {
                    item.Count--;
                    Change();
                }
                MenuGui.Label(new Rect(x + 42f, y, 44f, 44f), item.Count.ToString(), 22, MenuGui.TEXT, TextAnchor.MiddleCenter);
                if (Small(x + 88f, y, "+", soldiers < DivisionDesign.MAX_SOLDIERS))
                {
                    item.Count++;
                    Change();
                }
                for (int j = 0; j < 4; j++)
                {
                    var weapon = model.Arsenal.FindWeapon(item.Weapons[j]);
                    string text = item.Weapons[j] == string.Empty ? "-" : weapon?.Name ?? item.Weapons[j] + "?";
                    var cell = new Rect(slotsX + j * slotWidth, y, slotWidth - 5f, 44f);
                    bool isSelected = group == i && slot == j;
                    MenuGui.Fill(cell, isSelected ? SELECTED : MenuGui.BAR);
                    MenuGui.Label(new Rect(cell.x + 6f, cell.y, cell.width - 10f, cell.height), text, 15, weapon == null && item.Weapons[j] != string.Empty ? MenuGui.RED : MenuGui.TEXT,
                        TextAnchor.MiddleLeft, wrap: true);
                    if (MenuGui.Clickable(cell))
                    {
                        group = i;
                        slot = j;
                        pickerScroll = Vector2.zero;
                    }
                }
                MenuGui.Label(new Rect(x + width - 110f, y, 60f, 44f), $"${item.Price}", 18, MenuGui.YELLOW, TextAnchor.MiddleRight);
                if (Small(x + width - 42f, y, "x", design.Soldiers.Count > 1))
                {
                    design.Soldiers.RemoveAt(i);
                    group = Mathf.Clamp(group, 0, design.Soldiers.Count - 1);
                    Change();
                    return;
                }
                y += 50f;
            }
            if (design.Soldiers.Count < DivisionDesign.MAX_GROUPS)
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
            y += 12f;

            int vehicles = design.VehicleCount;
            MenuGui.Label(new Rect(x, y, width, 34f), $"{(design.IsNaval ? "SHIPS" : "VEHICLES")}: {vehicles} OF {DivisionDesign.MAX_VEHICLES}", 21, MenuGui.TEXT);
            y += 38f;
            float column = (width - 20f) / 2f;
            var kinds = Arsenal.Vehicles.Where(v => v.IsNaval == design.IsNaval).ToList();
            for (int i = 0; i < kinds.Count; i++)
            {
                var kind = kinds[i];
                float left = x + i % 2 * (column + 20f), top = y + i / 2 * 50f;
                var item = design.Vehicles.Find(v => v.Kind == kind.Id);
                int count = item?.Count ?? 0;
                if (Small(left, top, "-", count > 0))
                {
                    if (--item.Count == 0)
                        design.Vehicles.Remove(item);
                    Change();
                    return;
                }
                MenuGui.Label(new Rect(left + 42f, top, 34f, 44f), count.ToString(), 22, count > 0 ? MenuGui.TEXT : MenuGui.DIM, TextAnchor.MiddleCenter);
                if (Small(left + 78f, top, "+", vehicles < DivisionDesign.MAX_VEHICLES))
                {
                    if (item == null)
                        design.Vehicles.Add(new VehicleGroup { Kind = kind.Id });
                    else
                        item.Count++;
                    Change();
                    return;
                }
                MenuGui.Label(new Rect(left + 130f, top, column - 200f, 44f), kind.Name, 18, count > 0 ? MenuGui.TEXT : MenuGui.DIM);
                MenuGui.Label(new Rect(left + column - 80f, top, 70f, 44f), $"${kind.Price}", 18, MenuGui.YELLOW, TextAnchor.MiddleRight);
            }

            DrawResult(model, x, MenuGui.Height - 190f - 64f, width);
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

        private void DrawPicker(StrategyModel model, Rect area)
        {
            var item = design.Soldiers[Mathf.Clamp(group, 0, design.Soldiers.Count - 1)];
            MenuGui.Label(new Rect(area.x, area.y, area.width, 50f), $"{SLOT_NAMES[slot]} FOR {item.Count} {(item.Count == 1 ? "SOLDIER" : "SOLDIERS")}", 21, MenuGui.TEXT);

            var weapons = new List<WeaponKind> { new WeaponKind { Name = "Nothing" } };
            weapons.AddRange(model.Arsenal.Weapons.Where(x => (int)x.Slot == slot).OrderBy(x => x.IsAny ? 0 : 1).ThenBy(x => x.Name));
            pickerScroll = MenuGui.BeginScroll(new Rect(area.x, area.y + 54f, area.width, area.height - 54f), pickerScroll, weapons.Count * 46f);
            for (int i = 0; i < weapons.Count; i++)
            {
                var row = new Rect(0f, i * 46f, area.width - 24f, 42f);
                MenuGui.Fill(row, item.Weapons[slot] == weapons[i].Id ? SELECTED : new Color(1f, 1f, 1f, 0.06f));
                MenuGui.Label(new Rect(12f, row.y, row.width - 90f, row.height), weapons[i].Name, 18, weapons[i].IsAny ? MenuGui.GREEN : MenuGui.TEXT);
                if (weapons[i].Price > 0)
                    MenuGui.Label(new Rect(row.xMax - 80f, row.y, 70f, row.height), $"${weapons[i].Price}", 18, MenuGui.YELLOW, TextAnchor.MiddleRight);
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
