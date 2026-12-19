using System;
using System.Collections.Generic;
using System.Linq;
using Kingmaker.Blueprints;
using Kingmaker.UnitLogic.Abilities.Blueprints;
using Kingmaker.Blueprints.Classes.Spells;
using System.IO;
using Kingmaker.Localization;
using Newtonsoft.Json;

namespace CraftingSystem
{
    public class SpellData
    {
        public string Guid;
        public string Name;
        public int MinLevel = 99;
        public int MinCasterLevel = 99;

        [JsonIgnore]
        public int MinCasterLevelSafe => MinCasterLevel > 0 && MinCasterLevel < 99 ? MinCasterLevel : Math.Max(1, 2 * MinLevel - 1);

        public string School;
        public List<string> Classes = new List<string>();
        public bool IsFromMod = false;
        public bool IsMythic = false;

        [JsonIgnore]
        public bool SeenMythic = false;
        [JsonIgnore]
        public bool SeenNonMythicClass = false;

        // TTRPG Restrictions Data
        public Kingmaker.UnitLogic.Abilities.Blueprints.AbilityRange Range;
        public bool CanTargetFriends;
        public bool CanTargetSelf;
        public bool CanTargetPoint;
        public Kingmaker.UnitLogic.Commands.Base.UnitCommand.CommandType ActionType;
        public bool IsFullRound;
    }

    public static class SpellScanner
    {
        public static Dictionary<string, SpellData> AvailableSpells = new Dictionary<string, SpellData>();
        public static Dictionary<uint, string> HashToGuid = new Dictionary<uint, string>();
        private static bool _initialized = false;

        public static void ScanAll()
        {
            if (_initialized) return;
            // On délègue maintenant au scanner unifié
            _ = UnifiedScanner.RunFullScan();
        }

        public static void LoadCache()
        {
            try
            {
                string cachePath = Path.Combine(Main.ModEntry.Path, "SpellCache.json");
                if (File.Exists(cachePath))
                {
                    string json = File.ReadAllText(cachePath);
                    var spells = JsonConvert.DeserializeObject<Dictionary<string, SpellData>>(json);
                    if (spells != null && spells.Count > 0)
                    {
                        AvailableSpells = spells;
                        HashToGuid.Clear();
                        foreach (var kvp in spells)
                        {
                            try
                            {
                                var guid = BlueprintGuid.Parse(kvp.Key);
                                byte[] bytes = guid.ToByteArray();
                                uint hash = BitConverter.ToUInt32(bytes, 0);
                                HashToGuid[hash] = kvp.Key;
                            }
                            catch {}
                        }
                        _initialized = true;
                        QuiverCrafting.InvalidateCatalog();
                        Main.ModEntry.Logger.Log($"[SCROLL-SCAN] Loaded {AvailableSpells.Count} cached spells from SpellCache.json.");
                    }
                }
            }
            catch (Exception ex)
            {
                Main.ModEntry.Logger.Error($"[SCROLL-SCAN] Failed to load spell cache: {ex.Message}");
            }
        }

        public static void SaveCache()
        {
            try
            {
                string cachePath = Path.Combine(Main.ModEntry.Path, "SpellCache.json");
                string json = JsonConvert.SerializeObject(AvailableSpells, Formatting.Indented);
                File.WriteAllText(cachePath, json);
                Main.ModEntry.Logger.Log($"[SCROLL-SCAN] Saved {AvailableSpells.Count} spells to SpellCache.json.");
            }
            catch (Exception ex)
            {
                Main.ModEntry.Logger.Error($"[SCROLL-SCAN] Failed to save spell cache: {ex.Message}");
            }
        }

        /// <summary>
        /// Appelée par le UnifiedScanner après avoir collecté tous les objets liés aux sorts.
        /// </summary>
        public static void FinalizeScan(IEnumerable<(BlueprintSpellbook sb, BlueprintGuid guid)> spellbooks, IEnumerable<(BlueprintSpellList sl, BlueprintGuid guid)> spellLists)
        {
            AvailableSpells.Clear();
            HashToGuid.Clear();

            // 1. Traitement des Spellbooks (Classes)
            foreach (var item in spellbooks)
            {
                var list = item.sb.SpellList;
                if (list != null)
                {
                    ProcessSpellList(list, item.sb.CharacterClass?.Name ?? item.sb.name, item.sb.IsMythic, item.sb);
                }

                // ALSO process MythicSpellList for mythic spellbooks!
                if (item.sb.IsMythic && item.sb.MythicSpellList != null)
                {
                    ProcessSpellList(item.sb.MythicSpellList, item.sb.CharacterClass?.Name ?? item.sb.name, true, item.sb);
                }
            }

            // 2. Traitement des SpellLists directs (Special/Other)
            foreach (var item in spellLists)
            {
                ProcessSpellList(item.sl, "Special/Other", item.sl.IsMythic);
            }

            // 3. Finalize IsMythic based on SeenMythic and SeenNonMythicClass
            foreach (var s in AvailableSpells.Values)
            {
                s.IsMythic = s.SeenMythic && !s.SeenNonMythicClass;
            }

            _initialized = true;
            QuiverCrafting.InvalidateCatalog();
            Main.ModEntry.Logger.Log($"[SCROLL-SCAN] Scan unifié terminé. {AvailableSpells.Count} sorts uniques trouvés.");
            
            SaveCache();
            // DumpToFile();
        }

        public static int GetMinCasterLevel(BlueprintSpellbook sb, int spellLevel)
        {
            if (sb == null) return 1;
            
            var spellsPerDay = sb.SpellsPerDay;
            if (spellsPerDay == null || spellsPerDay.Levels == null) return 1;

            for (int cl = 1; cl < spellsPerDay.Levels.Length; cl++)
            {
                int count = spellsPerDay.GetCount(cl, spellLevel);
                if (count >= 0)
                {
                    int casterLevel = cl + sb.CasterLevelModifier;
                    return Math.Max(1, casterLevel);
                }
            }
            return 1;
        }

        private static void ProcessSpellList(BlueprintSpellList list, string className, bool isMythic, BlueprintSpellbook sb = null)
        {
            if (list == null || list.SpellsByLevel == null) return;

            for (int level = 0; level < list.SpellsByLevel.Length; level++)
            {
                var levelList = list.SpellsByLevel[level];
                if (levelList == null || levelList.SpellsFiltered == null) continue;

                foreach (var spell in levelList.SpellsFiltered)
                {
                    if (spell == null) continue;
                    
                    string guid = spell.AssetGuid.ToString();
                    if (!AvailableSpells.TryGetValue(guid, out var data))
                    {
                        data = new SpellData
                        {
                            Guid = guid,
                            Name = spell.Name,
                            School = spell.GetComponent<SpellComponent>()?.School.ToString() ?? "None",
                            IsFromMod = !guid.StartsWith("0") && !guid.StartsWith("1") && !guid.StartsWith("2"), // Heuristique simple pour les GUIDs vanilla
                            IsMythic = isMythic,
                            
                            // TTRPG Data
                            Range = spell.Range,
                            CanTargetFriends = spell.CanTargetFriends,
                            CanTargetSelf = spell.CanTargetSelf,
                            CanTargetPoint = spell.CanTargetPoint,
                            ActionType = spell.ActionType,
                            IsFullRound = spell.IsFullRoundAction
                        };
                        AvailableSpells[guid] = data;

                        // On enregistre le hash pour la recherche rapide (WOTR - Persistence)
                        try {
                            byte[] bytes = spell.AssetGuid.ToByteArray();
                            uint hash = BitConverter.ToUInt32(bytes, 0);
                            if (!HashToGuid.ContainsKey(hash)) HashToGuid[hash] = guid;
                        } catch {}
                    }

                    // Update Seen flags
                    if (isMythic)
                    {
                        data.SeenMythic = true;
                    }
                    else if (className != "Special/Other")
                    {
                        data.SeenNonMythicClass = true;
                    }

                    if (level < data.MinLevel) data.MinLevel = level;
                    if (!data.Classes.Contains(className)) data.Classes.Add(className);

                    // Calcul et mise à jour du caster level minimum
                    int spellcl = 1;
                    if (sb != null)
                    {
                        spellcl = GetMinCasterLevel(sb, level);
                    }
                    else
                    {
                        spellcl = Math.Max(1, 2 * level - 1);
                    }
                    if (spellcl < data.MinCasterLevel) data.MinCasterLevel = spellcl;
                }
            }
        }

        private static void DumpToFile()
        {
            try
            {
                string logPath = Path.Combine(Main.ModEntry.Path, "Logs");
                if (!Directory.Exists(logPath)) Directory.CreateDirectory(logPath);
                
                string filePath = Path.Combine(logPath, "AvailableSpells.txt");
                using (var writer = new StreamWriter(filePath, false))
                {
                    writer.WriteLine($"--- SCROLL CRAFTING - AVAILABLE SPELLS DUMP ({DateTime.Now}) ---");
                    writer.WriteLine($"Total: {AvailableSpells.Count}");
                    writer.WriteLine("GUID | LVL | MOD | SCHOOL | NAME | CLASSES");
                    writer.WriteLine("------------------------------------------------------------");
                    
                    var sorted = AvailableSpells.Values.OrderBy(x => x.MinLevel).ThenBy(x => x.Name);
                    foreach (var s in sorted)
                    {
                        string modTag = s.IsFromMod ? "[MOD]" : "     ";
                        string classes = string.Join(", ", s.Classes.Take(3));
                        if (s.Classes.Count > 3) classes += "...";

                        writer.WriteLine($"{s.Guid} |  {s.MinLevel}  | {modTag} | {s.School.PadRight(10)} | {s.Name.PadRight(30)} | {classes}");
                    }
                }
                Main.ModEntry.Logger.Log($"[SCROLL-SCAN] Dumped spell list to {filePath}");
            }
            catch (Exception e)
            {
                Main.ModEntry.Logger.Error($"[SCROLL-SCAN] Failed to dump spells: {e.Message}");
            }
        }
    }
}
