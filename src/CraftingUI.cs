using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using Kingmaker;
using Kingmaker.Items;
using Kingmaker.Blueprints.Items;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Facts;
using Kingmaker.Blueprints.Items.Weapons;
using Kingmaker.Blueprints.Items.Armors;
using Kingmaker.Blueprints.Items.Shields;
using Kingmaker.Blueprints.Items.Equipment;
using Kingmaker.Blueprints.Items.Ecnchantments;
using Kingmaker.UI;
using Kingmaker.UI.Common;
using Kingmaker.View;

namespace CraftingSystem
{
    public class CraftingUI : MonoBehaviour
    {
        private static HashSet<string> _baseClassNamesLocal = null;

        private static void InitBaseClassNamesLocal()
        {
            if (_baseClassNamesLocal != null && _baseClassNamesLocal.Count > 0) return;
            
            var tempSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var progression = Kingmaker.Blueprints.Root.BlueprintRoot.Instance?.Progression;
                if (progression != null)
                {
                    foreach (var clsBp in progression.CharacterClasses)
                    {
                        if (clsBp == null) continue;
                        
                        if (!clsBp.PrestigeClass && !clsBp.IsMythic)
                        {
                            string locName = clsBp.Name;
                            if (!string.IsNullOrEmpty(locName))
                            {
                                tempSet.Add(locName);
                            }
                            
                            if (!string.IsNullOrEmpty(clsBp.name))
                            {
                                tempSet.Add(clsBp.name);
                                if (clsBp.name.EndsWith("Class", StringComparison.OrdinalIgnoreCase))
                                {
                                    tempSet.Add(clsBp.name.Substring(0, clsBp.name.Length - 5));
                                }
                            }
                        }
                    }
                    if (tempSet.Count > 0)
                    {
                        _baseClassNamesLocal = tempSet;
                    }
                }
            }
            catch (Exception ex)
            {
                Main.ModEntry.Logger.Error($"Failed to initialize base class names: {ex}");
            }
        }

        private static bool IsBaseClassSpell(SpellData s)
        {
            if (s.Classes == null || s.Classes.Count == 0) return false;
            
            InitBaseClassNamesLocal();
            if (_baseClassNamesLocal == null) return false;

            foreach (var cls in s.Classes)
            {
                if (string.IsNullOrEmpty(cls)) continue;
                
                foreach (var baseCls in _baseClassNamesLocal)
                {
                    if (cls.Equals(baseCls, StringComparison.OrdinalIgnoreCase) ||
                        cls.Equals(baseCls + "Spellbook", StringComparison.OrdinalIgnoreCase) ||
                        cls.Equals(baseCls + "Class", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            
            return false;
        }

        private static HashSet<string> _mythicClassNamesLocal = null;

        private static void InitMythicClassNamesLocal()
        {
            if (_mythicClassNamesLocal != null && _mythicClassNamesLocal.Count > 0) return;
            
            var tempSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var progression = Kingmaker.Blueprints.Root.BlueprintRoot.Instance?.Progression;
                if (progression != null)
                {
                    foreach (var clsBp in progression.CharacterClasses)
                    {
                        if (clsBp == null) continue;
                        
                        if (clsBp.IsMythic)
                        {
                            string locName = clsBp.Name;
                            if (!string.IsNullOrEmpty(locName))
                            {
                                tempSet.Add(locName);
                            }
                            
                            if (!string.IsNullOrEmpty(clsBp.name))
                            {
                                tempSet.Add(clsBp.name);
                                if (clsBp.name.EndsWith("Class", StringComparison.OrdinalIgnoreCase))
                                {
                                    tempSet.Add(clsBp.name.Substring(0, clsBp.name.Length - 5));
                                }
                            }
                        }
                    }
                    if (tempSet.Count > 0)
                    {
                        _mythicClassNamesLocal = tempSet;
                    }
                }
            }
            catch (Exception ex)
            {
                Main.ModEntry.Logger.Error($"Failed to initialize mythic class names: {ex}");
            }
        }

        private static bool IsMythicSpell(SpellData s)
        {
            if (s == null) return false;
            if (s.IsMythic) return true;
            if (s.Classes == null || s.Classes.Count == 0) return false;
            
            InitMythicClassNamesLocal();
            if (_mythicClassNamesLocal == null) return false;

            bool hasMythicClass = false;
            bool hasBaseClass = false;

            foreach (var cls in s.Classes)
            {
                if (string.IsNullOrEmpty(cls)) continue;
                
                bool isMythic = false;
                foreach (var mythicCls in _mythicClassNamesLocal)
                {
                    if (cls.Equals(mythicCls, StringComparison.OrdinalIgnoreCase) ||
                        cls.Equals(mythicCls + "Spellbook", StringComparison.OrdinalIgnoreCase) ||
                        cls.Equals(mythicCls + "Class", StringComparison.OrdinalIgnoreCase))
                    {
                        isMythic = true;
                        break;
                    }
                }

                if (isMythic)
                {
                    hasMythicClass = true;
                }
                else if (!cls.Equals("Special/Other", StringComparison.OrdinalIgnoreCase))
                {
                    hasBaseClass = true;
                }
            }
            
            return hasMythicClass && !hasBaseClass;
        }

        private static bool IsDeceiverSpell(SpellData s)
        {
            if (s == null) return false;
            if (s.Classes == null || s.Classes.Count == 0) return false;

            foreach (var cls in s.Classes)
            {
                if (string.IsNullOrEmpty(cls)) continue;
                if (cls.IndexOf("deceiver", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static string FormatSlotsText(List<string> slots, string type = null)
        {
            if (slots == null || slots.Count == 0)
            {
                return Helpers.GetString("ui_slot_" + (type?.ToLower() ?? "other"), type ?? "Other");
            }
            
            var localizedSlots = slots.Select(s => Helpers.GetString("ui_slot_" + s.ToLower(), s)).ToList();
            if (localizedSlots.Count > 3)
            {
                return string.Join(", ", localizedSlots.Take(2)) + " +" + (localizedSlots.Count - 2);
            }
            else
            {
                return string.Join(", ", localizedSlots);
            }
        }

        // --- DESIGN SYSTEM : POLICES ---
        public const int FONT_HUGE = 20;    // Titres principaux, En-têtes de fenêtre
        public const int FONT_LARGE = 16;   // Titres de sections, Nom de l'objet sélectionné
        public const int FONT_NORMAL = 14;  // Labels de listes, Noms d'enchantements, Coûts
        public const int FONT_SMALL = 12;   // Noms internes, Indications secondaires
        public const int FONT_TINY = 10;    // Boutons Description, Micro-indications

        public static float ResolvedWidth
        {
            get
            {
                float scale = CraftingSettings.Instance.ScalePercent / 100f;
                if (scale <= 0.05f) scale = 1f;
                float virtualScreenWidth = Screen.width / scale;
                if (CraftingSettings.Instance.WindowWidth > 100f)
                {
                    return Mathf.Clamp(CraftingSettings.Instance.WindowWidth, 960f, 1920f);
                }
                return Mathf.Clamp(virtualScreenWidth * (CraftingSettings.Instance.WindowWidth / 100f), 960f, 1920f);
            }
        }

        public static float ResolvedHeight
        {
            get
            {
                float scale = CraftingSettings.Instance.ScalePercent / 100f;
                if (scale <= 0.05f) scale = 1f;
                float virtualScreenHeight = Screen.height / scale;
                if (CraftingSettings.Instance.WindowHeight > 100f)
                {
                    return Mathf.Clamp(CraftingSettings.Instance.WindowHeight, 600f, 1200f);
                }
                return Mathf.Clamp(virtualScreenHeight * (CraftingSettings.Instance.WindowHeight / 100f), 600f, 1200f);
            }
        }

        public static CraftingUI Instance;
        private bool _isOpen = false;
        public bool IsOpen
        {
            get => _isOpen;
            set
            {
                if (_isOpen == value) return;
                _isOpen = value;

                if (!_isOpen)
                {
                    try
                    {
                        Main.ModEntry.Logger.Log("[new-inventory] CraftingUI.IsOpen = false (fermeture de l'IMGUI). Appel de SyncFromBox().");
                        var player = (Game.Instance?.Player != null) ? Game.Instance.Player.MainCharacter.Value : null;
                        var workshop = player?.Get<UnitPartWilcerWorkshop>();
                        workshop?.SyncFromBox();
                    }
                    catch (Exception ex)
                    {
                        Main.ModEntry.Logger.Error($"[UI] Erreur lors du sync de fermeture IMGUI : {ex.Message}");
                    }
                }

                // Blocage/Déblocage de la caméra Rig (mouvement/zoom)
                try
                {
                    var rig = Game.Instance.UI.GetCameraRig();
                    if (rig != null)
                    {
                        rig.FixCamera.Value = _isOpen;
                    }
                }
                catch (Exception e)
                {
                    Main.ModEntry.Logger.Error($"[UI] Erreur lors du blocage caméra: {e.Message}");
                }

                // Reset de la navigation quand on ferme ou on ouvre
                if (!_isOpen || _isOpen)
                {
                    selectedItem = null;
                    ShowSettings = false;
                    newNameDraft = "";
                    enchantmentSearch = "";
                    queuedEnchantGuids.Clear();
                    activeCategories.Clear();
                    activeTypes.Clear();
                    showCategoryFilter = false;
                    showIconBrowser = false;
                    showDescriptionEditor = false;
                    editedDescription = "";
                    scrollPosition = Vector2.zero;
                    titleScrollPosition = Vector2.zero;
                    descriptionScrollPosition = Vector2.zero;
                    activeDescriptionPopup = "";
                    currentPage = 0;
                    currentPageType = CraftingPage.MainMenu;
                    itemsPerPageInput = CraftingSettings.Instance.ItemsPerPage.ToString();
                    filtersDirty = true;
                }

                ToggleHUD(!_isOpen);
            }
        }
        public bool ShowSettings = false;

        private Vector2 scrollPosition;
        private Vector2 titleScrollPosition;
        private Vector2 descriptionScrollPosition;
        public string feedbackMessage = "";
        private string newNameDraft = "";
        private string enchantmentSearch = "";
        private ItemEntity selectedItem = null;
        private bool lastOpenState = false;
        private string activeDescriptionPopup = "";
        private string activeDescriptionTitle = "";
        private bool showAbadarWarning = false;
        private bool showCustomEnchantPage = false;
        private List<EnchantmentData> customEnchantments = new List<EnchantmentData>();

        // Description Editor State
        private bool showDescriptionEditor = false;
        private string editedDescription = "";

        // Scroll Creation State
        private string scrollSearch = "";
        private string spellSelectorSearch = "";
        private Vector2 spellSelectorScrollPos = Vector2.zero;
        private SpellData selectedScrollSpell = null;
        private int scrollCasterLevel = 1;
        private int scrollSpellLevel = 1;
        private Vector2 scrollListPos = Vector2.zero;
        private Vector2 metamagicScrollPos = Vector2.zero;
        private enum QuiverSpellTarget
        {
            Enemies,
            Allies,
            All
        }

        private string quiverEffectSearch = "";
        private string quiverSpellSearch = "";
        private string quiverRecipeId;
        private bool quiverShowSpells;
        private QuiverSpellTarget quiverSpellTarget = QuiverSpellTarget.Enemies;
        private int quiverSpellLevel;
        private Vector2 quiverListScrollPosition;
        private int quiverListFirstControl;
        private int quiverListEndControl;
        private float quiverListHeight;
        private int quiverCapacity;
        private bool quiverRestRefill;
        private int quiverStock;
        private bool quiverFill;
        private int selectedAlteration = 0;
        private string selectedAccessoryCategory = "All";
        private bool showIconBrowser = false;
        private Vector2 iconScrollPos = Vector2.zero;
        private Vector2 settingsScrollPos = Vector2.zero;

        // Paging & Optimization
        private List<EnchantmentData> cachedFilteredEnchantments = new List<EnchantmentData>();
        private int currentPage = 0;
        private bool filtersDirty = true;
        private string lastSearch = "";
        private int lastCategoryCount = -1;
        private int lastTypeCount = -1;
        private ItemEntity lastSelectedItem = null;
        private string pageInput = "";
        private string itemsPerPageInput = "";

        // Auto-scale reference
        private const float REFERENCE_WIDTH = 2560f;
        private const float REFERENCE_HEIGHT = 1440f;

        // Controller Navigation Variables
        public enum CraftingPage
        {
            MainMenu,
            WorkshopInventory,
            CreateWeapon,
            CreateArmor,
            CreateAccessory,
            CreateMetamagicRod,
            CreateWand,
            CreateScroll,
            CreatePotion,
            CreateQuiver
        }
        private CraftingPage currentPageType = CraftingPage.MainMenu;

        private int currentFocusIndex = 0;
        private int processIndex = 0;
        private int maxFocusIndex = 0;
        private bool inputSubmitDown = false;
        private bool inputCancelDown = false;
        public float RightStickScrollAmount = 0f; // Mis à jour par le patch InGameInputLayer
        private float lastInputTime = 0f;
        private Rect focusedRect = Rect.zero;

        private void Update()
        {
            if (!IsOpen) return;
            // RB (Bumper Droit) est utilisé pour soumettre la sélection au lieu du bouton A
            bool submit = UnityEngine.Input.GetKeyDown(KeyCode.Space) || UnityEngine.Input.GetKeyDown(KeyCode.Return) || UnityEngine.Input.GetKeyDown(KeyCode.JoystickButton5);
            bool cancel = UnityEngine.Input.GetKeyDown(KeyCode.JoystickButton1);
            bool start = UnityEngine.Input.GetKeyDown(KeyCode.Escape) || UnityEngine.Input.GetKeyDown(KeyCode.JoystickButton7);

            if (submit) inputSubmitDown = true;
            if (cancel) inputCancelDown = true;

            // Détection de la saisie pour bloquer les raccourcis du jeu
            bool isTyping = GUIUtility.keyboardControl != 0;
            try
            {
                if (Game.Instance.Keyboard != null)
                {
                    // On utilise le CountingGuard pour bloquer/débloquer sans écraser d'autres bloqueurs
                    if (isTyping && Game.Instance.Keyboard.Disabled.GuardCount == 0) Game.Instance.Keyboard.Disabled.Value = true;
                    else if (!isTyping && Game.Instance.Keyboard.Disabled.GuardCount > 0) Game.Instance.Keyboard.Disabled.Value = false;
                }
            }
            catch { }

            if (UnityEngine.Input.anyKeyDown)
            {
                foreach (KeyCode kcode in Enum.GetValues(typeof(KeyCode)))
                {
                    if (UnityEngine.Input.GetKeyDown(kcode))
                    {
                        // Main.ModEntry.Logger.Log($"[UI-INPUT] Key: {kcode} | Focused: {isTyping}");
                    }
                }
            }

            float h = 0f; float v = 0f;
            try
            {
                h = UnityEngine.Input.GetAxisRaw("Horizontal");
                v = UnityEngine.Input.GetAxisRaw("Vertical");
            }
            catch { }

            bool focusInQuiverList = currentPageType == CraftingPage.CreateQuiver && !ShowSettings &&
                !showAbadarWarning && string.IsNullOrEmpty(feedbackMessage) && string.IsNullOrEmpty(activeDescriptionPopup) &&
                currentFocusIndex >= quiverListFirstControl && currentFocusIndex < quiverListEndControl;
            ref Vector2 focusedScroll = ref (focusInQuiverList ? ref quiverListScrollPosition : ref scrollPosition);

            // L'application du scroll (défilement) continu via le stick droit est géré par la variable exposée RightStickScrollAmount
            if (Mathf.Abs(RightStickScrollAmount) > 0.1f)
            {
                focusedScroll.y = Mathf.Max(0, focusedScroll.y - RightStickScrollAmount * 15f);
            }
            // Réinitialiser la magnitude après application pour la frame courante
            RightStickScrollAmount = 0f;

            if (Math.Abs(h) > 0.5f || Math.Abs(v) > 0.5f)
            {
                if (Time.unscaledTime - lastInputTime > 0.1f)
                {
                    int oldIndex = currentFocusIndex;
                    if (v > 0.5f || h < -0.5f) currentFocusIndex--;
                    else if (v < -0.5f || h > 0.5f) currentFocusIndex++;
                    lastInputTime = Time.unscaledTime;

                    if (currentFocusIndex < 0) currentFocusIndex = 0;
                    if (maxFocusIndex > 0 && currentFocusIndex >= maxFocusIndex) currentFocusIndex = maxFocusIndex - 1;

                    if (oldIndex != currentFocusIndex && focusedRect != Rect.zero)
                    {
                        float estimatedViewHeight = focusInQuiverList ? quiverListHeight : ResolvedHeight * 0.5f;
                        float padding = focusInQuiverList ? 12f : 50f;

                        if (focusedRect.yMax > focusedScroll.y + estimatedViewHeight)
                        {
                            focusedScroll.y = focusedRect.yMax - estimatedViewHeight + padding;
                        }
                        else if (focusedRect.yMin < focusedScroll.y)
                        {
                            focusedScroll.y = focusedRect.yMin - padding;
                        }
                        if (focusedScroll.y < 0) focusedScroll.y = 0;
                    }
                }
            }
            else
            {
                lastInputTime = 0f;
            }
        }

        // Sélection multiple & Filtres
        private List<string> queuedEnchantGuids = new List<string>();
        private bool showCategoryFilter = false;

        // État pour les enchantements dynamiques
        private CustomEnchantmentData selectedModel = null;
        private Dictionary<string, int> dynamicParamValues = new Dictionary<string, int>();
        private string openDropdownParam = null;
        private HashSet<string> activeCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private HashSet<string> activeTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private ItemEntity doubleWeaponCandidate = null;
        private bool showDoubleWeaponChoice = false;

        void Awake()
        {
            Instance = this;
            CraftingSettings.Load(Main.ModEntry);
        }

        private void UpdateAutoScale()
        {
            float resScale = Math.Min(Screen.width / REFERENCE_WIDTH, Screen.height / REFERENCE_HEIGHT);
            float dpiScale = 1f;
            try { if (Screen.dpi > 0) dpiScale = Screen.dpi / 96f; } catch { dpiScale = 1f; }
            float finalScale = Mathf.Clamp(resScale * dpiScale * 1.5f, 0.75f, 3.0f);
            CraftingSettings.Instance.ScalePercent = (int)(finalScale * 100f);
        }


        void OnGUI()
        {
            if (Event.current.type == EventType.Layout) maxFocusIndex = processIndex;
            processIndex = 0;

            if (inputCancelDown)
            {
                if (showDescriptionEditor) showDescriptionEditor = false;
                else if (!string.IsNullOrEmpty(activeDescriptionPopup)) activeDescriptionPopup = "";
                else if (selectedItem != null)
                {
                    selectedItem = null;
                    newNameDraft = "";
                    queuedEnchantGuids.Clear();
                    activeCategories.Clear();
                    activeTypes.Clear();
                    showCategoryFilter = false;
                    showIconBrowser = false;
                }
                else if (showDoubleWeaponChoice)
                {
                    showDoubleWeaponChoice = false;
                    doubleWeaponCandidate = null;
                }
                else if (ShowSettings) { ShowSettings = false; }
                else IsOpen = false;
                inputCancelDown = false;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape) || UnityEngine.Input.GetKeyDown(KeyCode.JoystickButton7))
            {
                IsOpen = false;
            }

            if (!IsOpen)
            {
                lastOpenState = false;
                // Sécurité : on s'assure que le clavier est débloqué si on ferme brusquement
                try { if (Game.Instance.Keyboard != null && Game.Instance.Keyboard.Disabled.GuardCount > 0) Game.Instance.Keyboard.Disabled.Value = false; } catch { }
                return;
            }

            if (!lastOpenState)
            {
                lastOpenState = true;
            }

            if (CraftingSettings.Instance.WindowWidth <= 0f)
            {
                CraftingSettings.Instance.WindowWidth = CraftingSettings.GetDefaultWidth();
                CraftingSettings.Instance.Save(Main.ModEntry);
            }
            if (CraftingSettings.Instance.WindowHeight <= 0f)
            {
                CraftingSettings.Instance.WindowHeight = CraftingSettings.GetDefaultHeight();
                CraftingSettings.Instance.Save(Main.ModEntry);
            }

            UpdateAutoScale();
            processIndex = 0;
            inputSubmitDown = false;

            if (Event.current.type == EventType.Layout)
            {
                EnchantmentScanner.StartSync();
            }

            var workshop = Game.Instance.Player.MainCharacter.Value.Get<UnitPartWilcerWorkshop>();
            // workshop?.CheckAndFinishProjects(); // Defer to enchant button as requested

            float scale = CraftingSettings.Instance.ScalePercent / 100f;
            if (scale <= 0.05f) scale = 1f;
            float virtualScreenWidth = Screen.width / scale;
            float virtualScreenHeight = Screen.height / scale;

            float virtualWidth = ResolvedWidth;
            float virtualHeight = Mathf.Min(ResolvedHeight, virtualScreenHeight * 0.9f);
            Rect virtualWindowRect = new Rect((virtualScreenWidth - virtualWidth) / 2f, (virtualScreenHeight - virtualHeight) / 2f, virtualWidth, virtualHeight);

            Rect screenWindowRect = new Rect(virtualWindowRect.x * scale, virtualWindowRect.y * scale, virtualWindowRect.width * scale, virtualWindowRect.height * scale);

            Rect? screenPopupRect = null;
            if (showDescriptionEditor)
            {
                float pW = 800f;
                float pH = 600f;
                Rect virtualPopupRect = new Rect((virtualScreenWidth - pW) / 2f, (virtualScreenHeight - pH) / 2f, pW, pH);
                screenPopupRect = new Rect(virtualPopupRect.x * scale, virtualPopupRect.y * scale, virtualPopupRect.width * scale, virtualPopupRect.height * scale);
            }
            else if (!string.IsNullOrEmpty(activeDescriptionPopup))
            {
                float pW = 650f;
                float pH = 500f;
                Rect virtualPopupRect = new Rect((virtualScreenWidth - pW) / 2f, (virtualScreenHeight - pH) / 2f, pW, pH);
                screenPopupRect = new Rect(virtualPopupRect.x * scale, virtualPopupRect.y * scale, virtualPopupRect.width * scale, virtualPopupRect.height * scale);
            }

            bool mouseInside = screenWindowRect.Contains(Event.current.mousePosition);
            if (screenPopupRect.HasValue && screenPopupRect.Value.Contains(Event.current.mousePosition))
            {
                mouseInside = true;
            }

            if (Event.current != null && !mouseInside)
            {
                if (Event.current.type == EventType.MouseDown || Event.current.type == EventType.MouseUp || Event.current.type == EventType.ScrollWheel)
                {
                    Event.current.Use();
                }
            }

            Color oldColor = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0, 0, 0, 1.0f); // Totalement opaque

            GUI.Box(new Rect(0, 0, Screen.width, Screen.height), "");

            // Wrap inside GUI.matrix
            Matrix4x4 oldMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

            Color oldGUIColor = GUI.color;
            try
            {
                // On force l'opacité par un DrawTexture gris derrière la fenêtre
                GUI.color = new Color(0.3f, 0.3f, 0.3f, 1.0f); // Gris principal
                GUI.DrawTexture(virtualWindowRect, Texture2D.whiteTexture);
                GUI.color = oldGUIColor;

                GUI.Window(999, virtualWindowRect, DrawWindowContent, "");
                DrawBorder(virtualWindowRect, 2f, Color.gray);

                // --- FENÊTRE DE DESCRIPTION (POPUP) ---
                if (!string.IsNullOrEmpty(activeDescriptionPopup))
                {
                    float pW = 650f;
                    float pH = 500f;
                    Rect popupRect = new Rect((virtualScreenWidth - pW) / 2f, (virtualScreenHeight - pH) / 2f, pW, pH);

                    // Force l'opacité de la popup
                    GUI.color = new Color(0.3f, 0.3f, 0.3f, 1.0f);
                    GUI.DrawTexture(popupRect, Texture2D.whiteTexture);
                    GUI.color = oldGUIColor;

                    GUI.Window(998, popupRect, DrawDescriptionPopup, "");
                    DrawBorder(popupRect, 2f, Color.gray);
                    GUI.BringWindowToFront(998);
                }

                // --- FENÊTRE D'ÉDITION DE DESCRIPTION (POPUP) ---
                if (showDescriptionEditor)
                {
                    float pW = 800f;
                    float pH = 600f;
                    Rect popupRect = new Rect((virtualScreenWidth - pW) / 2f, (virtualScreenHeight - pH) / 2f, pW, pH);

                    GUI.color = new Color(0.3f, 0.3f, 0.3f, 1.0f);
                    GUI.DrawTexture(popupRect, Texture2D.whiteTexture);
                    GUI.color = oldGUIColor;

                    GUI.Window(997, popupRect, DrawDescriptionEditor, "");
                    DrawBorder(popupRect, 2f, Color.gray);
                    GUI.BringWindowToFront(997);
                }
            }
            finally
            {
                GUI.matrix = oldMatrix;
            }

            GUI.backgroundColor = oldColor;

            int focusId = 999;
            if (showDescriptionEditor) focusId = 997;
            else if (!string.IsNullOrEmpty(activeDescriptionPopup)) focusId = 998;

            GUI.FocusWindow(focusId);
        }

        void DrawDoubleWeaponChoice(int id)
        {
            float scale = CraftingSettings.Instance.ScaleModifier;
            float windowWidth = ResolvedWidth;
            float realScale = CraftingSettings.Instance.ScalePercent / 100f;
            if (realScale <= 0.05f) realScale = 1f;
            float windowHeight = Mathf.Min(ResolvedHeight, (Screen.height / realScale) * 0.9f);

            GUILayout.BeginArea(new Rect(15, 15, windowWidth - 30, windowHeight - 30));
            GUILayout.BeginVertical();

            GUIStyle textStyle = new GUIStyle(GUI.skin.label)
            {
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter,
                fontSize = (int)(FONT_LARGE * scale),
                richText = true
            };

            GUILayout.Label(Helpers.GetString("ui_double_weapon_choice", "Le jeu considère que les armes doubles sont 2 armes distinctes, choisissez quelle partie souhaitez vous enchanter"), textStyle);
            GUILayout.Space(30 * scale);

            GUILayout.BeginHorizontal();
            if (CButton(Helpers.GetString("ui_btn_primary_weapon", "Arme principale"), GUILayout.Height(60 * scale)))
            {
                Main.ModEntry.Logger.Log($"[UI] Double weapon: selecting primary part {doubleWeaponCandidate.Name}");
                FinalizeSelection(doubleWeaponCandidate);
                showDoubleWeaponChoice = false;
                doubleWeaponCandidate = null;
                GUI.FocusWindow(999);
            }
            GUILayout.Space(20 * scale);
            if (CButton(Helpers.GetString("ui_btn_secondary_weapon", "Arme secondaire"), GUILayout.Height(60 * scale)))
            {
                // Récupération de la seconde partie (Field 'Second' sur ItemEntityWeapon ou Property 'SecondWeapon')
                var type = doubleWeaponCandidate.GetType();
                var secondField = type.GetField("Second", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                var secondProp = type.GetProperty("SecondWeapon", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

                var secondWeapon = (secondField?.GetValue(doubleWeaponCandidate) ?? secondProp?.GetValue(doubleWeaponCandidate)) as ItemEntity;

                Main.ModEntry.Logger.Log($"[UI] Double weapon: selecting secondary part {secondWeapon?.Name ?? "null"}");
                FinalizeSelection(secondWeapon ?? doubleWeaponCandidate);
                showDoubleWeaponChoice = false;
                doubleWeaponCandidate = null;
                GUI.FocusWindow(999);
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(20 * scale);
            if (CButton(Helpers.GetString("ui_btn_cancel", "Annuler"), GUILayout.Height(30 * scale)))
            {
                showDoubleWeaponChoice = false;
                doubleWeaponCandidate = null;
            }

            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        void FinalizeSelection(ItemEntity it)
        {
            if (it == null) return;
            Main.ModEntry.Logger.Log($"[UI] Finalizing selection for: {it.Name} (Type: {it.GetType().Name})");
            selectedItem = it;
            var quiver = QuiverCrafting.GetState(it);
            if (quiver != null)
            {
                quiverCapacity = quiver.Capacity;
                quiverRestRefill = quiver.RestRefill;
                quiverStock = 0;
                quiverFill = false;
                scrollPosition = Vector2.zero;
            }
            newNameDraft = it.Name;
            queuedEnchantGuids.Clear();
            activeCategories.Clear();
            showCategoryFilter = false;

            activeTypes.Clear();
            if (it.Blueprint is BlueprintItemWeapon) activeTypes.Add("Weapon");
            else if (it.Blueprint is BlueprintItemShield) { activeTypes.Add("Armor"); activeTypes.Add("Weapon"); }
            else if (it.Blueprint is BlueprintItemArmor) activeTypes.Add("Armor");
            else activeTypes.Add("Other");

            filtersDirty = true;
            currentPage = 0;
        }

        void DrawWindowContent(int windowID)
        {
            float scale = CraftingSettings.Instance.ScaleModifier;
            float windowWidth = ResolvedWidth;
            float realScale = CraftingSettings.Instance.ScalePercent / 100f;
            if (realScale <= 0.05f) realScale = 1f;
            float windowHeight = Mathf.Min(ResolvedHeight, (Screen.height / realScale) * 0.9f);

            // Force l'opacité interne de la fenêtre principale
            Color oldColor = GUI.color;
            GUI.color = new Color(0.3f, 0.3f, 0.3f, 1.0f);
            GUI.DrawTexture(new Rect(0, 0, windowWidth, windowHeight), Texture2D.whiteTexture);
            GUI.color = oldColor;

            float origSliderHeight = GUI.skin.horizontalSlider.fixedHeight;
            float origThumbWidth = GUI.skin.horizontalSliderThumb.fixedWidth;
            float origThumbHeight = GUI.skin.horizontalSliderThumb.fixedHeight;

            float baseSliderHeight = (origSliderHeight > 0.1f) ? origSliderHeight : 16f;
            float baseThumbWidth = (origThumbWidth > 0.1f) ? origThumbWidth : 16f;
            float baseThumbHeight = (origThumbHeight > 0.1f) ? origThumbHeight : 18f;

            GUI.skin.horizontalSlider.fixedHeight = baseSliderHeight * scale;
            GUI.skin.horizontalSliderThumb.fixedWidth = baseThumbWidth * scale;
            GUI.skin.horizontalSliderThumb.fixedHeight = baseThumbHeight * scale;

            try
            {
                if (showDoubleWeaponChoice)
            {
                DrawDoubleWeaponChoice(windowID);
                return;
            }

            if (!string.IsNullOrEmpty(feedbackMessage))
            {
                // Overlay sombre sur toute la fenêtre pour focaliser l'attention
                Color oldGuiColorOverlay = GUI.color;
                GUI.color = new Color(0, 0, 0, 0.6f);
                GUI.DrawTexture(new Rect(0, 0, windowWidth, windowHeight), Texture2D.whiteTexture);
                GUI.color = oldGuiColorOverlay;

                float popupWidth = 600f * scale;
                float popupHeight = 220f * scale;
                Rect feedbackRect = new Rect((windowWidth - popupWidth) / 2f, (windowHeight - popupHeight) / 2f, popupWidth, popupHeight);

                // Fond du popup (Gris très sombre dégradé simulé)
                DrawRectBorder(feedbackRect, 2, new Color(0.6f, 0.5f, 0.2f, 1f)); // Bordure dorée/bronze
                GUI.color = new Color(0.12f, 0.12f, 0.12f, 1.0f);
                GUI.DrawTexture(feedbackRect, Texture2D.whiteTexture);
                GUI.color = Color.white;

                GUILayout.BeginArea(feedbackRect);
                GUILayout.Space(35 * scale);

                GUIStyle msgStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true,
                    fontSize = (int)(FONT_HUGE * scale),
                    richText = true,
                    fontStyle = FontStyle.Normal,
                    normal = { textColor = new Color(0.9f, 0.9f, 0.9f) }
                };
                GUILayout.Label(feedbackMessage, msgStyle);

                GUILayout.FlexibleSpace();

                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                // Bouton OK stylisé
                if (CButton(Helpers.GetString("ui_btn_ok", "OK"), GUILayout.Width(140 * scale), GUILayout.Height(45 * scale)))
                    feedbackMessage = "";
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                GUILayout.Space(25 * scale);
                GUILayout.EndArea();

                return;
            }

            GUILayout.BeginArea(new Rect(15, 15, windowWidth - 30, windowHeight - 30));

            // --- HEADER AVEC DÉFILEMENT POUR TEXTE LONG ---
            GUILayout.BeginHorizontal();

            string title = Helpers.GetString("ui_title_workshop", "Workshop");
            if (ShowSettings) title = Helpers.GetString("ui_title_config", "Configuration");
            else if (selectedItem != null) title = Helpers.GetString("ui_title_details", "Details: ") + selectedItem.Name;
            else
            {
                switch (currentPageType)
                {
                    case CraftingPage.MainMenu: title = Helpers.GetString("ui_title_main_menu", "Main Menu"); break;
                    case CraftingPage.WorkshopInventory: title = Helpers.GetString("ui_title_select", "Item Selection"); break;
                    case CraftingPage.CreateWeapon: title = Helpers.GetString("ui_menu_create_weapon", "Create Weapon"); break;
                    case CraftingPage.CreateArmor: title = Helpers.GetString("ui_menu_create_armor", "Create Armor"); break;
                    case CraftingPage.CreateAccessory: title = Helpers.GetString("ui_menu_create_accessory", "Create Accessory"); break;
                    case CraftingPage.CreateMetamagicRod: title = Helpers.GetString("ui_menu_create_rod", "Create Metamagic Rod"); break;
                    case CraftingPage.CreateWand: title = Helpers.GetString("ui_menu_create_wand", "Create Wand"); break;
                    case CraftingPage.CreateScroll: title = Helpers.GetString("ui_menu_create_scroll", "Create Scroll"); break;
                    case CraftingPage.CreatePotion: title = Helpers.GetString("ui_menu_create_potion", "Create Potion"); break;
                    case CraftingPage.CreateQuiver: title = Helpers.GetString("ui_quiver_workshop"); break;
                }
            }

            titleScrollPosition = GUILayout.BeginScrollView(titleScrollPosition, GUIStyle.none, GUIStyle.none, GUILayout.ExpandWidth(true), GUILayout.Height(45 * scale));
            GUILayout.Label(title, new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, fontSize = (int)(FONT_LARGE * scale), wordWrap = false });
            GUILayout.EndScrollView();

            GUILayout.Space(10);

            GUIStyle navStyle = new GUIStyle(GUI.skin.button) { fontStyle = FontStyle.Bold, fontSize = (int)(FONT_NORMAL * scale) };

            if (CButtonStyled(new GUIContent(Helpers.GetString("ui_btn_info", "Information")), navStyle, GUILayout.Width(130 * scale), GUILayout.Height(35 * scale)))
            {
                activeDescriptionTitle = Helpers.GetString("ui_info_title", "Crafting Rules");
                activeDescriptionPopup = Helpers.GetString("ui_info_text");
            }

            if ((selectedItem != null || currentPageType != CraftingPage.MainMenu) && !ShowSettings)
            {
                if (CButtonStyled(new GUIContent(Helpers.GetString("ui_btn_back", "<< BACK")), navStyle, GUILayout.Width(130 * scale), GUILayout.Height(35 * scale)))
                {
                    if (selectedItem != null)
                    {
                        if (showIconBrowser)
                        {
                            showIconBrowser = false;
                        }
                        else
                        {
                            selectedItem = null;
                            showCustomEnchantPage = false;
                            newNameDraft = "";
                            queuedEnchantGuids.Clear();
                            activeCategories.Clear();
                            activeTypes.Clear();
                            showCategoryFilter = false;
                        }
                    }
                    else
                    {
                        currentPageType = CraftingPage.MainMenu;
                    }
                }
            }

            windowWidth = 800f * scale;
            float optionWidth = Mathf.Max(CraftingSettings.BUTTON_OPTION_WIDTH_BASE * scale, windowWidth * 0.14f);
            float closeWidth = Mathf.Max(CraftingSettings.BUTTON_CLOSE_WIDTH_BASE * scale, windowWidth * 0.06f);

            string optLabel = ShowSettings ? Helpers.GetString("ui_btn_workshop_short", "Workshop") : Helpers.GetString("ui_btn_cheats", "Options");
            if (CButtonStyled(new GUIContent(optLabel), navStyle, GUILayout.Width(optionWidth), GUILayout.Height(35 * scale)))
            {
                if (!ShowSettings && !CraftingSettings.Instance.HasOpenedCheats)
                {
                    showAbadarWarning = true;
                }
                else
                {
                    ShowSettings = !ShowSettings;
                    showAbadarWarning = false; // Reset if toggling back
                }
            }

            if (CButton(Helpers.GetString("ui_btn_close_x", "X"), GUILayout.Width(closeWidth), GUILayout.Height(35 * scale))) IsOpen = false;
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            if (showAbadarWarning) DrawAbadarWarningGUI(scale);
            else if (ShowSettings) DrawSettingsGUI(scale);
            else if (selectedItem != null) DrawItemModificationGUI(scale);
            else
            {
                switch (currentPageType)
                {
                    case CraftingPage.MainMenu: DrawMainMenuGUI(scale); break;
                    case CraftingPage.WorkshopInventory: DrawInventoryGUI(scale); break;
                    case CraftingPage.CreateWeapon: DrawCreateWeaponGUI(scale); break;
                    case CraftingPage.CreateArmor: DrawCreateArmorGUI(scale); break;
                    case CraftingPage.CreateAccessory: DrawCreateAccessoryGUI(scale); break;
                    case CraftingPage.CreateMetamagicRod: DrawCreateMetamagicRodGUI(scale); break;
                    case CraftingPage.CreateWand: DrawCreateWandGUI(scale); break;
                    case CraftingPage.CreateScroll: DrawCreateScrollGUI(scale); break;
                    case CraftingPage.CreatePotion: DrawCreatePotionGUI(scale); break;
                    case CraftingPage.CreateQuiver: DrawCreateQuiverGUI(scale, ResolvedWidth - 30f, windowHeight - 40f - 45f * scale); break;
                }
            }
            }
            finally
            {
                GUI.skin.horizontalSlider.fixedHeight = origSliderHeight;
                GUI.skin.horizontalSliderThumb.fixedWidth = origThumbWidth;
                GUI.skin.horizontalSliderThumb.fixedHeight = origThumbHeight;
            }
            GUILayout.EndArea();
        }

        void DrawMainMenuGUI(float scale)
        {
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.ExpandHeight(true));

            float windowWidth = ResolvedWidth * scale;
            float contentWidth = windowWidth - (120f * scale);

            GUIStyle sectionHeaderStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = (int)(FONT_LARGE * scale),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter, // Centré
                normal = { textColor = new Color(0.9f, 0.8f, 0.4f) }
            };

            GUIStyle btnStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = (int)(FONT_NORMAL * scale),
                fixedHeight = 75 * scale,
                wordWrap = true,
                padding = new RectOffset(20, 20, 10, 10),
                alignment = TextAnchor.MiddleCenter, // Centré
                richText = true
            };

            // Conteneur centré pour toute la page
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical(GUILayout.Width(contentWidth));
            GUILayout.Space(25 * scale);

            // --- SECTION 1 : GESTION (BLEU) ---
            GUILayout.Label("⛭  " + Helpers.GetString("ui_section_management", "GESTION DE L'ATELIER") + "  ⛭", sectionHeaderStyle);
            DrawSeparator(contentWidth, new Color(0.3f, 0.5f, 0.7f, 0.8f));
            GUILayout.Space(12 * scale);

            DrawMenuButton(new GUIContent("<b><size=" + (int)(FONT_LARGE * scale) + ">📦 " + Helpers.GetString("ui_menu_inventory", "Workshop Inventory") + "</size></b>\n" +
                                        "<color=#aaaaaa>" + Helpers.GetString("ui_desc_inventory", "Modify and upgrade your existing items") + "</color>"),
                           btnStyle, CraftingPage.WorkshopInventory, new Color(0.2f, 0.3f, 0.5f), GUILayout.Height(85 * scale));

            GUILayout.Space(40 * scale);

            // --- SECTION 2 : FORGE D'ÉQUIPEMENT (ROUGE/BRUN) ---
            GUILayout.Label("⚒  " + Helpers.GetString("ui_section_forge", "FORGE : CRÉATION D'ÉQUIPEMENT") + "  ⚒", sectionHeaderStyle);
            DrawSeparator(contentWidth, new Color(0.7f, 0.3f, 0.2f, 0.8f));
            GUILayout.Space(15 * scale);

            float colWidth3 = (contentWidth / 3f) - (10 * scale);
            Color forgeTint = new Color(0.5f, 0.25f, 0.2f);

            GUILayout.BeginHorizontal();
            DrawMenuButton(new GUIContent("<b>⚔ " + Helpers.GetString("ui_menu_create_weapon", "Create Weapon") + "</b>"), btnStyle, CraftingPage.CreateWeapon, forgeTint, GUILayout.Width(colWidth3));
            GUILayout.Space(10 * scale);
            DrawMenuButton(new GUIContent("<b>🛡 " + Helpers.GetString("ui_menu_create_armor", "Create Armor") + "</b>"), btnStyle, CraftingPage.CreateArmor, forgeTint, GUILayout.Width(colWidth3));
            GUILayout.Space(10 * scale);
            DrawMenuButton(new GUIContent("<b>💍 " + Helpers.GetString("ui_menu_create_accessory", "Create Accessory") + "</b>"), btnStyle, CraftingPage.CreateAccessory, forgeTint, GUILayout.Width(colWidth3));
            GUILayout.EndHorizontal();

            GUILayout.Space(40 * scale);

            // --- SECTION 3 : ARTISANAT MAGIQUE (VIOLET) ---
            GUILayout.Label("✨  " + Helpers.GetString("ui_section_magic", "ARTS ARCANES : OBJETS MAGIQUES") + "  ✨", sectionHeaderStyle);
            DrawSeparator(contentWidth, new Color(0.6f, 0.3f, 0.8f, 0.8f));
            GUILayout.Space(15 * scale);

            float colWidth4 = (contentWidth / 4f) - (10 * scale);
            Color magicTint = new Color(0.4f, 0.2f, 0.6f);

            GUILayout.BeginHorizontal();
            DrawMenuButton(new GUIContent("<b>🪄 " + Helpers.GetString("ui_menu_create_rod", "Rod") + "</b>"), btnStyle, CraftingPage.CreateMetamagicRod, magicTint, GUILayout.Width(colWidth4));
            GUILayout.Space(10 * scale);
            DrawMenuButton(new GUIContent("<b>⚡ " + Helpers.GetString("ui_menu_create_wand", "Wand") + "</b>"), btnStyle, CraftingPage.CreateWand, magicTint, GUILayout.Width(colWidth4));
            GUILayout.Space(10 * scale);
            DrawMenuButton(new GUIContent("<b>📜 " + Helpers.GetString("ui_menu_create_scroll", "Scroll") + "</b>"), btnStyle, CraftingPage.CreateScroll, magicTint, GUILayout.Width(colWidth4));
            GUILayout.Space(10 * scale);
            DrawMenuButton(new GUIContent("<b>🧪 " + Helpers.GetString("ui_menu_create_potion", "Potion") + "</b>"), btnStyle, CraftingPage.CreatePotion, magicTint, GUILayout.Width(colWidth4));
            GUILayout.EndHorizontal();

            GUILayout.Space(10 * scale);
            DrawMenuButton(new GUIContent("<b>" + Helpers.GetString("ui_quiver_workshop") + "</b>"),
                btnStyle, CraftingPage.CreateQuiver, magicTint, GUILayout.Width(colWidth4));

            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.EndScrollView();
        }

        private void DrawMenuButton(GUIContent content, GUIStyle style, CraftingPage targetPage, Color tint, params GUILayoutOption[] options)
        {
            Color oldBG = GUI.backgroundColor;
            GUI.backgroundColor = tint;
            if (CButtonStyled(content, style, options))
            {
                if (targetPage == CraftingPage.WorkshopInventory)
                {
                    var workshop = Game.Instance.Player.MainCharacter.Value.Get<UnitPartWilcerWorkshop>();
                    workshop?.CheckAndFinishProjects();
                    workshop?.GetBox(); // Crucial pour actualiser la liste même si aucun projet n'est fini
                }
                else if (targetPage == CraftingPage.CreateQuiver)
                {
                    quiverRecipeId = null;
                    quiverEffectSearch = "";
                    quiverSpellSearch = "";
                    quiverShowSpells = false;
                    quiverSpellTarget = QuiverSpellTarget.Enemies;
                    quiverSpellLevel = 0;
                    quiverListScrollPosition = Vector2.zero;
                    quiverListFirstControl = quiverListEndControl = 0;
                    scrollPosition = Vector2.zero;
                }
                currentPageType = targetPage;
            }
            GUI.backgroundColor = oldBG;
        }

        private void DrawSeparator(float width, Color color)
        {
            Rect rect = GUILayoutUtility.GetRect(width, 2f);
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void DrawCreateWeaponGUI(float scale) { DrawItemBrowser(scale, ItemScanner.Weapons, Helpers.GetString("ui_menu_weapon_workshop", "Weapon Workshop")); }
        void DrawCreateArmorGUI(float scale) { DrawItemBrowser(scale, ItemScanner.Armors, Helpers.GetString("ui_menu_armor_workshop", "Armor Workshop")); }
        void DrawCreateAccessoryGUI(float scale) { DrawItemBrowser(scale, ItemScanner.Accessories, Helpers.GetString("ui_menu_accessory_workshop", "Accessory Workshop")); }

        private void DrawItemBrowser(float scale, List<ItemData> items, string title)
        {
            float windowWidth = ResolvedWidth * scale;
            float contentWidth = windowWidth - (120f * scale);

            // Déclenchement automatique du scan si nécessaire
            if (items != null && items.Count == 0 && !UnifiedScanner.IsScanning && !UnifiedScanner.HasScanned)
            {
                _ = UnifiedScanner.RunFullScan();
            }

            if (UnifiedScanner.IsScanning)
            {
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                GUILayout.BeginVertical(GUILayout.Width(contentWidth));
                GUILayout.Space(50 * scale);
                GUIStyle scanStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(24 * scale), alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                GUILayout.Label(Helpers.GetString("ui_scan_blueprints_in_progress", "Scanning blueprints..."), scanStyle);
                GUILayout.Space(20 * scale);
                
                Rect progressRect = GUILayoutUtility.GetRect(contentWidth, 30 * scale);
                GUI.Box(progressRect, "");
                float progressWidth = progressRect.width * UnifiedScanner.Progress;
                GUI.Box(new Rect(progressRect.x, progressRect.y, progressWidth, progressRect.height), "", GUI.skin.box);
                
                GUIStyle progressTextStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(FONT_SMALL * scale) };
                GUI.Label(progressRect, string.Format("{0:P0} - {1}", UnifiedScanner.Progress, UnifiedScanner.StatusMessage), progressTextStyle);
                
                GUILayout.Space(20 * scale);
                GUILayout.Label(Helpers.GetString("ui_scan_warning", "This scan only happens once per session."), progressTextStyle);
                GUILayout.EndVertical();
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
                return;
            }

            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical(GUILayout.Width(contentWidth));

            GUILayout.Space(20 * scale);
            GUIStyle headerStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_HUGE * scale), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            GUILayout.Label(string.Format(Helpers.GetString("ui_page_forge_title", "{0}"), title), headerStyle);
            GUILayout.Space(10 * scale);

            // --- NOUVEAU : SÉLECTION D'ALTÉRATION GLOBALE (+0 à +5) ---
            if (currentPageType == CraftingPage.CreateWeapon || currentPageType == CraftingPage.CreateArmor)
            {
                GUILayout.BeginHorizontal("box");
                GUILayout.Label("<b>" + Helpers.GetString("ui_enhancement_level", "Enhancement Level:") + "</b>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_NORMAL * scale) }, GUILayout.Width(180 * scale));
                for (int i = 0; i <= 5; i++)
                {
                    Color oldBG = GUI.backgroundColor;
                    if (selectedAlteration == i) GUI.backgroundColor = Color.cyan;
                    if (CButton($"+{i}", GUILayout.Width(50 * scale), GUILayout.Height(30 * scale)))
                    {
                        selectedAlteration = i;
                    }
                    GUI.backgroundColor = oldBG;
                    GUILayout.Space(5 * scale);
                }
                GUILayout.EndHorizontal();
                GUILayout.Space(10 * scale);
            }

            // --- SÉLECTION DE CATÉGORIE D'ACCESSOIRE ---
            if (currentPageType == CraftingPage.CreateAccessory)
            {
                GUILayout.BeginVertical("box");
                GUILayout.Label("<b>" + Helpers.GetString("ui_category", "Category:") + "</b>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_NORMAL * scale) });
                
                // Row 1
                GUILayout.BeginHorizontal();
                string[] catRow1 = new string[] { "All", "Ring", "Neck_Amulet", "Belt", "Boots", "Gloves" };
                foreach (var cat in catRow1)
                {
                    string label = cat == "All" ? Helpers.GetString("ui_cat_all", "All") : Helpers.GetString("ui_cat_" + cat.ToLower(), cat);
                    Color oldBG = GUI.backgroundColor;
                    if (selectedAccessoryCategory == cat) GUI.backgroundColor = Color.cyan;
                    if (CButton(label, GUILayout.Height(30 * scale)))
                    {
                        selectedAccessoryCategory = cat;
                    }
                    GUI.backgroundColor = oldBG;
                    GUILayout.Space(5 * scale);
                }
                GUILayout.EndHorizontal();
                
                GUILayout.Space(5 * scale);

                // Row 2
                GUILayout.BeginHorizontal();
                string[] catRow2 = new string[] { "Glasses", "Helmet_Headband", "Cape", "Bracers", "Robe" };
                foreach (var cat in catRow2)
                {
                    string label = Helpers.GetString("ui_cat_" + cat.ToLower(), cat);
                    Color oldBG = GUI.backgroundColor;
                    if (selectedAccessoryCategory == cat) GUI.backgroundColor = Color.cyan;
                    if (CButton(label, GUILayout.Height(30 * scale)))
                    {
                        selectedAccessoryCategory = cat;
                    }
                    GUI.backgroundColor = oldBG;
                    GUILayout.Space(5 * scale);
                }
                GUILayout.EndHorizontal();
                
                GUILayout.EndVertical();
                GUILayout.Space(10 * scale);
            }

            scrollPosition = GUILayout.BeginScrollView(scrollPosition, "box");
            if (items == null || items.Count == 0)
            {
                GUILayout.Label(Helpers.GetString("ui_no_items_found", "No items found. Please run a scan."), new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter });
            }
            else
            {
                int index = 0;
                string lastCategory = null;
                foreach (var item in items)
                {
                    // NOUVEAU : On cache l'item si la variante pour le niveau sélectionné (+0, +1...) n'existe pas
                    if (!item.VariantGuids.ContainsKey(selectedAlteration)) continue;

                    // Filtrage par catégorie d'accessoire
                    if (currentPageType == CraftingPage.CreateAccessory && selectedAccessoryCategory != "All" && item.Category != selectedAccessoryCategory) continue;

                    if (currentPageType == CraftingPage.CreateAccessory && item.Category != lastCategory)
                    {
                        lastCategory = item.Category;
                        GUILayout.Space(15 * scale);
                        string localizedCategory = Helpers.GetString("ui_cat_" + lastCategory.ToLower().Replace("/", "_").Replace(" ", "_"), lastCategory);
                        GUIStyle categoryHeaderStyle = new GUIStyle(GUI.skin.label)
                        {
                            fontSize = (int)(FONT_LARGE * scale),
                            fontStyle = FontStyle.Bold,
                            normal = { textColor = new Color(0.9f, 0.7f, 0.3f) },
                            alignment = TextAnchor.MiddleLeft
                        };
                        GUILayout.Label($"👑 {localizedCategory}", categoryHeaderStyle);
                        DrawSeparator(contentWidth, new Color(0.9f, 0.7f, 0.3f, 0.4f));
                        GUILayout.Space(5 * scale);
                    }

                    index++;
                    Color oldBG = GUI.backgroundColor;
                    // Zebra stripping : alternance de couleur une ligne sur deux
                    if (index % 2 == 0) GUI.backgroundColor = new Color(0.8f, 0.8f, 0.9f, 0.15f);

                    GUILayout.BeginHorizontal("box");
                    GUI.backgroundColor = oldBG;

                    if (item.Icon != null)
                    {
                        DrawSprite(item.GetIcon(selectedAlteration), 40 * scale);
                    }

                    GUILayout.BeginVertical();
                    GUILayout.Label($"<b>{item.GetDisplayName(selectedAlteration)}</b>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_NORMAL * scale) });
                    GUILayout.Label(string.Format(Helpers.GetString("ui_item_cost", "Cost: {0} GP"), item.GetCost(selectedAlteration)), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_SMALL * scale) });
                    GUILayout.EndVertical();

                    GUILayout.FlexibleSpace();

                    // Bouton d'achat dynamique basé sur l'altération sélectionnée
                    string targetGuid = item.GetGuid(selectedAlteration);
                    bool canBuy = !string.IsNullOrEmpty(targetGuid);
                    int currentCost = item.GetCost(selectedAlteration);

                    GUI.enabled = canBuy;

                    // Bouton 1 : Vers l'établi (Workshop)
                    if (CButton(Helpers.GetString("ui_btn_buy_workshop", "WORKSHOP"), GUILayout.Width(100 * scale), GUILayout.Height(40 * scale)))
                    {
                        BuyItem(targetGuid, currentCost, false);
                    }

                    GUILayout.Space(5 * scale);

                    // Bouton 2 : Directement dans l'inventaire
                    if (CButton(Helpers.GetString("ui_btn_buy_inventory", "INVENTORY"), GUILayout.Width(100 * scale), GUILayout.Height(40 * scale)))
                    {
                        BuyItem(targetGuid, currentCost, true);
                    }

                    GUI.enabled = true;

                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView();

            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }

        void DrawCreateWandGUI(float scale)
        {
            DrawMagicItemGUI(scale, Helpers.GetString("ui_menu_wand_workshop", "Wand Workshop"), 750, 50, (s, cl, sl) => CustomEnchantmentsBuilder.GetOrBuildWand(s, cl, sl), WandFilter, CraftingSettings.Instance.ApplyWandRestrictions ? 4 : 9);
        }

        private bool PotionFilter(SpellData s)
        {
            if (!CraftingSettings.Instance.ApplyPotionRestrictions) return true;

            // Règle JDR : Niveau 0 à 3
            if (s.MinLevel > 3) return false;

            // Règle JDR : Portée non Personnelle
            if (s.Range == Kingmaker.UnitLogic.Abilities.Blueprints.AbilityRange.Personal) return false;

            // Règle JDR : Doit pouvoir cibler une créature (soi-même ou un allié)
            // Dans WOTR, les potions sont bues, donc elles doivent pouvoir affecter le buveur.
            if (!s.CanTargetFriends && !s.CanTargetSelf) return false;

            return true;
        }

        private bool ScrollFilter(SpellData s)
        {
            if (!CraftingSettings.Instance.ApplyScrollRestrictions) return true;

            // Règle JDR : Niveau 0 à 9
            if (s.MinLevel > 9) return false;

            return true;
        }

        private bool WandFilter(SpellData s)
        {
            if (!CraftingSettings.Instance.ApplyWandRestrictions) return true;

            // Règle JDR : Niveau 0 à 4
            if (s.MinLevel > 4) return false;

            return true;
        }

        void DrawCreatePotionGUI(float scale)
        {
            DrawMagicItemGUI(scale, Helpers.GetString("ui_menu_potion_workshop", "Potion Workshop"), 50, 1, (s, cl, sl) => CustomEnchantmentsBuilder.GetOrBuildPotion(s, cl, sl), PotionFilter, CraftingSettings.Instance.ApplyPotionRestrictions ? 3 : 9);
        }

        private void DrawMagicItemGUI(float scale, string title, int basePrice, int charges, Func<SpellData, int, int, BlueprintItemEquipmentUsable> builder, Predicate<SpellData> filter = null, int maxLevel = 9)
        {
            float windowWidth = ResolvedWidth * scale;
            float contentWidth = windowWidth - (120f * scale);

            // Déclenchement automatique du scan si nécessaire
            if (SpellScanner.AvailableSpells.Count == 0 && !UnifiedScanner.IsScanning)
            {
                SpellScanner.ScanAll();
            }

            if (UnifiedScanner.IsScanning)
            {
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                GUILayout.BeginVertical(GUILayout.Width(contentWidth));
                GUILayout.Space(50 * scale);
                GUIStyle scanStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(24 * scale), alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                GUILayout.Label(Helpers.GetString("ui_scan_spells_in_progress", "Scanning blueprints for spells..."), scanStyle);
                GUILayout.Space(20 * scale);
                
                // Barre de progression simulée
                Rect progressRect = GUILayoutUtility.GetRect(contentWidth, 30 * scale);
                GUI.Box(progressRect, "");
                float progressWidth = progressRect.width * UnifiedScanner.Progress;
                GUI.Box(new Rect(progressRect.x, progressRect.y, progressWidth, progressRect.height), "", GUI.skin.box);
                
                GUIStyle progressTextStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(FONT_SMALL * scale) };
                GUI.Label(progressRect, string.Format("{0:P0} - {1}", UnifiedScanner.Progress, UnifiedScanner.StatusMessage), progressTextStyle);
                
                GUILayout.Space(20 * scale);
                GUILayout.Label(Helpers.GetString("ui_scan_warning", "This scan only happens once per session."), progressTextStyle);
                GUILayout.EndVertical();
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
                return;
            }

            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical(GUILayout.Width(contentWidth));

            GUILayout.Space(20 * scale);
            GUIStyle headerStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_HUGE * scale), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            GUILayout.Label(string.Format(Helpers.GetString("ui_page_magic_title", "{0}"), title), headerStyle);
            GUILayout.Space(10 * scale);

            // Barre de recherche stylisée
            GUILayout.BeginHorizontal(GUI.skin.box);
            GUIStyle searchLabelStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale), alignment = TextAnchor.MiddleLeft };
            GUILayout.Label("🔍 " + Helpers.GetString("ui_search", "Search:"), searchLabelStyle, GUILayout.Width(110 * scale), GUILayout.Height(35 * scale));
            scrollSearch = CTextField(scrollSearch, GUILayout.ExpandWidth(true), GUILayout.Height(35 * scale));
            if (CButton("X", GUILayout.Width(35 * scale), GUILayout.Height(35 * scale))) scrollSearch = "";
            GUILayout.EndHorizontal();

            GUILayout.Space(10 * scale);

            GUILayout.BeginHorizontal();

            // LEFT: Spell List
            GUILayout.BeginVertical(GUILayout.Width(contentWidth * 0.6f));
            scrollListPos = GUILayout.BeginScrollView(scrollListPos, "box", GUILayout.Height(400 * scale));

            var filteredSpells = SpellScanner.AvailableSpells.Values
                .Where(s => (string.IsNullOrEmpty(scrollSearch) || s.Name.IndexOf(scrollSearch, StringComparison.OrdinalIgnoreCase) >= 0) && (filter == null || filter(s)))
                .OrderBy(s => s.MinLevel).ThenBy(s => s.Name);

            foreach (var spell in filteredSpells)
            {
                GUIStyle itemStyle = new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleLeft, fontSize = (int)(FONT_NORMAL * scale) };
                if (selectedScrollSpell != null && selectedScrollSpell.Guid == spell.Guid)
                {
                    itemStyle.normal.background = itemStyle.active.background;
                    itemStyle.normal.textColor = Color.cyan;
                }

                string modTag = spell.IsFromMod ? "<color=#88BBFF>[MOD]</color> " : "";
                string btnText = $"{modTag}{string.Format(Helpers.GetString("ui_lvl_format", "Lvl {0} - {1}"), spell.MinLevel, spell.Name)}";

                if (CButtonStyled(new GUIContent(btnText), itemStyle, GUILayout.Height(35 * scale)))
                {
                    selectedScrollSpell = spell;
                    scrollSpellLevel = spell.MinLevel;
                    scrollCasterLevel = Math.Max(1, spell.MinLevel * 2 - 1);
                    if (spell.MinLevel == 0) scrollCasterLevel = 1;
                }
            }
            GUILayout.EndScrollView();
            GUILayout.EndVertical();

            GUILayout.Space(20 * scale);

            // RIGHT: Config
            GUILayout.BeginVertical();
            if (selectedScrollSpell != null)
            {
                GUILayout.Label($"<b>{selectedScrollSpell.Name}</b>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_LARGE * scale) });
                if (charges > 1)
                {
                    GUILayout.Label($"{Helpers.GetString("ui_charges", "Charges")}: {charges}", new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_SMALL * scale) });
                }

                GUIStyle infoStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_SMALL * scale), richText = true };
                if (!string.IsNullOrEmpty(selectedScrollSpell.School))
                    GUILayout.Label($"<color=#CCCCCC>{Helpers.GetString("ui_school", "School")}:</color> {selectedScrollSpell.School}", infoStyle);

                if (selectedScrollSpell.Classes != null && selectedScrollSpell.Classes.Count > 0)
                    GUILayout.Label($"<color=#CCCCCC>{Helpers.GetString("ui_classes", "Classes")}:</color> {string.Join(", ", selectedScrollSpell.Classes.Take(3))}", infoStyle);

                GUILayout.Space(15 * scale);

                // Spell Level
                GUILayout.Label($"{Helpers.GetString("ui_spell_level", "Spell Level")}: {scrollSpellLevel}", new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) });
                int nextSL = (int)GUILayout.HorizontalSlider(scrollSpellLevel, selectedScrollSpell.MinLevel, maxLevel);
                if (nextSL != scrollSpellLevel)
                {
                    scrollSpellLevel = nextSL;
                    int minCL = (scrollSpellLevel == 0) ? 1 : Math.Max(1, scrollSpellLevel * 2 - 1);
                    if (scrollCasterLevel < minCL) scrollCasterLevel = minCL;
                }

                // Caster Level
                GUILayout.Label($"{Helpers.GetString("ui_caster_level", "Caster Level")}: {scrollCasterLevel}", new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) });
                int minAllowedCL = (scrollSpellLevel == 0) ? 1 : Math.Max(1, scrollSpellLevel * 2 - 1);
                scrollCasterLevel = (int)GUILayout.HorizontalSlider(scrollCasterLevel, minAllowedCL, 20);

                GUILayout.Space(20 * scale);

                int cost = (int)Math.Ceiling(basePrice * scrollCasterLevel * Math.Max(0.5f, scrollSpellLevel) * CraftingSettings.Instance.CostMultiplier);

                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label($"{Helpers.GetString("ui_total_cost", "Total Cost")}:", new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) });
                GUILayout.Label(string.Format(Helpers.GetString("ui_gp_format", "<color=yellow>{0} GP</color>"), cost), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_LARGE * scale), richText = true });
                GUILayout.EndVertical();

                GUILayout.Space(30 * scale);

                if (CButton(Helpers.GetString("ui_craft_button", "CRAFT"), GUILayout.Height(50 * scale)))
                {
                    if (Game.Instance.Player.Money >= cost)
                    {
                        var bp = builder(selectedScrollSpell, scrollCasterLevel, scrollSpellLevel);
                        if (bp != null)
                        {
                            Game.Instance.Player.Money -= cost;
                            var item = bp.CreateEntity();
                            DeferredInventoryOpener.CraftingBox.Add(item);
                            feedbackMessage = string.Format(Helpers.GetString("ui_success_created", "<color=green>Success!</color> Created: {0}"), item.Name);
                        }
                    }
                    else
                    {
                        feedbackMessage = string.Format(Helpers.GetString("ui_err_not_enough_gold_need", "<color=red>Not enough gold!</color> (Need {0} GP)"), cost);
                    }
                }
            }
            GUILayout.EndVertical();

            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }
        void DrawCreateMetamagicRodGUI(float scale)
        {
            if (selectedModel == null || selectedModel.EnchantId != "007")
            {
                selectedModel = CustomEnchantmentsBuilder.GetModelById("007");
                if (selectedModel != null)
                {
                    dynamicParamValues.Clear();
                    var sortedParams = DynamicParam.SortParamsByDependency(selectedModel.DynamicParams);
                    foreach (var p in sortedParams)
                    {
                        var evalVars = GetEvaluationVariables(selectedModel);
                        int defVal = p.GetMin(evalVars);
                        object rawDefault = p.GetDefaultValue(evalVars);
                        if (rawDefault != null)
                        {
                            if (rawDefault is int rawInt) defVal = rawInt;
                            else if (rawDefault is string defStr && p.Type == "Enum" && !string.IsNullOrEmpty(p.EnumTypeName))
                            {
                                try
                                {
                                    var enumType = Type.GetType(p.EnumTypeName);
                                    if (enumType != null) defVal = (int)Enum.Parse(enumType, defStr, true);
                                }
                                catch { }
                            }
                        }
                        dynamicParamValues[p.Name] = defVal;
                    }

                    dynamicParamValues["MetamagicCount"] = 1;
                    int initialMetamagic = dynamicParamValues.ContainsKey("Metamagic") ? dynamicParamValues["Metamagic"] : 1;
                    dynamicParamValues["Metamagic_0"] = initialMetamagic;
                }
                else
                {
                    Main.ModEntry.Logger.Error("[ATELIER] CRITICAL: Metamagic Rod model (007) not found in CustomEnchantmentsBuilder.AllModels!");
                    currentPageType = CraftingPage.MainMenu;
                    return;
                }
            }

            DrawCustomEnchantmentGUI_Content(scale);
        }

        private void DrawCreateQuiverGUI(float scale, float width, float height)
        {
            var recipes = QuiverCrafting.GetRecipes();
            if (recipes.Count == 0)
            {
                GUILayout.Label(Helpers.GetString("ui_quiver_no_recipe"));
                return;
            }

            var labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = (int)(FONT_NORMAL * scale),
                wordWrap = true
            };
            bool split = width >= 740f * scale;
            float gap = 14f * scale;
            float catalogWidth = split ? Mathf.Min(width * 0.44f, 450f * scale)
                : width - Mathf.Max(18f, GUI.skin.verticalScrollbar.fixedWidth) - gap;
            float detailsWidth = split ? width - catalogWidth - gap - 4f : width;
            quiverListHeight = Mathf.Clamp(height * (split ? 0.62f : 0.40f), 100f * scale, 345f * scale)
                - (quiverShowSpells ? 28f * scale : 0f);

            if (split) GUILayout.BeginHorizontal();
            else scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Width(detailsWidth));

            GUILayout.BeginVertical(GUILayout.Width(catalogWidth));
            string previousRecipe = quiverRecipeId;
            var recipe = DrawQuiverCatalog(recipes, catalogWidth, scale, labelStyle);
            GUILayout.EndVertical();

            if (split)
            {
                if (previousRecipe != quiverRecipeId) scrollPosition = Vector2.zero;
                GUILayout.Space(gap);
                scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Width(detailsWidth));
            }
            else GUILayout.Space(gap);

            if (recipe != null)
            {
                DrawQuiverRecipeDetails(recipe, labelStyle, detailsWidth, showSpellTargeting: true);
                quiverCapacity = DrawQuiverNumber("ui_quiver_capacity_full", quiverCapacity, 1, QuiverCrafting.MaxCapacity, labelStyle, scale);
                quiverRestRefill = CToggle(quiverRestRefill, Helpers.GetString("ui_quiver_rest_recharge"));

                var quote = QuiverCrafting.QuoteCreation(recipe.Id, quiverCapacity, quiverRestRefill);
                if (DrawQuiverSubmit(quote, "ui_craft_button", labelStyle, scale)) quiverRecipeId = null;
            }

            GUILayout.EndScrollView();
            if (split) GUILayout.EndHorizontal();
        }

        private QuiverRecipe DrawQuiverCatalog(IReadOnlyList<QuiverRecipe> recipes, float width, float scale, GUIStyle labelStyle)
        {
            GUILayout.BeginHorizontal();
            bool showSpells = quiverShowSpells;
            var tabStyle = new GUIStyle(GUI.skin.button) { fontSize = labelStyle.fontSize, stretchWidth = false };
            tabStyle.normal.textColor = quiverShowSpells ? GUI.skin.button.normal.textColor : Color.cyan;
            if (CButtonStyled(new GUIContent(Helpers.GetString("ui_quiver_effect")), tabStyle)) showSpells = false;
            tabStyle.normal.textColor = quiverShowSpells ? Color.cyan : GUI.skin.button.normal.textColor;
            if (CButtonStyled(new GUIContent(Helpers.GetString("ui_param_spell")), tabStyle)) showSpells = true;
            GUILayout.EndHorizontal();

            if (showSpells != quiverShowSpells)
            {
                quiverRecipeId = null;
                quiverShowSpells = showSpells;
                quiverListScrollPosition = Vector2.zero;
            }

            if (quiverShowSpells)
            {
                GUILayout.BeginHorizontal();
                DrawQuiverTargetButton(QuiverSpellTarget.Enemies, "ui_quiver_target_enemies", tabStyle);
                DrawQuiverTargetButton(QuiverSpellTarget.Allies, "ui_quiver_target_allies", tabStyle);
                DrawQuiverTargetButton(QuiverSpellTarget.All, "ui_quiver_target_all", tabStyle);
                GUILayout.EndHorizontal();
            }

            ref string currentSearch = ref (quiverShowSpells ? ref quiverSpellSearch : ref quiverEffectSearch);
            GUILayout.BeginHorizontal();
            GUILayout.Label(Helpers.GetString("ui_search"), labelStyle, GUILayout.ExpandWidth(false));
            string search = CTextField(currentSearch, GUILayout.ExpandWidth(true), GUILayout.Height(26f * scale));
            if (CButton("X", GUILayout.Width(28f * scale), GUILayout.Height(26f * scale))) search = "";
            GUILayout.EndHorizontal();

            if (search != currentSearch)
            {
                currentSearch = search;
                quiverListScrollPosition = Vector2.zero;
            }

            var visibleRecipes = quiverShowSpells
                ? recipes.Where(r => r.IsSpell && IsQuiverSpellTargetAllowed(r))
                : recipes.Where(r => !r.IsSpell && IsSourceAllowed(r.Source));
            string query = currentSearch.Trim();
            var matches = visibleRecipes
                .Where(r => r.Name.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0)
                .OrderBy(r => r.Name)
                .ThenBy(r => r.Id, StringComparer.Ordinal)
                .ToList();
            if (quiverShowSpells && matches.Count > 0)
            {
                DrawQuiverSpellLevels(matches, width, scale, labelStyle, tabStyle);
                matches.RemoveAll(r => r.SpellLevel != quiverSpellLevel);
            }

            var selectedRecipe = matches.FirstOrDefault(r => r.Id == quiverRecipeId);
            quiverRecipeId = selectedRecipe?.Id;
            quiverListFirstControl = processIndex;
            quiverListScrollPosition = GUILayout.BeginScrollView(quiverListScrollPosition, false, false,
                GUILayout.Height(quiverListHeight), GUILayout.ExpandWidth(true));
            if (matches.Count == 0)
                GUILayout.Label(Helpers.GetString("ui_quiver_no_recipe"), labelStyle);

            var rowStyle = new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = labelStyle.fontSize,
                clipping = TextClipping.Clip
            };
            foreach (var recipe in matches)
            {
                rowStyle.normal.textColor = quiverRecipeId == recipe.Id ? Color.cyan : GUI.skin.button.normal.textColor;
                if (CButtonStyled(new GUIContent(recipe.Name), rowStyle, fitText: false,
                    GUILayout.ExpandWidth(true), GUILayout.Height(25f * scale)) &&
                    quiverRecipeId != recipe.Id)
                {
                    selectedRecipe = recipe;
                    quiverRecipeId = recipe.Id;
                    quiverCapacity = 1;
                    quiverRestRefill = false;
                }
            }
            GUILayout.EndScrollView();
            quiverListEndControl = processIndex;
            return selectedRecipe;
        }

        private void DrawQuiverTargetButton(QuiverSpellTarget target, string labelKey, GUIStyle tabStyle)
        {
            tabStyle.normal.textColor = quiverSpellTarget == target ? Color.cyan : GUI.skin.button.normal.textColor;
            if (CButtonStyled(new GUIContent(Helpers.GetString(labelKey)), tabStyle) && quiverSpellTarget != target)
            {
                quiverSpellTarget = target;
                quiverListScrollPosition = Vector2.zero;
            }
        }

        private bool IsQuiverSpellTargetAllowed(QuiverRecipe recipe)
        {
            return quiverSpellTarget switch
            {
                QuiverSpellTarget.Enemies => recipe.CanTargetEnemies == true,
                QuiverSpellTarget.Allies => recipe.CanTargetAllies == true,
                _ => true
            };
        }

        private void DrawQuiverSpellLevels(List<QuiverRecipe> recipes, float width, float scale, GUIStyle labelStyle, GUIStyle buttonStyle)
        {
            var levels = recipes.Select(r => r.SpellLevel.Value).Distinct().OrderBy(level => level).ToArray();
            int levelToShow = levels.Contains(quiverSpellLevel) ? quiverSpellLevel : levels[0];
            int columns = Mathf.Max(1, Mathf.FloorToInt((width - 10f * scale) / (33f * scale)));
            GUILayout.Label(Helpers.GetString("ui_spell_level"), labelStyle);
            for (int first = 0; first < levels.Length; first += columns)
            {
                GUILayout.BeginHorizontal();
                for (int index = first; index < Math.Min(first + columns, levels.Length); index++)
                {
                    int level = levels[index];
                    buttonStyle.normal.textColor = level == levelToShow ? Color.cyan : GUI.skin.button.normal.textColor;
                    if (CButtonStyled(new GUIContent(level.ToString()), buttonStyle, GUILayout.Width(28f * scale)))
                        levelToShow = level;
                }
                GUILayout.EndHorizontal();
            }
            if (quiverSpellLevel == levelToShow) return;
            quiverSpellLevel = levelToShow;
            quiverListScrollPosition = Vector2.zero;
        }

        private static void DrawQuiverRecipeDetails(QuiverRecipe recipe, GUIStyle labelStyle, float viewportWidth,
            bool showSpellTargeting = false)
        {
            var boxStyle = GUI.skin.box;
            var scrollStyle = GUI.skin.scrollView;
            var scrollbar = GUI.skin.verticalScrollbar;
            // La hauteur du texte est calculée à partir de la largeur disponible, barre verticale comprise.
            float textWidth = viewportWidth - scrollStyle.padding.horizontal - scrollStyle.margin.horizontal
                - scrollbar.fixedWidth - scrollbar.margin.left
                - boxStyle.padding.horizontal - boxStyle.margin.horizontal - labelStyle.margin.horizontal;
            var labelWidth = GUILayout.Width(Mathf.Max(1f, textWidth));
            var headingStyle = new GUIStyle(labelStyle) { fontStyle = FontStyle.Bold };
            GUILayout.BeginVertical(boxStyle);
            GUILayout.Label(recipe.Name, headingStyle, labelWidth);
            if (!string.IsNullOrEmpty(recipe.Description))
            {
                var descriptionStyle = new GUIStyle(labelStyle) { richText = true, wordWrap = true, fixedHeight = 0f };
                GUILayout.Label(FormatQuiverDescription(recipe.Description), descriptionStyle, labelWidth);
            }
            if (showSpellTargeting && recipe.IsSpell)
            {
                if (recipe.CanTargetAllies == true && recipe.CanTargetEnemies == false)
                {
                    GUILayout.Label(Helpers.GetString("d9_support_shot_name"), headingStyle, labelWidth);
                    GUILayout.Label(Helpers.GetString("ui_quiver_support_shot_hint"), labelStyle, labelWidth);
                }
                if (recipe.EnemyRequiresNegativeAffinity)
                    GUILayout.Label(Helpers.GetString("ui_quiver_enemy_negative_affinity"), labelStyle, labelWidth);
            }
            if (recipe.SpellLevel.HasValue)
                GUILayout.Label($"{Helpers.GetString("ui_spell_level")}  {recipe.SpellLevel.Value}", labelStyle);
            if (recipe.CasterLevel.HasValue)
                GUILayout.Label($"{Helpers.GetString("ui_caster_level")}  {recipe.CasterLevel.Value}", labelStyle);
            if (recipe.DC.HasValue)
                GUILayout.Label($"{Helpers.GetString("ui_param_dc")}  {recipe.DC.Value}", labelStyle);
            GUILayout.EndVertical();
        }

        private static readonly Regex QuiverDescriptionTags = new Regex(
            @"<(?:(?<end>/)?(?<name>[a-z][a-z0-9_-]*)(?=[\s=/>])(?:[^<>""'\r\n]|""[^<""\r\n]*""|'[^<'\r\n]*')*|#[0-9a-f]{3,8})>",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static string FormatQuiverDescription(string description)
        {
            return QuiverDescriptionTags.Replace(description, tag =>
            {
                string name = tag.Groups["name"].Value.ToLowerInvariant();
                bool closing = tag.Groups["end"].Success;
                switch (name)
                {
                    case "b":
                    case "i":
                        return closing ? $"</{name}>" : $"<{name}>";
                    case "br":
                        return closing ? string.Empty : "\n";
                    case "p":
                        return closing ? "\n\n" : string.Empty;
                    default:
                        return string.Empty;
                }
            });
        }

        private int DrawQuiverNumber(string labelKey, int value, int min, int max, GUIStyle labelStyle, float scale)
        {
            value = Mathf.Clamp(value, min, max);
            GUILayout.Label($"{Helpers.GetString(labelKey)}  {value}", labelStyle);
            if (min == max) return value;

            GUILayout.BeginHorizontal();
            if (CButton("-", GUILayout.Width(30f * scale)) && value > min) value--;
            value = Mathf.RoundToInt(GUILayout.HorizontalSlider(value, min, max, GUILayout.MaxWidth(210f * scale)));
            if (CButton("+", GUILayout.Width(30f * scale)) && value < max) value++;
            GUILayout.EndHorizontal();
            return Mathf.Clamp(value, min, max);
        }

        private bool DrawQuiverSubmit(QuiverQuote quote, string buttonKey, GUIStyle labelStyle, float scale)
        {
            string errorFallback = Helpers.GetString("ui_err_generate_item");
            if (!quote.IsValid)
            {
                GUILayout.Label(Helpers.GetString(quote.ErrorKey ?? "ui_err_generate_item", errorFallback),
                    new GUIStyle(labelStyle) { richText = true });
                return false;
            }

            GUILayout.Label(string.Format(Helpers.GetString("ui_quiver_quote_format"), quote.Price, quote.Days), labelStyle);
            bool hasMoney = Game.Instance.Player.Money >= quote.Price;
            string buttonText = hasMoney
                ? Helpers.GetString(buttonKey)
                : string.Format(Helpers.GetString("ui_err_no_gold_button"), quote.Price);
            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && hasMoney;
            bool pressed = CButton(buttonText, GUILayout.Height(30f * scale), GUILayout.ExpandWidth(false));
            GUI.enabled = wasEnabled;
            if (!pressed || !hasMoney || !wasEnabled) return false;

            bool submitted = QuiverCrafting.TrySubmit(quote, out string errorKey);
            feedbackMessage = submitted
                ? Helpers.GetString("ui_quiver_order_submitted")
                : Helpers.GetString(errorKey ?? "ui_err_generate_item", errorFallback);
            return submitted;
        }

        internal static string FormatQuiverStatus(QuiverState state)
        {
            return string.Format(Helpers.GetString("ui_quiver_charges_format"), state.Charges, state.Capacity)
                + "\n" + Helpers.GetString(state.RestRefill ? "ui_quiver_recovery_enabled" : "ui_quiver_recovery_disabled");
        }

        private void DrawQuiverServiceGUI(QuiverState state, float scale)
        {
            var labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = (int)(FONT_NORMAL * scale),
                wordWrap = true
            };
            GUILayout.Label(FormatQuiverStatus(state), labelStyle);
            var recipe = QuiverCrafting.GetRecipe(selectedItem);
            if (recipe == null)
            {
                GUILayout.Label(Helpers.GetString("ui_quiver_item_unavailable"), labelStyle);
                return;
            }

            float detailsWidth = ResolvedWidth - 30f - GUI.skin.box.padding.horizontal - GUI.skin.box.margin.horizontal;
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Width(detailsWidth));
            DrawQuiverRecipeDetails(recipe, labelStyle, detailsWidth);
            quiverCapacity = DrawQuiverNumber("ui_quiver_capacity", quiverCapacity, state.Capacity,
                Math.Max(state.Capacity, QuiverCrafting.MaxCapacity), labelStyle, scale);
            if (!state.RestRefill)
            {
                if (state.LegacyRestCreditSlots > 0) GUILayout.Label(Helpers.GetString("ui_quiver_legacy_credit"), labelStyle);
                quiverRestRefill = CToggle(quiverRestRefill, Helpers.GetString("ui_quiver_rest_recharge"));
            }
            bool restRefill = state.RestRefill || quiverRestRefill;
            if (restRefill && quiverCapacity > state.Capacity)
                GUILayout.Label(Helpers.GetString("ui_quiver_recharge_expansion_hint"), labelStyle);

            int availableSpace = Math.Max(0, quiverCapacity - state.Charges);
            if (availableSpace > 0) quiverFill = CToggle(quiverFill, Helpers.GetString("ui_quiver_fill"));
            bool fill = quiverFill && availableSpace > 0;
            if (!fill) quiverStock = DrawQuiverNumber("ui_quiver_lot_quantity", quiverStock, 0, availableSpace, labelStyle, scale);

            bool buyLot = fill || quiverStock > 0;
            bool upgrade = quiverCapacity != state.Capacity || restRefill != state.RestRefill;
            if (buyLot || upgrade)
            {
                var quote = QuiverCrafting.QuoteService(selectedItem, quiverCapacity, restRefill, fill ? 0 : quiverStock, fill);
                if (fill && quote.IsValid)
                    GUILayout.Label($"{Helpers.GetString("ui_quiver_lot_quantity")}  {quote.Quantity}", labelStyle);
                string buttonKey = "ui_quiver_submit_service";
                if (!buyLot) buttonKey = "ui_quiver_buy_upgrade";
                else if (!upgrade) buttonKey = "ui_quiver_buy_lot";
                if (DrawQuiverSubmit(quote, buttonKey, labelStyle, scale)) selectedItem = null;
            }
            GUILayout.EndScrollView();
        }
        void DrawCreateScrollGUI(float scale)
        {
            DrawMagicItemGUI(scale, Helpers.GetString("ui_menu_scroll_workshop", "Scroll Workshop"), 25, 1, (s, cl, sl) => CustomEnchantmentsBuilder.GetOrBuildScroll(s, cl, sl), ScrollFilter, CraftingSettings.Instance.ApplyScrollRestrictions ? 9 : 10);
        }


        private string inventorySearch = "";
        void DrawInventoryGUI(float scale)
        {
            var workshop = Game.Instance.Player.MainCharacter.Value.Get<UnitPartWilcerWorkshop>();
            var allItems = workshop?.GetBox()?.Items?.ToList() ?? new List<ItemEntity>();

            float windowWidth = ResolvedWidth * scale;
            float contentWidth = windowWidth - (120f * scale);

            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical(GUILayout.Width(contentWidth));

            // --- BARRE DE RECHERCHE ET FILTRES ---
            GUILayout.BeginHorizontal();
            GUIStyle searchLabelStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale), alignment = TextAnchor.MiddleLeft };
            GUIStyle searchFieldStyle = new GUIStyle(GUI.skin.textField) { fontSize = (int)(FONT_NORMAL * scale), alignment = TextAnchor.MiddleLeft };
            GUILayout.Label("🔍 " + Helpers.GetString("ui_search", "Search:"), searchLabelStyle, GUILayout.Width(110 * scale), GUILayout.Height(35 * scale));
            inventorySearch = CTextFieldStyled(inventorySearch, searchFieldStyle, GUILayout.ExpandWidth(true), GUILayout.Height(35 * scale));
            if (CButton("X", GUILayout.Width(35 * scale), GUILayout.Height(35 * scale))) inventorySearch = "";
            GUILayout.EndHorizontal();

            GUILayout.Space(10 * scale);

            GUILayout.BeginHorizontal();
            GUIStyle filterBtnStyle = new GUIStyle(GUI.skin.button) { fontSize = (int)(FONT_SMALL * scale), fixedHeight = 30 * scale };

            bool filterAll = activeTypes.Count == 0 || activeTypes.Count == 3;
            if (CButtonStyled(new GUIContent(Helpers.GetString("ui_filter_all", "Show All")), filterAll ? new GUIStyle(filterBtnStyle) { normal = { textColor = Color.yellow } } : filterBtnStyle, GUILayout.Width(120 * scale)))
                activeTypes.Clear();

            GUILayout.Space(5 * scale);
            bool filterWep = activeTypes.Contains("Weapon") && activeTypes.Count == 1;
            if (CButtonStyled(new GUIContent("⚔ " + Helpers.GetString("ui_type_weapon", "Weapon")), filterWep ? new GUIStyle(filterBtnStyle) { normal = { textColor = Color.yellow } } : filterBtnStyle, GUILayout.Width(120 * scale)))
            { activeTypes.Clear(); activeTypes.Add("Weapon"); }

            GUILayout.Space(5 * scale);
            bool filterArm = activeTypes.Contains("Armor") && activeTypes.Count == 1;
            if (CButtonStyled(new GUIContent("🛡 " + Helpers.GetString("ui_type_armor", "Armor")), filterArm ? new GUIStyle(filterBtnStyle) { normal = { textColor = Color.yellow } } : filterBtnStyle, GUILayout.Width(120 * scale)))
            { activeTypes.Clear(); activeTypes.Add("Armor"); }

            GUILayout.Space(5 * scale);
            bool filterAcc = activeTypes.Contains("Other") && activeTypes.Count == 1;
            if (CButtonStyled(new GUIContent("💍 " + Helpers.GetString("ui_type_other", "Accessory")), filterAcc ? new GUIStyle(filterBtnStyle) { normal = { textColor = Color.yellow } } : filterBtnStyle, GUILayout.Width(120 * scale)))
            { activeTypes.Clear(); activeTypes.Add("Other"); }

            GUILayout.EndHorizontal();

            GUILayout.Space(15 * scale);
            DrawSeparator(contentWidth, new Color(0.4f, 0.4f, 0.4f));
            GUILayout.Space(15 * scale);

            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.ExpandHeight(true));

            // Filtrage des items
            var filteredItems = allItems.Where(it =>
            {
                if (it.Blueprint is BlueprintItemEquipmentUsable && QuiverCrafting.GetState(it) == null) return false;
                if (!string.IsNullOrEmpty(inventorySearch) && !it.Name.ToLower().Contains(inventorySearch.ToLower())) return false;
                if (activeTypes.Count > 0 && activeTypes.Count < 3)
                {
                    if (activeTypes.Contains("Weapon") && it.Blueprint is BlueprintItemWeapon) return true;
                    if (activeTypes.Contains("Armor") && (it.Blueprint is BlueprintItemArmor || it.Blueprint is BlueprintItemShield)) return true;
                    if (activeTypes.Contains("Other") && !(it.Blueprint is BlueprintItemWeapon) && !(it.Blueprint is BlueprintItemArmor) && !(it.Blueprint is BlueprintItemShield)) return true;
                    return false;
                }
                return true;
            }).ToList();

            if (!filteredItems.Any())
            {
                GUIStyle emptyStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale), alignment = TextAnchor.MiddleCenter, richText = true };
                GUILayout.Label("\n\n" + Helpers.GetString("ui_no_item_match", "(No items match the current filters)"), emptyStyle);
            }
            else
            {
                GUIStyle entryStyle = new GUIStyle(GUI.skin.button)
                {
                    wordWrap = true,
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = (int)(FONT_NORMAL * scale),
                    richText = true,
                    padding = new RectOffset(10, 10, 10, 10)
                };

                int cols = 2;
                float itemWidth = (contentWidth / (float)cols) - (15 * scale);

                for (int i = 0; i < filteredItems.Count; i += cols)
                {
                    GUILayout.BeginHorizontal();
                    for (int j = 0; j < cols && (i + j) < filteredItems.Count; j++)
                    {
                        var it = filteredItems[i + j];
                        var project = workshop?.ActiveProjects.FirstOrDefault(p => p.Item == it || (p.Quiver != null && p.ItemId == it.UniqueId));

                        string typePrefix = "";
                        Color typeColor = new Color(0.4f, 0.4f, 0.4f); // Gris par défaut

                        if (it.Blueprint is BlueprintItemWeapon) { typePrefix = "⚔ "; typeColor = new Color(0.5f, 0.25f, 0.2f); }
                        else if (it.Blueprint is BlueprintItemArmor || it.Blueprint is BlueprintItemShield) { typePrefix = "🛡 "; typeColor = new Color(0.3f, 0.4f, 0.5f); }
                        else { typePrefix = "💍 "; typeColor = new Color(0.4f, 0.3f, 0.5f); }

                        string label = $"<b>{typePrefix}{it.Name}</b>";
                        if (project != null) label += "\n<color=#ffcc00>" + Helpers.GetString("ui_in_forge", "(In forge...)") + "</color>";

                        Color oldBG = GUI.backgroundColor;
                        GUI.backgroundColor = typeColor;
                        if (CButtonStyled(new GUIContent(label), entryStyle, GUILayout.Width(itemWidth), GUILayout.Height(70 * scale)))
                        {
                            // On vérifie si c'est une arme double
                            bool isDouble = false;
                            if (it.Blueprint is BlueprintItemWeapon bpw)
                            {
                                isDouble = bpw.Double || bpw.CountAsDouble;
                            }

                            if (isDouble)
                            {
                                doubleWeaponCandidate = it;
                                showDoubleWeaponChoice = true;
                            }
                            else
                            {
                                FinalizeSelection(it);
                            }
                        }
                        GUI.backgroundColor = oldBG;
                        if (j < cols - 1) GUILayout.Space(10 * scale);
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.Space(10 * scale);
                }
            }
            GUILayout.EndScrollView();
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }

        void DrawItemModificationGUI(float scale)
        {
            float windowWidth = ResolvedWidth * scale;
            float contentWidth = windowWidth - (120f * scale);
            if (showIconBrowser)
            {
                DrawIconBrowserGUI(scale);
                return;
            }

            var workshop = Game.Instance.Player.MainCharacter.Value.Get<UnitPartWilcerWorkshop>();
            var activeProject = workshop?.ActiveProjects.FirstOrDefault(p =>
                p.Item == selectedItem || (p.Quiver != null && p.ItemId == selectedItem.UniqueId));

            GUILayout.BeginVertical(GUI.skin.box);

            if (activeProject != null)
            {
                long remainingTicks = activeProject.FinishTimeTicks - Game.Instance.Player.GameTime.Ticks;
                double remainingDays = Math.Max(0, remainingTicks / (double)TimeSpan.TicksPerDay);
                GUILayout.Label(Helpers.GetString("ui_wilcer_working", "<b>WILCER IS CURRENTLY WORKING ON THIS ITEM</b>"), new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter });
                string remText = string.Format(Helpers.GetString("ui_time_remaining", "Estimated remaining time: {0:F1} days"), remainingDays);
                GUILayout.Label(remText, new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(FONT_NORMAL * scale) });
                GUILayout.Space(20);
                if (CButton(Helpers.GetString("ui_btn_close_ui", "Close Interface"), GUILayout.Height(40 * scale))) IsOpen = false;
                GUILayout.EndVertical();
                return;
            }

            var quiver = QuiverCrafting.GetState(selectedItem);
            if (quiver != null)
            {
                DrawQuiverServiceGUI(quiver, scale);
                GUILayout.EndVertical();
                return;
            }

            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true, GUILayout.ExpandHeight(true));

            // --- SECTION RENOMMAGE ---
            GUILayout.Label(Helpers.GetString("ui_special_action_rename", "Special Action: Rename item (Free)"), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) });
            GUILayout.BeginHorizontal();

            float buttonsSpace = (120f + 100f + 25f) * scale;
            float padding = (45f + 20f) * scale;
            float exactTextWidth = contentWidth - buttonsSpace - padding;

            GUIStyle textFieldStyle = new GUIStyle(GUI.skin.textField);
            textFieldStyle.wordWrap = false;
            textFieldStyle.fontSize = (int)(FONT_NORMAL * scale);

            newNameDraft = CTextFieldStyled(newNameDraft, textFieldStyle, GUILayout.Width(exactTextWidth), GUILayout.Height(35 * scale));
            GUILayout.Space(10 * scale);

            if (CButton(Helpers.GetString("ui_btn_rename_action", "Rename"), GUILayout.Width(120 * scale), GUILayout.Height(35 * scale)))
            {
                ItemRenamer.RenameItem(selectedItem, newNameDraft);
                feedbackMessage = Helpers.GetString("ui_feedback_renamed", "The item has been renamed!");
            }

            if (selectedItem != null && CButton(Helpers.GetString("ui_btn_auto_name", "Auto"), GUILayout.Width(100 * scale), GUILayout.Height(35 * scale)))
            {
                string autoName = ItemRenamer.GenerateAutoName(selectedItem);
                ItemRenamer.RenameItem(selectedItem, autoName);
                newNameDraft = autoName;
                feedbackMessage = Helpers.GetString("ui_feedback_autoname_gen", "Automatic name generated.");
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10 * scale);

            // --- SECTION ICÔNE ---
            GUILayout.Label(Helpers.GetString("ui_special_action_icon", "Special Action: Change icon (Free)"), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) });
            GUILayout.BeginHorizontal();

            // Aperçu de l'icône actuelle (Patchée par Harmony si personnalisée)
            DrawSprite(selectedItem.Icon, 40 * scale);
            GUILayout.Space(10 * scale);

            if (CButton(Helpers.GetString("ui_btn_change_icon", "Change Icon"), GUILayout.Width(150 * scale), GUILayout.Height(40 * scale)))
            {
                showIconBrowser = true;
                iconScrollPos = Vector2.zero;
            }

            GUILayout.Space(10 * scale);

            if (CButton(Helpers.GetString("ui_btn_reset_icon", "Reset"), GUILayout.Width(120 * scale), GUILayout.Height(40 * scale)))
            {
                ItemRenamer.ChangeIcon(selectedItem, null);
                feedbackMessage = Helpers.GetString("ui_feedback_icon_reset", "Icon reset to default.");
            }

            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.Space(10 * scale);

            // --- SECTION DESCRIPTION ---
            GUILayout.Label(Helpers.GetString("ui_btn_change_description", "Edit Description"), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) });
            GUILayout.BeginHorizontal();

            if (CButton(Helpers.GetString("ui_btn_change_description", "Edit Description"), GUILayout.Width(200 * scale), GUILayout.Height(40 * scale)))
            {
                editedDescription = selectedItem.Description;
                showDescriptionEditor = true;
            }

            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.Space(20);
            Div(scale);
            GUILayout.Space(10);

            // --- GESTION DU REFILTRAGE ---
            bool selectionChanged = filtersDirty;
            if (selectedItem != lastSelectedItem || enchantmentSearch != lastSearch || activeCategories.Count != lastCategoryCount || activeTypes.Count != lastTypeCount || selectionChanged)
            {
                // On détecte si c'est UNIQUEMENT la sélection qui a changé
                bool filtersUnchanged = (selectedItem == lastSelectedItem && enchantmentSearch == lastSearch && activeCategories.Count == lastCategoryCount && activeTypes.Count == lastTypeCount);

                lastSelectedItem = selectedItem;
                lastSearch = enchantmentSearch;
                lastCategoryCount = activeCategories.Count;
                lastTypeCount = activeTypes.Count;
                filtersDirty = false;

                RebuildFilteredList();

                // On ne reset la page que si les filtres (recherche, catégories, types) ont changé.
                // Si c'est juste une coche/décoche, on reste sur la même page pour éviter de perdre sa place.
                if (!filtersUnchanged) currentPage = 0;
            }


            // --- SECTION : ENCHANTEMENTS DÉJÀ PRÉSENTS ---
            GUILayout.Label(Helpers.GetString("ui_applied_enchants", "Applied Enchantments:"), new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, fontSize = (int)(FONT_NORMAL * scale) });
            var currentEnchants = selectedItem.Enchantments.ToList();
            if (!currentEnchants.Any())
            {
                GUILayout.Label(Helpers.GetString("ui_no_magic_enchants", "<i>(No magic enchantment)</i>"), new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_SMALL * scale) });
            }
            else
            {
                foreach (var ench in currentEnchants)
                {
                    string guid = ench.Blueprint.AssetGuid.ToString();
                    var overrideData = EnchantmentScanner.GetByGuid(guid);
                    int pointValue = overrideData?.PointCost ?? ench.Blueprint.EnchantmentCost;
                    if (pointValue < 0) pointValue = 0;
                    GUIStyle rowLabelStyle = new GUIStyle(GUI.skin.label)
                    {
                        fontSize = (int)(FONT_NORMAL * scale),
                        alignment = TextAnchor.MiddleLeft,
                        wordWrap = false
                    };
                    GUILayout.BeginHorizontal(GUI.skin.box);
                    string displayName = DescriptionManager.GetDisplayName(ench.Blueprint, overrideData);
                    GUILayout.Label($"{displayName} (+{pointValue})", rowLabelStyle, GUILayout.ExpandWidth(true), GUILayout.Height(20 * scale));

                    // POUR LES OBJETS DÉJÀ APPLIQUÉS (RÉSOLU DYNAMIQUEMENT)
                    DescriptionSource genSource = DescriptionSource.None;
                    string appliedDesc = DescriptionManager.GetLocalizedDescription(ench.Blueprint, overrideData, out genSource);
                    string color;
                    if (!string.IsNullOrEmpty(appliedDesc) && genSource == DescriptionSource.Official)
                    {
                        color = "#3498db"; // Bleu (Official)
                    }
                    else if (!string.IsNullOrEmpty(appliedDesc) && genSource == DescriptionSource.Generated)
                    {
                        color = "#f1c40f"; // Jaune (Généré)
                    }
                    else
                    {
                        color = "#e74c3c"; // Rouge (Fallback / TODO)
                        if (string.IsNullOrEmpty(appliedDesc)) appliedDesc = Helpers.GetString("ui_desc_needed", "TODO: Description needed for this enchantment.");
                    }

                    GUIContent infoContent = new GUIContent($"<color={color}>{Helpers.GetString("ui_btn_description", "Description")}</color>");
                    GUIStyle infoStyle = new GUIStyle(GUI.skin.button)
                    {
                        richText = true,
                        fontStyle = FontStyle.Bold,
                        fontSize = (int)(FONT_TINY * scale),
                        alignment = TextAnchor.MiddleCenter,
                        padding = new RectOffset(2, 2, 0, 0)
                    };

                    if (CButtonStyled(infoContent, infoStyle, GUILayout.Width(100 * scale), GUILayout.Height(20 * scale)))
                    {
                        activeDescriptionTitle = displayName;
                        activeDescriptionPopup = appliedDesc;
                    }

                    bool isNative = (selectedItem.Blueprint.Enchantments?.Any(bp => bp == ench.Blueprint) ?? false);

                    if (isNative)
                    {
                        GUIStyle cantStyle = new GUIStyle(GUI.skin.label)
                        {
                            fontSize = (int)(FONT_NORMAL * scale),
                            alignment = TextAnchor.MiddleCenter,
                            normal = { textColor = new Color(0.7f, 0.7f, 0.7f, 0.8f) }
                        };
                        GUILayout.Label(Helpers.GetString("ui_btn_cant_remove", "Can't remove"), cantStyle, GUILayout.Width(100 * scale), GUILayout.Height(20 * scale));
                    }
                    else
                    {
                        GUIStyle removeStyle = new GUIStyle(GUI.skin.button)
                        {
                            fontSize = (int)(FONT_TINY * scale),
                            alignment = TextAnchor.MiddleCenter,
                            padding = new RectOffset(2, 2, 0, 0)
                        };
                        if (CButtonStyled(new GUIContent(Helpers.GetString("ui_btn_remove", "Remove")), removeStyle, GUILayout.Width(100 * scale), GUILayout.Height(20 * scale)))
                        {
                            selectedItem.RemoveEnchantment(ench);
                            selectedItem.Identify();
                            filtersDirty = true;
                        }
                    }
                    GUILayout.EndHorizontal();
                }
            }

            GUILayout.Space(20);
            Div(scale);
            GUILayout.Space(10);

            // --- ONGLETS : STANDART VS CUSTOM ---
            GUILayout.BeginHorizontal();

            GUIStyle tabStyleNormal = new GUIStyle(GUI.skin.button) { fontSize = (int)(FONT_NORMAL * scale), fontStyle = FontStyle.Normal };
            GUIStyle tabStyleActive = new GUIStyle(GUI.skin.button) { fontSize = (int)(FONT_NORMAL * scale), fontStyle = FontStyle.Bold };
            tabStyleActive.normal.textColor = Color.yellow;

            if (CButtonStyled(new GUIContent(Helpers.GetString("ui_tab_standard", "Available Enchantments")), !showCustomEnchantPage ? tabStyleActive : tabStyleNormal, GUILayout.Height(40 * scale), GUILayout.ExpandWidth(true)))
            {
                showCustomEnchantPage = false;
            }
            if (CButtonStyled(new GUIContent(Helpers.GetString("ui_tab_custom", "Custom Enchantments")), showCustomEnchantPage ? tabStyleActive : tabStyleNormal, GUILayout.Height(40 * scale), GUILayout.ExpandWidth(true)))
            {
                showCustomEnchantPage = true;
                selectedModel = null; // Reset selection when switching to tab
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(15);

            if (showCustomEnchantPage)
            {
                DrawCustomEnchantmentGUI_Content(scale);
            }
            else
            {
                // --- RECHERCHE + LISTE STANDART ---
                // -- UI FILTRE DES TYPES --
                DrawTypeFilters(scale);

                GUILayout.Space(10);

                // On récupère TOUTE la liste directement, pour laisser l'UI gérer les types
                List<EnchantmentData> rawAvailable;
                lock (EnchantmentScanner.MasterList)
                {
                    rawAvailable = EnchantmentScanner.MasterList.ToList();
                }

                // On filtre d'abord par Type
                var typeFilteredAvailable = new List<EnchantmentData>();
                foreach (var data in rawAvailable)
                {
                    if (activeTypes.Contains(data.Type) || queuedEnchantGuids.Contains(data.Guid))
                    {
                        typeFilteredAvailable.Add(data);
                    }
                }

                // -- EXTRACTION DES CATÉGORIES (basée uniquement sur les types actifs) --
                HashSet<string> uniqueCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var data in typeFilteredAvailable)
                {
                    var cleanCats = data.Categories != null ? data.Categories.Where(c => !string.Equals(c, "Discovered", StringComparison.OrdinalIgnoreCase)).ToList() : new List<string>();
                    if (cleanCats.Count == 0) uniqueCategories.Add(Helpers.GetString("ui_cat_untyped", "Sans catégorie"));
                    else foreach (var cat in cleanCats) uniqueCategories.Add(cat);
                }
                List<string> allCategoriesList = uniqueCategories.ToList();
                allCategoriesList.Sort();

                // -- UI RECHERCHE & FILTRES CATÉGORIES --
                GUILayout.BeginHorizontal();
                GUILayout.Label(Helpers.GetString("ui_search_label", "Search: "), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) }, GUILayout.Width(100 * scale));
                enchantmentSearch = CTextField(enchantmentSearch, GUILayout.ExpandWidth(true));

                string filterBtnText = activeCategories.Count > 0 ? string.Format(Helpers.GetString("ui_filter_active_btn", "Filters ({0}) \u25bc"), activeCategories.Count) : Helpers.GetString("ui_filter_all_btn", "Filters (All) \u25bc");
                if (CButton(filterBtnText, GUILayout.Width(130 * scale))) showCategoryFilter = !showCategoryFilter;
                GUILayout.EndHorizontal();

                if (showCategoryFilter)
                {
                    GUILayout.BeginVertical(GUI.skin.box);
                    GUILayout.BeginHorizontal();
                    if (CButton(Helpers.GetString("ui_filter_check_all", "Check All"), GUILayout.Width(120 * scale))) foreach (var c in allCategoriesList) activeCategories.Add(c);
                    if (CButton(Helpers.GetString("ui_filter_uncheck_all", "Uncheck All"), GUILayout.Width(120 * scale))) activeCategories.Clear();
                    GUILayout.Label(activeCategories.Count == 0 ? Helpers.GetString("ui_filter_none_active", " <i>(No filter active = Show all)</i>") : "", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_NORMAL * scale) });
                    GUILayout.EndHorizontal();
                    GUILayout.Space(5);

                    int cols = 3;
                    int currentCol = 0;
                    GUILayout.BeginHorizontal();
                    foreach (var cat in allCategoriesList)
                    {
                        bool isActive = activeCategories.Contains(cat);
                        bool toggled = CToggle(isActive, cat, GUILayout.Width(240 * scale));
                        if (toggled && !isActive) activeCategories.Add(cat);
                        if (!toggled && isActive) activeCategories.Remove(cat);

                        currentCol++;
                        if (currentCol >= cols)
                        {
                            GUILayout.EndHorizontal();
                            GUILayout.BeginHorizontal();
                            currentCol = 0;
                        }
                    }
                    GUILayout.EndHorizontal();
                    GUILayout.EndVertical();
                }

                GUILayout.Space(5);

                if (EnchantmentScanner.IsSyncing)
                {
                    GUILayout.Label($"({EnchantmentScanner.LastSyncMessage})", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_SMALL * scale), alignment = TextAnchor.MiddleCenter });
                }

                GUILayout.Space(5);

                GUILayout.BeginVertical(GUI.skin.box);

                if (EnchantmentScanner.IsSyncing)
                {
                    GUILayout.Label(Helpers.GetString("ui_scan_in_progress", "Scan en cours — aucun enchantement disponible pour l'instant."), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_SMALL * scale), alignment = TextAnchor.MiddleCenter });
                }
                else
                {
                    // -- NAVIGATION DE PAGINATION --
                    // -- DYNAMIC PAGINATION CALCULATION --
                    float currentWindowHeight = Mathf.Min(ResolvedHeight * scale, Screen.height * 0.9f);
                    // Pagination manuelle basée sur les réglages
                    int totalItems = cachedFilteredEnchantments.Count;
                    int totalPages = Mathf.Max(1, Mathf.CeilToInt((float)totalItems / CraftingSettings.Instance.ItemsPerPage));
                    if (currentPage >= totalPages) currentPage = totalPages - 1;


                    GUILayout.BeginHorizontal();
                    GUIStyle paginationStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_SMALL * scale), alignment = TextAnchor.MiddleLeft };
                    GUIStyle pageInputStyle = new GUIStyle(GUI.skin.textField) { fontSize = (int)(FONT_SMALL * scale), alignment = TextAnchor.MiddleCenter };
                    GUIStyle pageInfoStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(FONT_SMALL * scale) };

                    // --- GAUCHE : NAVIGATION ---
                    if (string.IsNullOrEmpty(pageInput)) pageInput = (currentPage + 1).ToString();
                    GUI.enabled = (currentPage > 0);
                    if (CButton("<<", GUILayout.Width(45 * scale))) { currentPage = 0; pageInput = "1"; }
                    if (CButton("<", GUILayout.Width(45 * scale))) { currentPage--; pageInput = (currentPage + 1).ToString(); }
                    GUI.enabled = true;

                    GUILayout.Space(10 * scale);

                    // --- CENTRE : PAGE INTERACTIVE ---
                    GUILayout.BeginHorizontal(GUILayout.Width(180 * scale));
                    GUILayout.Label(Helpers.GetString("ui_pagination_page", "Page "), paginationStyle);
                    pageInput = CTextFieldStyled(pageInput, pageInputStyle, GUILayout.Width(40 * scale), GUILayout.Height(22 * scale));

                    // Détection Entrée pour la page
                    if (Event.current.isKey && Event.current.keyCode == KeyCode.Return)
                    {
                        if (int.TryParse(pageInput, out int p))
                        {
                            currentPage = Mathf.Clamp(p - 1, 0, totalPages - 1);
                            pageInput = (currentPage + 1).ToString();
                        }
                    }

                    GUILayout.Label(" / " + totalPages, paginationStyle);
                    GUILayout.EndHorizontal();

                    GUILayout.Space(10 * scale);

                    // --- CENTRE-DROITE : INFO TOTAL ---
                    GUILayout.Label($"({totalItems} {Helpers.GetString("ui_pagination_items", "items")})", pageInfoStyle);

                    GUILayout.Space(10 * scale);

                    GUI.enabled = (currentPage < totalPages - 1);
                    if (CButton(">", GUILayout.Width(45 * scale))) { currentPage++; pageInput = (currentPage + 1).ToString(); }
                    if (CButton(">>", GUILayout.Width(45 * scale))) { currentPage = totalPages - 1; pageInput = (currentPage + 1).ToString(); }
                    GUI.enabled = true;

                    GUILayout.FlexibleSpace();

                    // --- DROITE : RÉGLAGES AFFICHAGE ---
                    GUILayout.Label(Helpers.GetString("ui_pagination_items_per_page", "Items: "), paginationStyle, GUILayout.Width(100 * scale));
                    if (string.IsNullOrEmpty(itemsPerPageInput)) itemsPerPageInput = CraftingSettings.Instance.ItemsPerPage.ToString();
                    itemsPerPageInput = CTextFieldStyled(itemsPerPageInput, pageInputStyle, GUILayout.Width(40 * scale), GUILayout.Height(22 * scale));

                    // Détection Entrée pour ItemsPerPage
                    if (Event.current.isKey && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter))
                    {
                        if (int.TryParse(itemsPerPageInput, out int val) && val > 0)
                        {
                            CraftingSettings.Instance.ItemsPerPage = val;
                            CraftingSettings.Instance.Save(Main.ModEntry);
                            filtersDirty = true;
                        }
                    }

                    GUILayout.EndHorizontal();

                    GUILayout.Space(5);

                    // -- EN-TÊTES DU TABLEAU --
                    GUILayout.BeginHorizontal();
                    GUIStyle headerStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, fontSize = (int)(FONT_SMALL * scale) };
                    GUIStyle headerCenterStyle = new GUIStyle(headerStyle) { alignment = TextAnchor.MiddleCenter };

                    GUILayout.Label(Helpers.GetString("ui_header_name", "Name"), headerStyle, GUILayout.ExpandWidth(true));
                    GUILayout.Space(100 * scale); // Espace pour le bouton description (non titré)
                    GUILayout.Label(Helpers.GetString("ui_header_slot_affinity", "Slot Affinity"), headerCenterStyle, GUILayout.Width(120 * scale));
                    GUILayout.Label(Helpers.GetString("ui_header_cost", "Cost / Time"), headerCenterStyle, GUILayout.Width(180 * scale));
                    GUILayout.EndHorizontal();

                    var currentSelectedList = queuedEnchantGuids.Select(g => EnchantmentScanner.GetByGuid(g)).Where(d => d != null).ToList();

                    int startIdx = currentPage * CraftingSettings.Instance.ItemsPerPage;
                    int endIdx = Mathf.Min(startIdx + CraftingSettings.Instance.ItemsPerPage, cachedFilteredEnchantments.Count);

                    for (int i = startIdx; i < endIdx; i++)
                    {
                        var data = cachedFilteredEnchantments[i];
                        DrawEnchantmentRow(data, scale, i - startIdx);
                    }
                }

                GUILayout.EndVertical(); // Fin du box de la liste standard (L664)
            }

            GUILayout.EndScrollView(); // Fin du scroll principal (L438)

            // =========================================================================
            // BLOC FIXE EN BAS
            // =========================================================================
            GUILayout.Space(8);

            var selectedList = new List<EnchantmentData>();
            foreach (var g in queuedEnchantGuids)
            {
                var d = EnchantmentScanner.GetByGuid(g);
                if (d != null)
                {
                    selectedList.Add(d);
                }
            }

            // Calcul du coût total (Marginal Pricing prend en charge la liste complète)
            long totalCost = CraftingCalculator.GetMarginalCost(selectedItem, selectedList, null, CraftingSettings.Instance.CostMultiplier);
            int totalDays = CraftingCalculator.GetCraftingDays(totalCost, CraftingSettings.Instance.InstantCrafting);

            int currentLevelPoints = CraftingCalculator.CalculateDisplayedEnchantmentPoints(selectedItem);
            int maxLevel = CraftingSettings.Instance.MaxTotalBonus;
            int selectedPoints = selectedList.Sum(d => d.PointCost);

            GUILayout.BeginHorizontal();
            GUILayout.Label(string.Format(Helpers.GetString("ui_current_level", "Current level: {0}/{1}"), currentLevelPoints, maxLevel), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) }, GUILayout.ExpandWidth(false));
            GUILayout.FlexibleSpace();
            GUILayout.Label(string.Format(Helpers.GetString("ui_selection_total_summary", "Selection: +{0} \u2014 Total: {1} gp / ~{2} d"), selectedPoints, totalCost, totalDays), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) }, GUILayout.ExpandWidth(false));
            GUILayout.EndHorizontal();

            GUILayout.Space(6);

            GUILayout.BeginHorizontal();
            if (CButton(Helpers.GetString("ui_btn_validate_selection", "Confirm Selection"), GUILayout.Width(250 * scale), GUILayout.Height(40 * scale)))
            {
                string validationError = CraftingCalculator.ValidateSelectionBeforeStart(selectedItem, selectedList, totalCost);
                if (!string.IsNullOrEmpty(validationError))
                {
                    feedbackMessage = validationError;
                }
                else
                {
                    if (Game.Instance.Player.Money >= totalCost)
                    {
                        // On ne prélève plus l'or ici, car StartCraftingProject le fait pour chaque enchantement.
                        // Game.Instance.Player.Money -= totalCost; 

                        foreach (var d in selectedList)
                        {
                            long c = CraftingCalculator.GetEnchantmentCost(selectedItem, d, CraftingSettings.Instance.CostMultiplier);
                            int days = CraftingCalculator.GetCraftingDays(c, CraftingSettings.Instance.InstantCrafting);
                            CraftingActions.StartCraftingProject(selectedItem, d, (int)c, days);
                        }

                        try
                        {
                            string localizedLogBase = Helpers.GetString("log_project_started", "<color=#E2C675>[Workshop]</color> <b>{0}</b> has been sent to the forge for <b>{1} gp</b>.");
                            string logText = string.Format(localizedLogBase, selectedItem.Name, totalCost);
                            Kingmaker.PubSubSystem.EventBus.RaiseEvent<Kingmaker.PubSubSystem.ILogMessageUIHandler>(
                                h => h.HandleLogMessage(logText)
                            );
                        }
                        catch (Exception ex)
                        {
                            Main.ModEntry.Logger.Error($"[ATELIER] Impossible d'écrire dans le log de combat : {ex.Message}");
                        }

                        queuedEnchantGuids.Clear();
                        selectedItem = null;

                        string fbBase = Helpers.GetString("ui_feedback_projects_started", "Projects started: {0} enchantment(s).");
                        feedbackMessage = string.Format(fbBase, selectedList.Count);
                        filtersDirty = true;
                    }
                    else
                    {
                        feedbackMessage = Helpers.GetString("ui_feedback_no_funds", "Unexpected error: insufficient funds at the time of payment.");
                    }
                }
            }

            if (CButton(Helpers.GetString("ui_btn_cancel_selection", "Cancel Selection"), GUILayout.Width(250 * scale), GUILayout.Height(40 * scale)))
            {
                queuedEnchantGuids.Clear();
            }
            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
        }

        private void DrawAbadarWarningGUI(float scale)
        {
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label(Helpers.GetString("ui_abadar_warning_title", "<b><color=red>WARNING: CHEATS & EXPERIMENTAL OPTIONS</color></b>"), new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_LARGE * scale), alignment = TextAnchor.MiddleCenter });
            GUILayout.Space(20);
            GUILayout.Label(Helpers.GetString("ui_abadar_warning", "Abadar is watching you..."), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale), alignment = TextAnchor.MiddleCenter });
            GUILayout.Space(40);

            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (CButton(Helpers.GetString("ui_btn_yes_proceed", "Yes, Proceed"), GUILayout.Width(200 * scale), GUILayout.Height(50 * scale)))
            {
                CraftingSettings.Instance.HasOpenedCheats = true;
                CraftingSettings.Instance.Save(Main.ModEntry);
                showAbadarWarning = false;
                ShowSettings = true;
            }
            GUILayout.Space(20);
            if (CButton(Helpers.GetString("ui_btn_no_cancel", "No, Go Back"), GUILayout.Width(200 * scale), GUILayout.Height(50 * scale)))
            {
                showAbadarWarning = false;
                ShowSettings = false;
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
        }

        private void DrawIconBrowserGUI(float scale)
        {
            float windowWidth = ResolvedWidth * scale;
            float contentWidth = windowWidth - (120f * scale);
            GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = (int)(FONT_LARGE * scale),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            GUILayout.Label(Helpers.GetString("ui_icon_browser_title", "Select a new icon"), titleStyle);
            GUILayout.Space(20 * scale);

            var itemType = selectedItem.Blueprint.ItemType;
            if (!ItemScanner.IconCache.TryGetValue(itemType, out var icons) || icons.Count == 0)
            {
                GUILayout.Label(Helpers.GetString("ui_icon_browser_empty", "No icons found for this item type."), new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter });
                return;
            }

            iconScrollPos = GUILayout.BeginScrollView(iconScrollPos, false, true, GUILayout.ExpandHeight(true));

            int cols = (int)Mathf.Max(1, contentWidth / (120f * scale));
            int currentCol = 0;
            float iconSize = 80 * scale;

            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace(); // Centrage de la grille
            foreach (var bp in icons)
            {
                GUILayout.BeginVertical(GUI.skin.box, GUILayout.Width(iconSize + 20 * scale), GUILayout.Height(iconSize + 50 * scale));

                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                DrawSprite(bp.Icon, iconSize);
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                GUILayout.Space(5 * scale);

                if (CButton(Helpers.GetString("ui_btn_select", "Select"), GUILayout.Width(iconSize + 10 * scale), GUILayout.Height(30 * scale)))
                {
                    ItemRenamer.ChangeIcon(selectedItem, bp.AssetGuid.ToString());
                    feedbackMessage = Helpers.GetString("ui_feedback_icon_changed", "Icon changed successfully.");
                    showIconBrowser = false;
                }

                GUILayout.EndVertical();

                currentCol++;
                if (currentCol >= cols)
                {
                    GUILayout.FlexibleSpace();
                    GUILayout.EndHorizontal();
                    GUILayout.Space(10 * scale);
                    GUILayout.BeginHorizontal();
                    GUILayout.FlexibleSpace();
                    currentCol = 0;
                }
                else
                {
                    GUILayout.Space(10 * scale);
                }
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.EndScrollView();
        }

        void DrawSettingsGUI(float scale)
        {
            float prevCostMult = CraftingSettings.Instance.CostMultiplier;
            bool prevInstant = CraftingSettings.Instance.InstantCrafting;
            bool prevEnforce = CraftingSettings.Instance.EnforcePointsLimit;
            int prevMaxEnh = CraftingSettings.Instance.MaxEnhancementBonus;
            int prevMaxTotal = CraftingSettings.Instance.MaxTotalBonus;
            bool prevRequirePlus = CraftingSettings.Instance.RequirePlusOneFirst;
            bool prevSlotPenalty = CraftingSettings.Instance.ApplySlotPenalty;
            bool prevEnableEpic = CraftingSettings.Instance.EnableEpicCosts;
            float prevEpicMult = CraftingSettings.Instance.EpicCostMultiplier;
            SourceFilter prevSourceFilter = CraftingSettings.Instance.CurrentSourceFilter;
            bool prevPotionRestr = CraftingSettings.Instance.ApplyPotionRestrictions;
            bool prevScrollRestr = CraftingSettings.Instance.ApplyScrollRestrictions;
            bool prevWandRestr = CraftingSettings.Instance.ApplyWandRestrictions;

            Color oldBG = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.4f, 0.4f, 0.4f, 1.0f); // Sous-menu plus clair
            GUILayout.BeginVertical(GUI.skin.box);
            GUI.backgroundColor = oldBG;
            GUILayout.Label(Helpers.GetString("ui_settings_title", "Workshop Settings"), new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, fontSize = (int)(FONT_LARGE * scale) });

            GUILayout.Space(10);

            settingsScrollPos = GUILayout.BeginScrollView(settingsScrollPos, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            GUIStyle settingsLabelStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) };

            GUILayout.BeginHorizontal();
            GUILayout.Label(Helpers.GetString("ui_settings_cost_mult", " Cost Multiplier: ") + CraftingSettings.Instance.CostMultiplier.ToString("F1"), settingsLabelStyle, GUILayout.Width(200 * scale));
            CraftingSettings.Instance.CostMultiplier = (float)Math.Round(GUILayout.HorizontalSlider(CraftingSettings.Instance.CostMultiplier, 0f, 5f, GUILayout.Width(150 * scale)), 1);
            GUILayout.EndHorizontal();

            bool previousInstantCrafting = CraftingSettings.Instance.InstantCrafting;
            CraftingSettings.Instance.InstantCrafting = CToggle(CraftingSettings.Instance.InstantCrafting, Helpers.GetString("ui_settings_instant_craft", "Instant Crafting"));

            GUILayout.Space(5);
            CraftingSettings.Instance.ApplyPotionRestrictions = CToggle(CraftingSettings.Instance.ApplyPotionRestrictions, Helpers.GetString("ui_settings_potion_restrictions", " Apply TTRPG restrictions on potions"));
            GUILayout.Space(5);
            CraftingSettings.Instance.ApplyScrollRestrictions = CToggle(CraftingSettings.Instance.ApplyScrollRestrictions, Helpers.GetString("ui_settings_scroll_restrictions", " Apply TTRPG restrictions on scrolls"));
            GUILayout.Space(5);
            CraftingSettings.Instance.ApplyWandRestrictions = CToggle(CraftingSettings.Instance.ApplyWandRestrictions, Helpers.GetString("ui_settings_wand_restrictions", " Apply TTRPG restrictions on wands"));
            GUILayout.Space(5);

            if (CraftingSettings.Instance.InstantCrafting && !previousInstantCrafting)
            {
                try
                {
                    var workshop = Game.Instance.Player.MainCharacter.Value.Get<UnitPartWilcerWorkshop>();
                    if (workshop != null && workshop.ActiveProjects.Count > 0)
                    {
                        workshop.CheckAndFinishProjects();
                        feedbackMessage = Helpers.GetString("ui_feedback_all_forges_done", "All active forging projects have been completed instantly!");
                    }
                }
                catch (Exception ex) { Main.ModEntry.Logger.Error($"[UI-DEBUG] CRASH : {ex.Message}"); }
            }

            GUILayout.Space(10);

            bool oldEnforce = CraftingSettings.Instance.EnforcePointsLimit;
            CraftingSettings.Instance.EnforcePointsLimit = CToggle(CraftingSettings.Instance.EnforcePointsLimit, Helpers.GetString("ui_settings_enforce_limit", " Enforce Bonus Limits (Pathfinder)"));
            if (oldEnforce != CraftingSettings.Instance.EnforcePointsLimit)
            {
                filtersDirty = true;
                if (!CraftingSettings.Instance.EnforcePointsLimit)
                {
                    CraftingSettings.Instance.RequirePlusOneFirst = false;
                    CraftingSettings.Instance.ApplySlotPenalty = false;
                    CraftingSettings.Instance.EnableEpicCosts = false;
                }
            }

            if (CraftingSettings.Instance.EnforcePointsLimit)
            {
                GUILayout.Space(5);
                bool oldReq = CraftingSettings.Instance.RequirePlusOneFirst;
                CraftingSettings.Instance.RequirePlusOneFirst = CToggle(CraftingSettings.Instance.RequirePlusOneFirst, Helpers.GetString("ui_settings_require_plus_one", " Prerequisite: At least +1 Enhancement"));
                if (oldReq != CraftingSettings.Instance.RequirePlusOneFirst) filtersDirty = true;

                GUILayout.Space(5);
                CraftingSettings.Instance.ApplySlotPenalty = CToggle(CraftingSettings.Instance.ApplySlotPenalty, Helpers.GetString("ui_settings_slot_penalty", " Apply Slot Penalty (x1.5)"));

                GUILayout.Space(5);
                bool oldEpic = CraftingSettings.Instance.EnableEpicCosts;
                CraftingSettings.Instance.EnableEpicCosts = CToggle(CraftingSettings.Instance.EnableEpicCosts, Helpers.GetString("ui_settings_enable_epic", " Enable Epic Multiplier"));
                if (oldEpic != CraftingSettings.Instance.EnableEpicCosts) filtersDirty = true;

                if (CraftingSettings.Instance.EnableEpicCosts)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Space(20 * scale);
                    float oldMult = CraftingSettings.Instance.EpicCostMultiplier;
                    GUILayout.Label(string.Format(Helpers.GetString("ui_settings_epic_multiplier", " Epic Multiplier: x{0:F1}"), CraftingSettings.Instance.EpicCostMultiplier), settingsLabelStyle, GUILayout.Width(200 * scale));
                    CraftingSettings.Instance.EpicCostMultiplier = (float)Math.Round(GUILayout.HorizontalSlider(CraftingSettings.Instance.EpicCostMultiplier, 1f, 10f, GUILayout.Width(150 * scale)) * 2) / 2f;
                    if (oldMult != CraftingSettings.Instance.EpicCostMultiplier) filtersDirty = true;
                    GUILayout.EndHorizontal();
                }

                GUILayout.Space(8); // Un peu plus d'espace avant les sliders
                GUILayout.BeginHorizontal();
                int oldMaxEnh = CraftingSettings.Instance.MaxEnhancementBonus;
                GUILayout.Label(string.Format(Helpers.GetString("ui_settings_max_enhancement", " Max Enhancement: +{0}"), CraftingSettings.Instance.MaxEnhancementBonus), settingsLabelStyle, GUILayout.Width(150 * scale));
                if (CButton("-", GUILayout.Width(45 * scale))) CraftingSettings.Instance.MaxEnhancementBonus--;
                CraftingSettings.Instance.MaxEnhancementBonus = (int)GUILayout.HorizontalSlider(CraftingSettings.Instance.MaxEnhancementBonus, 1, 20, GUILayout.Width(90 * scale));
                if (CButton("+", GUILayout.Width(45 * scale))) CraftingSettings.Instance.MaxEnhancementBonus++;
                if (oldMaxEnh != CraftingSettings.Instance.MaxEnhancementBonus) filtersDirty = true;
                GUILayout.EndHorizontal();

                GUILayout.Space(5);
                GUILayout.BeginHorizontal();
                int oldMaxTotal = CraftingSettings.Instance.MaxTotalBonus;
                GUILayout.Label(string.Format(Helpers.GetString("ui_settings_max_total", " Max Total: +{0}"), CraftingSettings.Instance.MaxTotalBonus), settingsLabelStyle, GUILayout.Width(150 * scale));
                if (CButton("-", GUILayout.Width(45 * scale))) CraftingSettings.Instance.MaxTotalBonus--;
                CraftingSettings.Instance.MaxTotalBonus = (int)GUILayout.HorizontalSlider(CraftingSettings.Instance.MaxTotalBonus, 1, 50, GUILayout.Width(90 * scale));
                if (CButton("+", GUILayout.Width(45 * scale))) CraftingSettings.Instance.MaxTotalBonus++;
                if (oldMaxTotal != CraftingSettings.Instance.MaxTotalBonus) filtersDirty = true;
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(10);
            GUILayout.Label(Helpers.GetString("ui_settings_source_display", "Source display:"), settingsLabelStyle);
            GUILayout.BeginHorizontal();
            int sliderVal = (int)CraftingSettings.Instance.CurrentSourceFilter;
            if (CButton("<", GUILayout.Width(45 * scale))) sliderVal--;
            sliderVal = Mathf.RoundToInt(GUILayout.HorizontalSlider(sliderVal, 0, 4, GUILayout.Width(240 * scale)));
            if (CButton(">", GUILayout.Width(45 * scale))) sliderVal++;
            sliderVal = Mathf.Clamp(sliderVal, 0, 4);
            CraftingSettings.Instance.CurrentSourceFilter = (SourceFilter)sliderVal;
            if (prevSourceFilter != (SourceFilter)sliderVal && currentPageType == CraftingPage.CreateQuiver &&
                !quiverShowSpells && quiverRecipeId != null &&
                QuiverCrafting.GetRecipes().Any(r => r.Id == quiverRecipeId && !IsSourceAllowed(r.Source)))
            {
                quiverRecipeId = null;
                quiverListScrollPosition = Vector2.zero;
            }
            GUILayout.Space(20 * scale);

            string sourceLabel = "";
            switch (CraftingSettings.Instance.CurrentSourceFilter)
            {
                case SourceFilter.TTRPG: sourceLabel = Helpers.GetString("ui_settings_source_ttrpg", "TTRPG (TTRPG Enchantments only)"); break;
                case SourceFilter.Owlcat: sourceLabel = Helpers.GetString("ui_settings_source_owlcat", "Owlcat (TTRPG + Owlcat)"); break;
                case SourceFilter.OwlcatPlus: sourceLabel = Helpers.GetString("ui_settings_source_owlcatplus", "Owlcat+ (TTRPG + Owlcat + Owlcat+)"); break;
                case SourceFilter.Mods: sourceLabel = Helpers.GetString("ui_settings_source_mods", "Mod (All non-base game Enchantments)"); break;
                case SourceFilter.All: sourceLabel = Helpers.GetString("ui_settings_source_all_desc", "Show all"); break;
            }
            GUILayout.Label(sourceLabel, new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Italic, fontSize = (int)(FONT_NORMAL * scale) });
            GUILayout.EndHorizontal();

            GUILayout.Space(20);

            GUILayout.Label(Helpers.GetString("ui_settings_diagnostic", "Diagnostic Tools:"), settingsLabelStyle);
            GUILayout.Label(EnchantmentScanner.LastSyncMessage, settingsLabelStyle);
            GUILayout.Label(string.Format(Helpers.GetString("ui_settings_models_loaded", "Custom Models Loaded: {0}"), CustomEnchantmentsBuilder.AllModels?.Count ?? 0), settingsLabelStyle);
            if (CButton(Helpers.GetString("ui_settings_force_sync", "Force Synchronization (Full Scan)"), GUILayout.Height(35 * scale)))
            {
                EnchantmentScanner.ForceSync();
            }

            GUILayout.EndScrollView();

            GUILayout.EndVertical();

            if (prevCostMult != CraftingSettings.Instance.CostMultiplier || prevInstant != CraftingSettings.Instance.InstantCrafting || prevEnforce != CraftingSettings.Instance.EnforcePointsLimit
                || prevMaxEnh != CraftingSettings.Instance.MaxEnhancementBonus || prevMaxTotal != CraftingSettings.Instance.MaxTotalBonus || prevRequirePlus != CraftingSettings.Instance.RequirePlusOneFirst
                || prevSlotPenalty != CraftingSettings.Instance.ApplySlotPenalty || prevEnableEpic != CraftingSettings.Instance.EnableEpicCosts
                || prevEpicMult != CraftingSettings.Instance.EpicCostMultiplier
                || prevSourceFilter != CraftingSettings.Instance.CurrentSourceFilter
                || prevPotionRestr != CraftingSettings.Instance.ApplyPotionRestrictions
                || prevScrollRestr != CraftingSettings.Instance.ApplyScrollRestrictions
                || prevWandRestr != CraftingSettings.Instance.ApplyWandRestrictions)
            {
                CraftingSettings.Instance.Save(Main.ModEntry);
                filtersDirty = true;
            }
        }

        private void RebuildFilteredList()
        {
            if (selectedItem == null)
            {
                cachedFilteredEnchantments.Clear();
                return;
            }

            List<EnchantmentData> rawAvailable;
            lock (EnchantmentScanner.MasterList)
            {
                rawAvailable = EnchantmentScanner.MasterList.ToList();
            }

            // 1. Filtrage par Type
            var typeFiltered = rawAvailable.Where(d => activeTypes.Contains(d.Type) || queuedEnchantGuids.Contains(d.Guid)).ToList();

            // 2. Préparation des helpers de filtrage
            bool isWeaponOrArmor = selectedItem.Blueprint is BlueprintItemWeapon || selectedItem.Blueprint is BlueprintItemArmor;
            var currentSelectedList = queuedEnchantGuids.Select(g => EnchantmentScanner.GetByGuid(g)).Where(d => d != null).ToList();
            bool isReadyForSpecial = CraftingCalculator.IsItemReadyForSpecialEnchants(selectedItem, currentSelectedList);
            var presentGuids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var presentNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var e in selectedItem.Enchantments)
            {
                if (e.IsTemporary || e.Blueprint == null) continue;
                presentGuids.Add(e.Blueprint.AssetGuid.ToString());
                presentNames.Add(e.Blueprint.name);
            }

            var result = new List<EnchantmentData>();

            foreach (var data in typeFiltered)
            {
                bool isQueued = queuedEnchantGuids.Contains(data.Guid);
                var bp = data.Blueprint;
                if (bp == null) continue;

                // --- FILTRE DES ENCHANTEMENTS CUSTOM (Exclusion de la liste classique) ---
                if (CustomEnchantmentsBuilder.InjectedGuids.Contains(bp.AssetGuid)) continue;

                // --- FILTRE D'ENCHANTEMENTS DÉJÀ PRÉSENTS ---
                // On compare le GUID (normalisé via le Blueprint) ET le nom interne
                if (!isQueued && (presentGuids.Contains(bp.AssetGuid.ToString()) || presentNames.Contains(bp.name))) continue;

                // --- FILTRE DES CATÉGORIES ---
                if (!isQueued && activeCategories.Count > 0)
                {
                    var cleanCats = data.Categories != null ? data.Categories.Where(c => !string.Equals(c, "Discovered", StringComparison.OrdinalIgnoreCase)).ToList() : new List<string>();
                    if (cleanCats.Count == 0) cleanCats.Add(Helpers.GetString("ui_cat_untyped", "Untyped"));

                    bool matchAll = true;
                    foreach (var activeCat in activeCategories)
                    {
                        if (!cleanCats.Contains(activeCat, StringComparer.OrdinalIgnoreCase))
                        {
                            matchAll = false;
                            break;
                        }
                    }
                    if (!matchAll) continue;
                }

                // --- FILTRE D'OBJET NORMAL (+1) ---
                if (CraftingSettings.Instance.RequirePlusOneFirst && isWeaponOrArmor && !isReadyForSpecial && !isQueued)
                {
                    if (!CraftingCalculator.IsEnchantmentAllowedOnNormalItem(data)) continue;
                }

                // --- FILTRE RECHERCHE ---
                string displayName = DescriptionManager.GetDisplayName(bp, data);
                if (!string.IsNullOrEmpty(lastSearch) && !displayName.ToLower().Contains(lastSearch.ToLower())) continue;

                // --- FILTRE SOURCE ---
                if (!IsSourceAllowed(data.Source)) continue;

                result.Add(data);
            }

            // 3. Tri (Alphabétique uniquement pour garder une liste stable et éviter que les items ne sautent)
            cachedFilteredEnchantments = result
                .OrderBy(e => e.Name)
                .ToList();
        }

        // Règle de source commune aux deux listes d'enchantements (classique et personnalisés)
        private static bool IsSourceAllowed(string source)
        {
            var filter = CraftingSettings.Instance.CurrentSourceFilter;
            if (filter == SourceFilter.TTRPG && source != "TTRPG") return false;
            if (filter == SourceFilter.Owlcat && source != "TTRPG" && source != "Owlcat") return false;
            if (filter == SourceFilter.OwlcatPlus && source != "TTRPG" && source != "Owlcat" && source != "Owlcat+") return false;
            if (filter == SourceFilter.Mods && (source == "TTRPG" || source == "Owlcat" || source == "Owlcat+")) return false;
            return true;
        }

        private void Div(float scale)
        {
            GUILayout.Space(5 * scale);
            GUIStyle lineStyle = new GUIStyle(GUI.skin.box);
            lineStyle.border = new RectOffset(0, 0, 0, 0);
            lineStyle.margin = new RectOffset(0, 0, 0, 0);
            lineStyle.padding = new RectOffset(0, 0, 0, 0);
            GUILayout.Box("", lineStyle, GUILayout.Height(1 * scale), GUILayout.ExpandWidth(true));
            GUILayout.Space(5 * scale);
        }


        private void DrawDescriptionPopup(int windowID)
        {
            float scale = CraftingSettings.Instance.ScaleModifier;

            // Force l'opacité interne
            Color oldColor = GUI.color;
            GUI.color = new Color(0.3f, 0.3f, 0.3f, 1.0f);
            GUI.DrawTexture(new Rect(0, 0, 650f, 500f), Texture2D.whiteTexture);
            GUI.color = oldColor;

            GUILayout.BeginArea(new Rect(15, 15, 650f - 30, 500f - 30));
            GUILayout.BeginVertical();

            GUILayout.BeginHorizontal();
            GUILayout.Label(activeDescriptionTitle, new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, fontSize = (int)(FONT_LARGE * scale) });
            GUILayout.FlexibleSpace();
            if (CButton(Helpers.GetString("ui_btn_close_x", "X"), GUILayout.Width(45 * scale))) activeDescriptionPopup = "";
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            descriptionScrollPosition = GUILayout.BeginScrollView(descriptionScrollPosition, GUI.skin.box);
            GUILayout.Label(activeDescriptionPopup, new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true, fontSize = (int)(FONT_NORMAL * scale) });
            GUILayout.EndScrollView();

            GUILayout.Space(10);
            if (CButton(Helpers.GetString("ui_btn_ok", "OK"), GUILayout.Height(40 * scale))) activeDescriptionPopup = "";

            GUILayout.EndVertical();
            GUILayout.EndArea();
            GUI.DragWindow();
        }

        // ======================= CONTROLLER WRAPPERS =======================

        private void DrawSprite(Sprite sprite, float size)
        {
            if (sprite == null) return;
            try
            {
                Rect rect = GUILayoutUtility.GetRect(size, size, GUILayout.Width(size), GUILayout.Height(size));
                if (Event.current.type == EventType.Repaint)
                {
                    Texture2D tex = sprite.texture;
                    if (tex == null) return;

                    // Utilisation des UVs du Sprite (plus fiable que textureRect pour les textures compressées)
                    Vector2[] uvs = sprite.uv;
                    // uvs[0] = BL, uvs[1] = TL, uvs[2] = TR, uvs[3] = BR (ordre habituel Unity)
                    // On calcule la bounding box des UVs
                    float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
                    foreach (var v in uvs)
                    {
                        if (v.x < minX) minX = v.x;
                        if (v.y < minY) minY = v.y;
                        if (v.x > maxX) maxX = v.x;
                        if (v.y > maxY) maxY = v.y;
                    }
                    Rect uvRect = new Rect(minX, minY, maxX - minX, maxY - minY);

                    GUI.DrawTextureWithTexCoords(rect, tex, uvRect);
                }
            }
            catch (Exception e)
            {
                Main.ModEntry.Logger.Error($"[UI] Erreur DrawSprite: {e.Message}");
            }
        }

        private bool CButton(string text, params GUILayoutOption[] options)
        {
            float scale = CraftingSettings.Instance.ScaleModifier;
            GUIStyle style = new GUIStyle(GUI.skin.button) { fontSize = (int)(FONT_NORMAL * scale) };
            return CButtonStyled(new GUIContent(text), style, options);
        }
        private bool CButtonStyled(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
        {
            return CButtonStyled(content, style, true, options);
        }

        private bool CButtonStyled(GUIContent content, GUIStyle style, bool fitText, params GUILayoutOption[] options)
        {
            int index = processIndex++;
            bool isFocused = (index == currentFocusIndex);
            Color oldColor = GUI.color;
            if (isFocused) GUI.color = Color.yellow;

            float scale = CraftingSettings.Instance.ScaleModifier;
            GUIStyle activeStyle = style != null ? new GUIStyle(style) : new GUIStyle(GUI.skin.button);

            // Scale padding to match scale modifier
            activeStyle.padding = new RectOffset(
                (int)Math.Max(1, activeStyle.padding.left * scale),
                (int)Math.Max(1, activeStyle.padding.right * scale),
                (int)Math.Max(1, activeStyle.padding.top * scale),
                (int)Math.Max(1, activeStyle.padding.bottom * scale)
            );

            // Calculate min width required to fit text at current scale
            float reqWidth = 0f;
            if (fitText && content != null)
            {
                reqWidth = activeStyle.CalcSize(content).x + 4f * scale;
            }

            List<GUILayoutOption> finalOptions = new List<GUILayoutOption>();
            if (options != null) finalOptions.AddRange(options);
            if (reqWidth > 0f) finalOptions.Add(GUILayout.MinWidth(reqWidth));

            bool clicked = GUILayout.Button(content, activeStyle, finalOptions.ToArray());

            if (isFocused && Event.current.type == EventType.Repaint) focusedRect = GUILayoutUtility.GetLastRect();

            GUI.color = oldColor;

            if (isFocused && inputSubmitDown)
            {
                clicked = true;
                inputSubmitDown = false;
            }
            return clicked;
        }

        private bool CToggle(bool value, string text, params GUILayoutOption[] options)
        {
            float scale = CraftingSettings.Instance.ScaleModifier;
            GUIStyle style = new GUIStyle(GUI.skin.label)
            {
                fontSize = (int)(FONT_NORMAL * scale),
                alignment = TextAnchor.MiddleLeft
            };
            return CToggleStyled(value, text, style, options);
        }
        private bool CToggleStyled(bool value, string text, GUIStyle style, params GUILayoutOption[] options)
        {
            int index = processIndex++;
            bool isFocused = (index == currentFocusIndex);
            float scale = CraftingSettings.Instance.ScaleModifier;
            float boxSize = 18f * scale;

            GUILayout.BeginHorizontal(options);

            // -- CASE À COCHER --
            GUIStyle boxStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = (int)(FONT_LARGE * scale),
                padding = new RectOffset(0, 0, 0, 0),
                alignment = TextAnchor.MiddleCenter
            };

            Color oldColor = GUI.color;
            if (isFocused) GUI.color = Color.yellow;

            bool newValue = value;
            if (GUILayout.Button(value ? "✔" : "", boxStyle, GUILayout.Width(boxSize), GUILayout.Height(boxSize)))
            {
                newValue = !value;
            }

            GUILayout.Space(8 * scale);

            // -- TEXTE --
            GUIStyle textStyle = new GUIStyle(style ?? GUI.skin.label);
            textStyle.wordWrap = false;
            if (isFocused) textStyle.normal.textColor = Color.yellow;

            if (GUILayout.Button(text, textStyle, GUILayout.Height(boxSize)))
            {
                newValue = !value;
            }

            if (isFocused && Event.current.type == EventType.Repaint) focusedRect = GUILayoutUtility.GetLastRect();

            if (isFocused && inputSubmitDown)
            {
                newValue = !value;
                inputSubmitDown = false;
            }

            GUI.color = oldColor;
            GUILayout.EndHorizontal();

            return newValue;
        }

        private string CTextField(string text, params GUILayoutOption[] options)
        {
            float scale = CraftingSettings.Instance.ScaleModifier;
            GUIStyle style = new GUIStyle(GUI.skin.textField) { fontSize = (int)(FONT_NORMAL * scale) };
            return CTextFieldStyled(text, style, options);
        }
        private string CTextFieldStyled(string text, GUIStyle style, params GUILayoutOption[] options)
        {
            int index = processIndex++;
            bool isFocused = (index == currentFocusIndex);
            Color oldColor = GUI.color;
            if (isFocused) GUI.color = Color.yellow;

            string ctrlName = "CTF_" + index;
            GUI.SetNextControlName(ctrlName);

            string newText;
            if (style != null) newText = GUILayout.TextField(text, style, options);
            else newText = GUILayout.TextField(text, options);

            if (isFocused && Event.current.type == EventType.Repaint)
            {
                focusedRect = GUILayoutUtility.GetLastRect();
                GUI.FocusControl(ctrlName);
            }

            GUI.color = oldColor;
            return newText;
        }

        private static void ToggleHUD(bool visible)
        {
            try
            {
                // Méthode propre via le moteur du jeu : masquer le StaticCanvas entier
                // Cela cache le HUD, le Log, les fenêtres de service, etc.
                if (StaticCanvas.Instance != null && StaticCanvas.Instance.CanvasGroup != null)
                {
                    StaticCanvas.Instance.CanvasGroup.alpha = visible ? 1f : 0f;
                    StaticCanvas.Instance.CanvasGroup.blocksRaycasts = visible;
                }

                // Masquage du DynamicCanvas (bulles de texte, noms au-dessus des persos)
                var dynamicCanvas = GameObject.Find("DynamicCanvas");
                if (dynamicCanvas != null)
                {
                    var cg = dynamicCanvas.GetComponent<CanvasGroup>();
                    if (cg != null)
                    {
                        cg.alpha = visible ? 1f : 0f;
                        cg.blocksRaycasts = visible;
                    }
                    else
                    {
                        // Fallback si pas de CanvasGroup
                        dynamicCanvas.SetActive(visible);
                    }
                }
            }
            catch (Exception ex)
            {
                Main.ModEntry.Logger.Error($"[ATELIER] Failed to toggle cinematic UI: {ex.Message}");
            }
        }

        private void DrawTypeFilters(float scale)
        {
            GUILayout.BeginHorizontal();
            bool isWep = CToggle(activeTypes.Contains("Weapon"), Helpers.GetString("ui_filter_weapons", " Weapons"), GUILayout.Width(150 * scale));
            bool isArm = CToggle(activeTypes.Contains("Armor"), Helpers.GetString("ui_filter_armors", " Armors"), GUILayout.Width(150 * scale));
            bool isOth = CToggle(activeTypes.Contains("Other"), Helpers.GetString("ui_filter_others", " Others"), GUILayout.Width(150 * scale));

            if (isWep) activeTypes.Add("Weapon"); else activeTypes.Remove("Weapon");
            if (isArm) activeTypes.Add("Armor"); else activeTypes.Remove("Armor");
            if (isOth) activeTypes.Add("Other"); else activeTypes.Remove("Other");
            GUILayout.EndHorizontal();
        }

        private void DrawBorder(Rect rect, float thickness, Color color)
        {
            float scale = CraftingSettings.Instance.ScalePercent / 100f;
            if (scale <= 0.05f) scale = 1f;
            float actualThickness = thickness / scale;
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, actualThickness), Texture2D.whiteTexture); // Haut
            GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - actualThickness, rect.width, actualThickness), Texture2D.whiteTexture); // Bas
            GUI.DrawTexture(new Rect(rect.x, rect.y, actualThickness, rect.height), Texture2D.whiteTexture); // Gauche
            GUI.DrawTexture(new Rect(rect.x + rect.width - actualThickness, rect.y, actualThickness, rect.height), Texture2D.whiteTexture); // Droite
            GUI.color = old;
        }

        private Dictionary<string, double> GetEvaluationVariables(CustomEnchantmentData model)
        {
            var variables = new Dictionary<string, double>();

            // 1. Add all parameter values currently set
            foreach (var kvp in dynamicParamValues)
            {
                variables[kvp.Key] = kvp.Value;
            }

            // 2. Look for a parameter of Type == "Spell" to extract spell context
            if (model != null && model.DynamicParams != null)
            {
                var spellParam = model.DynamicParams.FirstOrDefault(p => p.Type == "Spell");
                if (spellParam != null && dynamicParamValues.TryGetValue(spellParam.Name, out int spellHashVal) && spellHashVal != 0)
                {
                    uint hash = (uint)spellHashVal;
                    if (SpellScanner.HashToGuid.TryGetValue(hash, out string sg))
                    {
                        if (SpellScanner.AvailableSpells.TryGetValue(sg, out var sd))
                        {
                            variables["SpellLevel"] = sd.MinLevel;
                            variables["SpellMinCasterLevel"] = sd.MinCasterLevelSafe;
                        }
                    }
                }
            }

            return variables;
        }

        void DrawCustomEnchantmentGUI_Content(float scale)
        {
            GUILayout.BeginVertical();
            // --- RAPPEL DES SÉLECTIONS CUSTOM ---
            var queuedCustoms = queuedEnchantGuids.Where(g => g.Replace("-", "").ToUpper().StartsWith(DynamicGuidHelper.Signature)).ToList();
            if (queuedCustoms.Count > 0)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label(Helpers.GetString("ui_custom_queued_title", "Custom Selection in queue:"), new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, fontSize = (int)(FONT_NORMAL * scale) });
                int customIdx = 0;
                foreach (var g in queuedCustoms)
                {
                    customIdx++;
                    string displayName = Helpers.GetString("ui_custom_enchantment_placeholder", "Custom Enchantment");
                    EnchantmentData data = EnchantmentScanner.GetByGuid(g);
                    BlueprintScriptableObject bp = null;

                    if (data != null)
                    {
                        displayName = data.Name;
                        bp = data.Blueprint;
                    }
                    else
                    {
                        bp = CustomEnchantmentsBuilder.GetOrBuildDynamicBlueprint(g);
                        if (bp != null) displayName = bp.name;
                    }

                    GUILayout.BeginHorizontal(GUI.skin.box);

                    // Nom et métadonnées
                    string metadata = "";
                    if (data != null)
                    {
                        metadata = $" <color=#E2C675>[+{data.PointString}]</color>";
                        if (data.IsEpic) metadata += Helpers.GetString("ui_epic_tag", " <color=#FF4500>(Epic)</color>");
                    }

                    GUILayout.Label(" • " + displayName + metadata, new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale), richText = true, wordWrap = false }, GUILayout.ExpandWidth(true));

                    // Bouton Description
                    if (bp != null)
                    {
                        DescriptionSource descSource = DescriptionSource.None;
                        string desc = DescriptionManager.GetLocalizedDescription(bp, data, out descSource);

                        string color;
                        if (!string.IsNullOrEmpty(desc) && descSource == DescriptionSource.Official)
                        {
                            color = "#3498db"; // Bleu (Official)
                        }
                        else if (!string.IsNullOrEmpty(desc) && descSource == DescriptionSource.Generated)
                        {
                            color = "#f1c40f"; // Jaune (Généré)
                        }
                        else
                        {
                            color = "#e74c3c"; // Rouge (Fallback / TODO)
                            if (string.IsNullOrEmpty(desc)) desc = Helpers.GetString("ui_desc_needed", "TODO: Description needed for this enchantment.");
                        }

                        GUIContent infoContent = new GUIContent($"<color={color}>{Helpers.GetString("ui_btn_description", "Description")}</color>");
                        GUIStyle infoStyle = new GUIStyle(GUI.skin.button)
                        {
                            richText = true,
                            fontStyle = FontStyle.Bold,
                            fontSize = (int)(FONT_TINY * scale),
                            alignment = TextAnchor.MiddleCenter,
                            padding = new RectOffset(2, 2, 0, 0)
                        };

                        if (CButtonStyled(infoContent, infoStyle, GUILayout.Width(100 * scale), GUILayout.Height(20 * scale)))
                        {
                            activeDescriptionTitle = displayName;
                            activeDescriptionPopup = desc;
                        }
                    }

                    // -- AFFICHAGE DES SLOTS (AFFINITY) --
                    string expectedSlotsText = FormatSlotsText(data?.Slots, data?.Type);
                    GUILayout.Label($"<color=#2ecc71>[{expectedSlotsText}]</color>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_TINY * scale), alignment = TextAnchor.MiddleCenter, wordWrap = false }, GUILayout.Width(120 * scale));

                    if (CButton(Helpers.GetString("ui_btn_remove", "Remove"), GUILayout.Width(80 * scale), GUILayout.Height(25 * scale)))
                    {
                        queuedEnchantGuids.Remove(g);
                        filtersDirty = true;
                    }
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndVertical();
                GUILayout.Space(10);
            }

            if (selectedModel == null)
            {
                // --- MODE LISTE DES MODÈLES ---
                DrawTypeFilters(scale);
                GUILayout.Space(5);

                var models = CustomEnchantmentsBuilder.AllModels.Where(m => !m.Hidden && IsSourceAllowed(m.Source)).ToList();

                // Filtrage par type (basé sur les slots d'affinité)
                if (activeTypes.Count > 0)
                {
                    models = models.Where(m =>
                    {
                        bool isWeapon = m.Slots != null && m.Slots.Any(s => string.Equals(s, "Weapon", StringComparison.OrdinalIgnoreCase));
                        bool isArmor = m.Slots != null && m.Slots.Any(s => string.Equals(s, "Armor", StringComparison.OrdinalIgnoreCase) || string.Equals(s, "Shield", StringComparison.OrdinalIgnoreCase));
                        bool isOther = (m.Slots == null || m.Slots.Count == 0) || m.Slots.Any(s =>
                            !string.Equals(s, "Weapon", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(s, "Armor", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(s, "Shield", StringComparison.OrdinalIgnoreCase));

                        if (activeTypes.Contains("Weapon") && isWeapon) return true;
                        if (activeTypes.Contains("Armor") && isArmor) return true;
                        if (activeTypes.Contains("Other") && isOther) return true;
                        return false;
                    }).ToList();
                }

                if (models.Count == 0)
                {
                    GUILayout.Label(Helpers.GetString("ui_no_custom_models", "No enchantment models found."), new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = (int)(FONT_NORMAL * scale) });
                }
                else
                {
                    int modelIdx = 0;
                    foreach (var model in models)
                    {
                        modelIdx++;
                        GUILayout.BeginHorizontal(GUI.skin.box);
                        GUILayout.Label(Helpers.GetLocalizedString(model.BaseName ?? model.NameCompleted), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale), wordWrap = false }, GUILayout.ExpandWidth(true));

                        // -- AFFICHAGE DES SLOTS (AFFINITY) --
                        string modelSlotsText = FormatSlotsText(model.Slots, model.Type);
                        GUILayout.Label($"<color=#2ecc71>[{modelSlotsText}]</color>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_TINY * scale), alignment = TextAnchor.MiddleCenter, wordWrap = false }, GUILayout.Width(120 * scale));

                        if (CButton(Helpers.GetString("ui_btn_configure", "Configure"), GUILayout.Width(100 * scale), GUILayout.Height(20 * scale)))
                        {
                            selectedModel = model;
                            dynamicParamValues.Clear();
                            var sortedParams = DynamicParam.SortParamsByDependency(model.DynamicParams);
                            foreach (var p in sortedParams)
                            {
                                var evalVars = GetEvaluationVariables(model);
                                int defVal = p.GetMin(evalVars);
                                // Sans défaut déclaré, GetDefaultValue rend le minimum : on laisse la place aux choix ci-dessous
                                object rawDefault = p.DefaultValue != null ? p.GetDefaultValue(evalVars) : null;
                                if (rawDefault != null)
                                {
                                    if (rawDefault is int rawInt)
                                    {
                                        defVal = rawInt;
                                    }
                                    else if (rawDefault is string defStr && p.Type == "Enum" && !string.IsNullOrEmpty(p.EnumTypeName))
                                    {
                                        try
                                        {
                                            var enumType = Type.GetType(p.EnumTypeName);
                                            if (enumType != null)
                                            {
                                                defVal = (int)Enum.Parse(enumType, defStr, true);
                                            }
                                        }
                                        catch
                                        {
                                            Main.ModEntry.Logger.Error($"[ATELIER] Failed to parse DefaultValue '{defStr}' as enum '{p.EnumTypeName}'");
                                        }
                                    }
                                }
                                else if (p.Type == "Spell")
                                {
                                    if (SpellScanner.AvailableSpells.Count > 0)
                                    {
                                        SpellData firstSpell = null;
                                        if (model.EnchantId == "013")
                                        {
                                            firstSpell = SpellScanner.AvailableSpells.Values
                                                .Where(s => s.MinLevel >= 1 && s.MinLevel <= 9 && IsBaseClassSpell(s) && !IsMythicSpell(s) && !IsDeceiverSpell(s))
                                                .OrderBy(s => s.MinLevel).ThenBy(s => s.Name)
                                                .FirstOrDefault();
                                        }
                                        else
                                        {
                                            firstSpell = SpellScanner.AvailableSpells.Values.OrderBy(s => s.MinLevel).ThenBy(s => s.Name).FirstOrDefault();
                                        }

                                        if (firstSpell != null)
                                        {
                                            int[] hash = CustomEnchantmentsBuilder.GetSpellHash(firstSpell.Guid);
                                            byte[] bytes = new byte[] { (byte)hash[0], (byte)hash[1], (byte)hash[2], (byte)hash[3] };
                                            defVal = (int)BitConverter.ToUInt32(bytes, 0);
                                        }
                                    }
                                }
                                else if (p.Type == "Enum")
                                {
                                    // Sélection intelligente du défaut : première valeur valide après filtrage
                                    try
                                    {
                                        var enumType = Type.GetType(p.EnumTypeName);
                                        if (enumType != null)
                                        {
                                            var allNames = Enum.GetNames(enumType);
                                            var allValues = Enum.GetValues(enumType);
                                            for (int i = 0; i < allNames.Length; i++)
                                            {
                                                string n = allNames[i];
                                                if (p.EnumOnly != null && p.EnumOnly.Count > 0 && !p.EnumOnly.Any(eo => eo.Equals(n, StringComparison.OrdinalIgnoreCase))) continue;
                                                if (p.EnumExclude != null && p.EnumExclude.Count > 0 && p.EnumExclude.Any(ee => ee.Equals(n, StringComparison.OrdinalIgnoreCase))) continue;

                                                defVal = (int)allValues.GetValue(i);
                                                break;
                                            }
                                        }
                                    }
                                    catch { }
                                }
                                dynamicParamValues[p.Name] = defVal;
                                filtersDirty = true;
                            }

                            if (model.EnchantId == "013")
                            {
                                int spellHashVal = dynamicParamValues.ContainsKey("Spell") ? dynamicParamValues["Spell"] : 0;
                                if (spellHashVal != 0)
                                {
                                    uint hash = (uint)spellHashVal;
                                    if (SpellScanner.HashToGuid.TryGetValue(hash, out string sg))
                                    {
                                        if (SpellScanner.AvailableSpells.TryGetValue(sg, out var sd))
                                        {
                                            dynamicParamValues["SpellLevel"] = sd.MinLevel;
                                            dynamicParamValues["CasterLevel"] = sd.MinCasterLevelSafe;
                                            dynamicParamValues["DC"] = 10 + sd.MinLevel + (sd.MinLevel / 2);
                                        }
                                    }
                                }
                            }
                        }
                        GUILayout.EndHorizontal();

                        if (Event.current.type == EventType.Repaint && modelIdx % 2 == 0)
                        {
                            Rect lastRect = GUILayoutUtility.GetLastRect();
                            Color oldC = GUI.color;
                            GUI.color = new Color(1f, 1f, 1f, 0.06f);
                            GUI.DrawTexture(lastRect, Texture2D.whiteTexture);
                            GUI.color = oldC;
                        }
                    }
                }
            }
            else
            {
                // --- MODE CONFIGURATION ---
                GUILayout.BeginHorizontal();
                if (CButton(Helpers.GetString("ui_btn_back", "Back"), GUILayout.Width(100 * scale), GUILayout.Height(30 * scale)))
                {
                    if (currentPageType == CraftingPage.CreateMetamagicRod) currentPageType = CraftingPage.MainMenu;
                    selectedModel = null;
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
                // Après « Back », selectedModel est nul : on referme le groupe ouvert en tête de fonction et on s'arrête ici
                if (selectedModel == null) { GUILayout.EndVertical(); return; }

                GUILayout.Space(10 * scale);

                // En-tête stylisé
                GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_HUGE * scale), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                GUILayout.Label(string.Format(Helpers.GetString("ui_configuring_model", "Configuring: <color=#E2C675>{0}</color>"), Helpers.GetLocalizedString(selectedModel.BaseName ?? selectedModel.NameCompleted)), titleStyle);

                GUILayout.Space(20 * scale);

                string currentlyOpenParam = openDropdownParam;

                if (selectedModel.EnchantId == "007")
                {
                    // --- LAYOUT SPÉCIFIQUE SCEPTRES (2 COLONNES) ---
                    GUILayout.BeginHorizontal();

                    // COLONNE GAUCHE : Paramètres techniques
                    GUILayout.BeginVertical(GUI.skin.box, GUILayout.Width(450 * scale));
                    GUILayout.Label($"<b>{Helpers.GetString("ui_section_basics", "Basic Parameters")}</b>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_LARGE * scale) });
                    GUILayout.Space(10 * scale);

                    foreach (var p in selectedModel.DynamicParams)
                    {
                        if (p.Name.StartsWith("Metamagic")) continue;

                        GUILayout.BeginVertical();
                        string paramLabel = Helpers.GetString("ui_param_" + p.Name.ToLower().Replace(" ", "_"), p.Name);
                        GUILayout.Label($"<color=#CCCCCC>{paramLabel} :</color>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_LARGE * scale) });

                        if (p.Type == "Slider")
                        {
                            var evalVars = GetEvaluationVariables(selectedModel);
                            int minBound = p.GetMin(evalVars);
                            int maxBound = p.GetMax(evalVars);
                            int val = dynamicParamValues.ContainsKey(p.Name) ? dynamicParamValues[p.Name] : minBound;
                            if (val < minBound) val = minBound;
                            if (val > maxBound) val = maxBound;
                            dynamicParamValues[p.Name] = val;

                            GUILayout.BeginHorizontal();
                            int newVal = (int)GUILayout.HorizontalSlider(val, minBound, maxBound, GUILayout.ExpandWidth(true));
                            GUILayout.Space(10);
                            GUILayout.Label(val.ToString(), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_LARGE * scale), alignment = TextAnchor.MiddleRight }, GUILayout.Width(45 * scale));
                            GUILayout.EndHorizontal();

                            if (p.Step > 1) newVal = (newVal / p.Step) * p.Step;
                            dynamicParamValues[p.Name] = newVal;
                        }
                        else if (p.Type == "Enum")
                        {
                            DrawEnumSelector(p, scale, currentlyOpenParam);
                        }
                        GUILayout.EndVertical();
                        GUILayout.Space(10 * scale);
                    }

                    GUILayout.EndVertical();

                    GUILayout.Space(20 * scale);

                    // COLONNE DROITE : Métamagie
                    GUILayout.BeginVertical(GUI.skin.box);
                    GUILayout.Label($"<b>{Helpers.GetString("ui_section_metamagic", "Metamagic Configuration")}</b>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_LARGE * scale) });
                    GUILayout.Space(10 * scale);

                    metamagicScrollPos = GUILayout.BeginScrollView(metamagicScrollPos, GUILayout.ExpandHeight(true));
                    DrawDynamicMetamagicList(scale, currentlyOpenParam);
                    GUILayout.EndScrollView();

                    GUILayout.EndVertical();
                    GUILayout.EndHorizontal();
                }
                else
                {
                    // --- LAYOUT STANDARD (BOX CENTRALE) ---
                    GUILayout.BeginVertical(GUI.skin.box);
                    foreach (var p in selectedModel.DynamicParams)
                    {
                        if (p.Type == "Spell")
                        {
                            int currentHashVal = dynamicParamValues.ContainsKey(p.Name) ? dynamicParamValues[p.Name] : 0;
                            string selectedSpellName = Helpers.GetString("ui_select_spell_placeholder", "Select a spell...");
                            string selectedSpellGuid = null;
                            if (currentHashVal != 0)
                            {
                                uint hash = (uint)currentHashVal;
                                if (SpellScanner.HashToGuid.TryGetValue(hash, out string sg))
                                {
                                    selectedSpellGuid = sg;
                                    if (SpellScanner.AvailableSpells.TryGetValue(sg, out var sd))
                                    {
                                        selectedSpellName = sd.Name;
                                    }
                                }
                            }

                            GUILayout.BeginVertical(GUI.skin.box);
                            GUILayout.BeginHorizontal();
                            string labelText = Helpers.GetString("ui_param_" + p.Name.ToLower().Replace(" ", "_"), p.Name) + ": ";
                            GUILayout.Label($"<b>{labelText}</b>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_LARGE * scale) }, GUILayout.Width(200 * scale));
                            
                            GUIStyle spellBtnStyle = new GUIStyle(GUI.skin.button) { fontSize = (int)(FONT_LARGE * scale) };
                            if (CButtonStyled(new GUIContent(selectedSpellName), spellBtnStyle, GUILayout.ExpandWidth(true)))
                            {
                                openDropdownParam = (openDropdownParam == p.Name) ? null : p.Name;
                            }
                            GUILayout.EndHorizontal();

                            if (currentlyOpenParam == p.Name)
                            {
                                GUILayout.Space(5 * scale);
                                GUILayout.BeginHorizontal();
                                GUIStyle searchLabelStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale), alignment = TextAnchor.MiddleLeft };
                                GUILayout.Label("🔍 " + Helpers.GetString("ui_search", "Search:"), searchLabelStyle, GUILayout.Width(80 * scale), GUILayout.Height(25 * scale));
                                spellSelectorSearch = CTextField(spellSelectorSearch, GUILayout.ExpandWidth(true), GUILayout.Height(25 * scale));
                                if (CButton("X", GUILayout.Width(25 * scale), GUILayout.Height(25 * scale))) spellSelectorSearch = "";
                                GUILayout.EndHorizontal();

                                GUILayout.Space(5 * scale);
                                spellSelectorScrollPos = GUILayout.BeginScrollView(spellSelectorScrollPos, GUILayout.Height(200 * scale));
                                var filtered = SpellScanner.AvailableSpells.Values
                                    .Where(s => string.IsNullOrEmpty(spellSelectorSearch) || s.Name.IndexOf(spellSelectorSearch, StringComparison.OrdinalIgnoreCase) >= 0);
                                if (selectedModel.EnchantId == "013")
                                {
                                    filtered = filtered.Where(s => s.MinLevel >= 1 && s.MinLevel <= 9 && IsBaseClassSpell(s) && !IsMythicSpell(s) && !IsDeceiverSpell(s));
                                }
                                var ordered = filtered.OrderBy(s => s.MinLevel).ThenBy(s => s.Name);

                                foreach (var s in ordered)
                                {
                                    GUIStyle itemStyle = new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleLeft, fontSize = (int)(FONT_NORMAL * scale) };
                                    if (selectedSpellGuid != null && selectedSpellGuid == s.Guid)
                                    {
                                        itemStyle.normal.background = itemStyle.active.background;
                                        itemStyle.normal.textColor = Color.cyan;
                                    }

                                    string modTag = s.IsFromMod ? "<color=#88BBFF>[MOD]</color> " : "";
                                    string btnText = $"{modTag}Lvl {s.MinLevel} - {s.Name}";

                                    if (CButtonStyled(new GUIContent(btnText), itemStyle, GUILayout.Height(25 * scale)))
                                    {
                                        int[] hash = CustomEnchantmentsBuilder.GetSpellHash(s.Guid);
                                        byte[] bytes = new byte[] { (byte)hash[0], (byte)hash[1], (byte)hash[2], (byte)hash[3] };
                                        uint hashVal = BitConverter.ToUInt32(bytes, 0);
                                        dynamicParamValues[p.Name] = (int)hashVal;
                                        
                                        if (selectedModel.EnchantId == "013")
                                        {
                                            if (dynamicParamValues.ContainsKey("SpellLevel"))
                                            {
                                                dynamicParamValues["SpellLevel"] = s.MinLevel;
                                            }
                                            if (dynamicParamValues.ContainsKey("CasterLevel"))
                                            {
                                                dynamicParamValues["CasterLevel"] = s.MinCasterLevelSafe;
                                            }
                                            if (dynamicParamValues.ContainsKey("DC"))
                                            {
                                                dynamicParamValues["DC"] = 10 + s.MinLevel + (s.MinLevel / 2);
                                            }
                                        }
                                        else
                                        {
                                            if (dynamicParamValues.ContainsKey("SpellLevel"))
                                            {
                                                dynamicParamValues["SpellLevel"] = s.MinLevel;
                                            }
                                        }
                                        openDropdownParam = null; // Replie le menu après sélection
                                    }
                                }
                                GUILayout.EndScrollView();
                            }
                            GUILayout.EndVertical();
                        }
                        else
                        {
                            GUILayout.BeginHorizontal();
                            string labelText = Helpers.GetString("ui_param_" + p.Name.ToLower().Replace(" ", "_"), p.Name) + ": ";
                            GUILayout.Label(labelText, new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_LARGE * scale) }, GUILayout.Width(200 * scale));

                            if (p.Type == "Slider")
                            {
                                var evalVars = GetEvaluationVariables(selectedModel);
                                int minBound = p.GetMin(evalVars);
                                int maxBound = p.GetMax(evalVars);
                                int val = dynamicParamValues.ContainsKey(p.Name) ? dynamicParamValues[p.Name] : minBound;
                                if (val < minBound) val = minBound;
                                if (val > maxBound) val = maxBound;
                                dynamicParamValues[p.Name] = val;

                                GUILayout.Label(val.ToString(), new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_LARGE * scale), alignment = TextAnchor.MiddleRight }, GUILayout.Width(60 * scale));
                                
                                if (selectedModel.EnchantId == "013" && (p.Name == "SpellLevel" || p.Name == "DC"))
                                {
                                    // Non-modifiable (display only, no slider)
                                }
                                else
                                {
                                    int newVal = (int)GUILayout.HorizontalSlider(val, minBound, maxBound);
                                    if (p.Step > 1) newVal = (newVal / p.Step) * p.Step;
                                    dynamicParamValues[p.Name] = newVal;
                                }
                            }
                            else if (p.Type == "Enum")
                            {
                                DrawEnumSelector(p, scale, currentlyOpenParam);
                            }
                            GUILayout.EndHorizontal();
                        }
                        GUILayout.Space(5);
                    }
                    GUILayout.EndVertical();
                }

                GUILayout.Space(30 * scale);

                // --- CALCUL DU RÉSULTAT ET PRIX (BARRE DU BAS) ---
                int[] orderedValues = new int[0];
                int mask = 0;
                bool hasMaskControl = false;

                string currentId = selectedModel.EnchantId?.Trim() ?? "";
                if (currentId == "007" || currentId == "7")
                {
                    int mCount = dynamicParamValues.ContainsKey("MetamagicCount") ? dynamicParamValues["MetamagicCount"] : 0;
                    List<int> vals = new List<int>();
                    vals.Add(dynamicParamValues.ContainsKey("Grade") ? dynamicParamValues["Grade"] : 0);
                    vals.Add(dynamicParamValues.ContainsKey("Charges") ? dynamicParamValues["Charges"] : 3);
                    vals.Add(mCount);
                    mask = 0; // On recalcule le masque proprement
                    for (int i = 0; i < mCount; i++)
                    {
                        int m = dynamicParamValues.ContainsKey("Metamagic_" + i) ? dynamicParamValues["Metamagic_" + i] : 0;
                        vals.Add(m);
                        mask |= m;
                    }
                    orderedValues = vals.ToArray();
                    hasMaskControl = true;
                }
                else
                {
                    List<int> vals = new List<int>();
                    var evalVars = GetEvaluationVariables(selectedModel);
                    foreach (var p in selectedModel.DynamicParams)
                    {
                        int rawVal = dynamicParamValues.ContainsKey(p.Name) ? dynamicParamValues[p.Name] : p.GetMin(evalVars);
                        if (p.Type == "Spell")
                        {
                            uint hash = (uint)rawVal;
                            byte[] bytes = BitConverter.GetBytes(hash);
                            vals.Add(bytes[0]);
                            vals.Add(bytes[1]);
                            vals.Add(bytes[2]);
                            vals.Add(bytes[3]);
                        }
                        else
                        {
                            vals.Add(rawVal);
                        }
                    }
                    orderedValues = vals.ToArray();
                    foreach (var p in selectedModel.DynamicParams)
                    {
                        if (p.Type == "Enum" && !string.IsNullOrEmpty(p.EnumTypeName) && p.EnumOverrides != null)
                        {
                            int val = dynamicParamValues.ContainsKey(p.Name) ? dynamicParamValues[p.Name] : 0;
                            try
                            {
                                var enumType = Type.GetType(p.EnumTypeName);
                                if (enumType != null)
                                {
                                    string enumName = Enum.GetName(enumType, val);
                                    string keyToUse = enumName;
                                    if (string.IsNullOrEmpty(keyToUse))
                                    {
                                        foreach (var kvp in p.EnumOverrides)
                                        {
                                            if (kvp.Value is Newtonsoft.Json.Linq.JObject jo && jo["Value"] != null && (int)jo["Value"] == val) { keyToUse = kvp.Key; break; }
                                        }
                                    }
                                    if (!string.IsNullOrEmpty(keyToUse) && p.EnumOverrides.TryGetValue(keyToUse, out object ovr))
                                    {
                                        if (ovr is Newtonsoft.Json.Linq.JObject jo && jo["MaskValue"] != null) { mask |= (int)jo["MaskValue"]; hasMaskControl = true; }
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                }
                if (!hasMaskControl) mask = 0xFFF;

                var tempGuid = DynamicGuidHelper.GenerateGuid(selectedModel.EnchantId, orderedValues, selectedModel.Type == "Feature", mask);
                var tempEnch = EnchantmentScanner.GetByGuid(tempGuid.ToString());

                long totalCost = 0;
                int totalPoints = 0;
                if (tempEnch != null)
                {
                    totalCost = CraftingCalculator.GetEnchantmentCost(selectedItem, tempEnch, CraftingSettings.Instance.CostMultiplier);
                    totalPoints = tempEnch.PointCost;
                }
                int totalDays = CraftingCalculator.GetCraftingDays(totalCost, CraftingSettings.Instance.InstantCrafting);

                GUILayout.BeginHorizontal();
                GUILayout.Label(string.Format(Helpers.GetString("ui_selection_total_custom", "Selection: +{0} \u2014 Total: {1} gp / ~{2} d"), totalPoints, totalCost, totalDays), new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_LARGE * scale) });
                GUILayout.FlexibleSpace();

                string btnLabel = selectedModel.Type == "UsableItem" ? Helpers.GetString("ui_btn_create_item", "Craft this item") : Helpers.GetString("ui_btn_add_to_selection", "Add to selection");

                bool canCraft = totalCost >= 0 && totalPoints >= 0;
                bool hasMoney = selectedModel.Type != "UsableItem" || Game.Instance.Player.Money >= totalCost;

                bool alreadyHasSpellcasting = false;
                if (selectedModel != null && selectedModel.EnchantId == "013")
                {
                    if (selectedItem != null && selectedItem.Enchantments != null)
                    {
                        foreach (var e in selectedItem.Enchantments)
                        {
                            if (e.IsTemporary || e.Blueprint == null) continue;
                            if (DynamicGuidHelper.TryDecodeGuid(e.Blueprint.AssetGuid, out string enchantId, out _) && enchantId == "013")
                            {
                                alreadyHasSpellcasting = true;
                                break;
                            }
                        }
                    }
                    if (queuedEnchantGuids != null)
                    {
                        foreach (var g in queuedEnchantGuids)
                        {
                            try
                            {
                                if (DynamicGuidHelper.TryDecodeGuid(BlueprintGuid.Parse(g), out string enchantId, out _) && enchantId == "013")
                                {
                                    alreadyHasSpellcasting = true;
                                    break;
                                }
                            }
                            catch { }
                        }
                    }
                }

                bool hasInvalidSpellSelection = false;
                if (selectedModel != null && selectedModel.DynamicParams != null)
                {
                    foreach (var p in selectedModel.DynamicParams)
                    {
                        if (p.Type == "Spell")
                        {
                            int spellHashVal = dynamicParamValues.ContainsKey(p.Name) ? dynamicParamValues[p.Name] : 0;
                            if (spellHashVal == 0)
                            {
                                hasInvalidSpellSelection = true;
                                break;
                            }
                            uint hash = (uint)spellHashVal;
                            if (!SpellScanner.HashToGuid.TryGetValue(hash, out string sg) || !SpellScanner.AvailableSpells.ContainsKey(sg))
                            {
                                hasInvalidSpellSelection = true;
                                break;
                            }
                        }
                    }
                }

                if (alreadyHasSpellcasting)
                {
                    GUI.enabled = false;
                    btnLabel = Helpers.GetString("err_already_has_spellcasting", "Cet équipement possède déjà un sortilège.");
                }
                else if (hasInvalidSpellSelection)
                {
                    GUI.enabled = false;
                    btnLabel = Helpers.GetString("err_no_spell_selected", "You must select a spell first.");
                }
                else if (!canCraft)
                {
                    GUI.enabled = false;
                    btnLabel = Helpers.GetString("ui_err_invalid_formula", "Invalid Formula (Cost -1)");
                }
                else if (!hasMoney)
                {
                    GUI.enabled = false;
                    btnLabel = string.Format(Helpers.GetString("ui_err_no_gold_button", "Not enough gold ({0} GP)"), totalCost);
                }

                if (CButton(btnLabel, GUILayout.Width(250 * scale), GUILayout.Height(40 * scale)))
                {
                    try
                    {
                        var finalGuidStr = tempGuid.ToString();
                        // Pour les objets utilisables (Sceptres), on doit s'assurer que le Blueprint est généré avant de lancer le projet
                        if (selectedModel.Type == "UsableItem")
                        {
                            var builtBp = CustomEnchantmentsBuilder.GetOrBuildDynamicBlueprint(finalGuidStr);
                            var finalEnch = EnchantmentScanner.GetByGuid(finalGuidStr);

                            if (finalEnch != null)
                            {
                                // Les sceptres sont des services (instantané)
                                CraftingActions.StartCraftingProject(null, finalEnch, (int)totalCost, 0);
                                feedbackMessage = "<color=green>" + string.Format(Helpers.GetString("ui_success_created_chest", "Success! Item created and delivered to the <b>Workshop Chest</b>.")) + "</color>";
                                selectedModel = null;
                                // CORRECTION : retour au menu principal pour éviter une NullReferenceException
                                // au frame suivant (DrawCustomEnchantmentGUI_Content accèderait à selectedModel.BaseName)
                                currentPageType = CraftingPage.MainMenu;
                            }
                            else
                            {
                                feedbackMessage = "<color=red>" + Helpers.GetString("ui_err_generate_item", "Error: Could not generate item data.") + "</color>";
                            }
                        }
                        else
                        {
                            if (!queuedEnchantGuids.Contains(finalGuidStr))
                            {
                                queuedEnchantGuids.Add(finalGuidStr);
                                CustomEnchantmentsBuilder.GetOrBuildDynamicBlueprint(finalGuidStr);
                            }
                            selectedModel = null;
                            filtersDirty = true;
                        }
                    }
                    catch (Exception ex) { Main.ModEntry.Logger.Error($"Error finalizing custom: {ex}"); }
                }
                GUI.enabled = true; // IMPORTANT: Restore GUI state
                GUILayout.EndHorizontal();
            }
            GUILayout.EndVertical();
        }

        // Valeur d'énumération que le filtre de source masque : sa surcharge `EnumOverrides[<valeur>]` porte une `Source` non autorisée
        // (même lecture que le scanner : objet JSON ou `EnumOverrideData`)
        private static bool IsEnumValueMasked(DynamicParam p, string name)
        {
            if (p.EnumOverrides == null || name == null || !p.EnumOverrides.TryGetValue(name, out object ovr)) return false;
            string source = null;
            if (ovr is Newtonsoft.Json.Linq.JObject jo) source = jo["Source"] != null ? (string)jo["Source"] : null;
            else if (ovr is EnumOverrideData eod) source = eod.Source;
            return !string.IsNullOrEmpty(source) && !IsSourceAllowed(source);
        }

        private void DrawEnumSelector(DynamicParam p, float scale, string currentlyOpenParam)
        {
            var enumType = Type.GetType(p.EnumTypeName);
            if (enumType == null) return;

            var allNames = Enum.GetNames(enumType);
            var allValues = Enum.GetValues(enumType);

            var filteredNames = new List<string>();
            var filteredValues = new List<int>();

            // 1. On récupère les valeurs de l'Enum réel
            for (int i = 0; i < allNames.Length; i++)
            {
                string name = allNames[i];
                if (p.EnumOnly != null && p.EnumOnly.Count > 0 && !p.EnumOnly.Any(eo => eo.Equals(name, StringComparison.OrdinalIgnoreCase))) continue;
                if (p.EnumExclude != null && p.EnumExclude.Count > 0 && p.EnumExclude.Any(ee => ee.Equals(name, StringComparison.OrdinalIgnoreCase))) continue;
                if (IsEnumValueMasked(p, name)) continue;

                filteredNames.Add(name);
                
                int val = (int)allValues.GetValue(i);
                if (p.EnumOverrides != null && p.EnumOverrides.TryGetValue(name, out object ovr) && ovr is Newtonsoft.Json.Linq.JObject jo && jo["Value"] != null)
                {
                    val = (int)jo["Value"];
                }
                filteredValues.Add(val);
            }

            // 2. On ajoute les entrées virtuelles de EnumOverrides
            if (p.EnumOverrides != null)
            {
                foreach (var kvp in p.EnumOverrides)
                {
                    if (!filteredNames.Contains(kvp.Key))
                    {
                        if (p.EnumOnly != null && p.EnumOnly.Count > 0 && !p.EnumOnly.Any(eo => eo.Equals(kvp.Key, StringComparison.OrdinalIgnoreCase))) continue;
                        if (IsEnumValueMasked(p, kvp.Key)) continue;
                        if (kvp.Value is Newtonsoft.Json.Linq.JObject jo && jo["Value"] != null)
                        {
                            filteredNames.Add(kvp.Key);
                            filteredValues.Add((int)jo["Value"]);
                        }
                    }
                }
            }

            // 3. Tri final par valeur numérique pour garantir l'ordre (ex: Mineur -> Normal -> Supérieur)
            var combined = filteredNames.Zip(filteredValues, (n, v) => new { Name = n, Value = v })
                            .OrderBy(x =>
                            {
                                // Si une override de valeur existe pour ce nom, on l'utilise pour le tri
                                if (p.EnumOverrides != null && p.EnumOverrides.TryGetValue(x.Name, out object ovr) && ovr is Newtonsoft.Json.Linq.JObject jo && jo["Value"] != null)
                                    return (int)jo["Value"];
                                return x.Value;
                            })
                            .ToList();

            var names = combined.Select(x => x.Name).ToArray();
            var values = combined.Select(x => x.Value).ToArray();

            if (names.Length == 1)
            {
                string displayName = names[0];
                if (p.EnumOverrides != null && p.EnumOverrides.TryGetValue(names[0], out object ovrObj))
                {
                    displayName = Helpers.GetLocalizedString(ovrObj, null, Helpers.GetString("ui_enum_" + names[0], names[0]));
                }
                else
                {
                    displayName = Helpers.GetString("ui_enum_" + names[0], names[0]);
                }

                GUILayout.Label(displayName, new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) });
                dynamicParamValues[p.Name] = values[0];
            }
            else
            {
                int currentVal = dynamicParamValues.ContainsKey(p.Name) ? dynamicParamValues[p.Name] : 0;
                string currentName = null;
                int valIdx = Array.IndexOf(values, currentVal);
                if (valIdx != -1)
                {
                    currentName = names[valIdx];
                }
                else
                {
                    currentName = Enum.GetName(enumType, currentVal);
                }

                if (string.IsNullOrEmpty(currentName) && p.EnumOverrides != null)
                {
                    foreach (var kvp in p.EnumOverrides)
                    {
                        if (kvp.Value is Newtonsoft.Json.Linq.JObject jo && jo["Value"] != null && (int)jo["Value"] == currentVal)
                        {
                            currentName = kvp.Key;
                            break;
                        }
                    }
                }

                // Une valeur courante masquée par le filtre de source bascule sur la première valeur autorisée
                if (IsEnumValueMasked(p, currentName) && values.Length > 0)
                {
                    dynamicParamValues[p.Name] = values[0];
                    currentName = names[0];
                }

                string displayName = currentName ?? "";
                if (p.EnumOverrides != null && !string.IsNullOrEmpty(currentName) && p.EnumOverrides.TryGetValue(currentName, out object overrideObj))
                {
                    displayName = Helpers.GetLocalizedString(overrideObj, null, Helpers.GetString("ui_enum_" + displayName, displayName));
                }
                else
                {
                    displayName = Helpers.GetString("ui_enum_" + displayName, displayName);
                }

                GUIStyle enumBtnStyle = new GUIStyle(GUI.skin.button) { fontSize = (int)(FONT_LARGE * scale) };
                if (CButtonStyled(new GUIContent(displayName), enumBtnStyle, GUILayout.Width(250 * scale)))
                {
                    openDropdownParam = (openDropdownParam == p.Name) ? null : p.Name;
                }

                if (currentlyOpenParam == p.Name)
                {
                    GUILayout.BeginVertical(GUI.skin.box);
                    for (int i = 0; i < names.Length; i++)
                    {
                        string optName = names[i];
                        if (p.EnumOverrides != null && p.EnumOverrides.TryGetValue(names[i], out object optOverrideObj))
                        {
                            optName = Helpers.GetLocalizedString(optOverrideObj, null, Helpers.GetString("ui_enum_" + optName, optName));
                        }
                        else
                        {
                            optName = Helpers.GetString("ui_enum_" + optName, optName);
                        }

                        if (CButtonStyled(new GUIContent(optName), enumBtnStyle)) { dynamicParamValues[p.Name] = (int)values[i]; openDropdownParam = null; }
                    }
                    GUILayout.EndVertical();
                }
            }
        }

        void DrawEnchantmentRow(EnchantmentData data, float scale, int relativeIndex)
        {
            bool isQueued = queuedEnchantGuids.Contains(data.Guid);
            var currentSelectedList = queuedEnchantGuids.Select(g => EnchantmentScanner.GetByGuid(g)).Where(d => d != null).ToList();

            var bp = data.Blueprint;
            string displayName = DescriptionManager.GetDisplayName(bp, data);

            long costToPay;
            if (isQueued)
            {
                int idx = currentSelectedList.FindIndex(e => e.Guid == data.Guid);
                var preceding = currentSelectedList.Take(idx);
                costToPay = CraftingCalculator.GetMarginalCost(selectedItem, preceding, data, CraftingSettings.Instance.CostMultiplier);
            }
            else
            {
                costToPay = CraftingCalculator.GetMarginalCost(selectedItem, currentSelectedList, data, CraftingSettings.Instance.CostMultiplier);
            }
            int days = CraftingCalculator.GetCraftingDays(costToPay, CraftingSettings.Instance.InstantCrafting);
            string internalName = bp != null ? bp.name : (data.Name ?? "");

            GUILayout.BeginHorizontal(GUI.skin.box);
            GUIStyle toggleStyle = new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleLeft, wordWrap = false };

            string label = $"<size={(int)(FONT_NORMAL * scale)}>{displayName}</size> <color=#888888><size={(int)(FONT_SMALL * scale)}>({internalName})</size></color>";
            bool newSelected = CToggleStyled(isQueued, label, toggleStyle, GUILayout.ExpandWidth(true));

            DescriptionSource descSource = DescriptionSource.None;
            string descForData = DescriptionManager.GetLocalizedDescription(bp, data, out descSource);

            string color;
            if (!string.IsNullOrEmpty(descForData) && descSource == DescriptionSource.Official)
            {
                color = "#3498db"; // Bleu
            }
            else if (!string.IsNullOrEmpty(descForData) && descSource == DescriptionSource.Generated)
            {
                color = "#f1c40f"; // Jaune
            }
            else
            {
                color = "#e74c3c"; // Rouge
                if (string.IsNullOrEmpty(descForData)) descForData = Helpers.GetString("ui_desc_needed", "TODO: Description needed for this enchantment.");
            }

            GUIContent infoContent = new GUIContent($"<color={color}>{Helpers.GetString("ui_btn_description", "Description")}</color>");
            GUIStyle infoStyle = new GUIStyle(GUI.skin.button)
            {
                richText = true,
                fontStyle = FontStyle.Bold,
                fontSize = (int)(FONT_TINY * scale),
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(2, 2, 0, 0)
            };

            if (CButtonStyled(infoContent, infoStyle, GUILayout.Width(100 * scale), GUILayout.Height(20 * scale)))
            {
                activeDescriptionTitle = displayName;
                activeDescriptionPopup = descForData;
            }

            // -- AFFICHAGE DU SLOT ATTENDU (LOCALISÉ) --
            bool isWrong = CraftingCalculator.IsWrongSlot(selectedItem, data);
            string slotColor = isWrong ? "#f1c40f" : "#2ecc71"; // Jaune (Avertissement) / Vert (Correct)

            string expectedSlotsText = FormatSlotsText(data.Slots, data.Type);
            GUILayout.Label($"<color={slotColor}>[{expectedSlotsText}]</color>", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_TINY * scale), alignment = TextAnchor.MiddleCenter, wordWrap = false }, GUILayout.Width(120 * scale));

            string currency = Helpers.GetString("ui_currency_gp", "gp");
            string daysLabel = Helpers.GetString("ui_time_days_short", "d");
            GUILayout.Label($"{costToPay} {currency} / {days} {daysLabel}   (+{data.PointCost})", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight, fontSize = (int)(FONT_NORMAL * scale), wordWrap = false }, GUILayout.Width(180 * scale));

            if (newSelected && !isQueued)
            {
                string baseName = CraftingCalculator.GetEnchantmentFamily(internalName);
                if (!string.IsNullOrEmpty(baseName))
                {
                    queuedEnchantGuids.RemoveAll(guid =>
                    {
                        var otherData = EnchantmentScanner.GetByGuid(guid);
                        if (otherData != null)
                        {
                            var otherBp = otherData.Blueprint;
                            string otherInternal = otherBp != null ? otherBp.name : (otherData.Name ?? "");
                            string otherBase = CraftingCalculator.GetEnchantmentFamily(otherInternal);
                            return otherBase == baseName;
                        }
                        return false;
                    });
                }
                queuedEnchantGuids.Add(data.Guid);
                filtersDirty = true;
            }
            if (!newSelected && isQueued)
            {
                queuedEnchantGuids.Remove(data.Guid);
                filtersDirty = true;
            }

            GUILayout.EndHorizontal();
            if (Event.current.type == EventType.Repaint && relativeIndex % 2 != 0)
            {
                Rect lastRect = GUILayoutUtility.GetLastRect();
                Color oldC = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, 0.06f); // Calque blanc très léger (6% d'opacité)
                GUI.DrawTexture(lastRect, Texture2D.whiteTexture);
                GUI.color = oldC;
            }
        }

        private void DrawDynamicMetamagicList(float scale, string currentlyOpenParam)
        {
            int count = dynamicParamValues.ContainsKey("MetamagicCount") ? dynamicParamValues["MetamagicCount"] : 1;
            GUIStyle paramLabelStyle = new GUIStyle(GUI.skin.label) { fontSize = (int)(FONT_NORMAL * scale) };

            var enumType = typeof(Kingmaker.UnitLogic.Abilities.Metamagic);
            var allNames = Enum.GetNames(enumType);
            var allValues = (int[])Enum.GetValues(enumType);

            List<int> selectedMetamagics = new List<int>();
            for (int i = 0; i < count; i++)
            {
                string key = "Metamagic_" + i;
                if (dynamicParamValues.ContainsKey(key)) selectedMetamagics.Add(dynamicParamValues[key]);
                else { dynamicParamValues[key] = 0; selectedMetamagics.Add(0); }
            }

            for (int i = 0; i < count; i++)
            {
                string key = "Metamagic_" + i;
                int currentVal = dynamicParamValues[key];

                // Filtrage pour ne pas proposer ce qui est déjà sélectionné (sauf la valeur actuelle du slot)
                var availableNames = new List<string>();
                var availableValues = new List<int>();
                for (int j = 0; j < allNames.Length; j++)
                {
                    string name = allNames[j];
                    int val = allValues[j];
                    
                    // Exclusion de Completely Normal Spell et Heighten
                    if (name == "CompletelyNormal" || name == "Heighten") continue;

                    if (val != 0 && val != currentVal && selectedMetamagics.Contains(val)) continue;
                    availableNames.Add(name);
                    availableValues.Add(val);
                }

                string currentName = Enum.GetName(enumType, currentVal) ?? "None";
                string displayName = Helpers.GetString("ui_enum_" + currentName, currentName);

                // --- RENDU DU SLOT DANS UNE BOX ---
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.BeginHorizontal();

                GUILayout.Label($"{Helpers.GetString("ui_metamagic_slot", "Slot")} {i + 1}", new GUIStyle(GUI.skin.label) { richText = true, fontSize = (int)(FONT_NORMAL * scale) }, GUILayout.Width(100 * scale));

                if (CButton(displayName, GUILayout.ExpandWidth(true)))
                {
                    openDropdownParam = (openDropdownParam == key) ? null : key;
                }

                if (i > 0) // Bouton pour supprimer le slot (uniquement après le premier)
                {
                    if (CButton("<color=red><b>X</b></color>", GUILayout.Width(45 * scale)))
                    {
                        // Décalage des slots suivants
                        for (int k = i; k < count - 1; k++) dynamicParamValues["Metamagic_" + k] = dynamicParamValues["Metamagic_" + (k + 1)];
                        dynamicParamValues.Remove("Metamagic_" + (count - 1));
                        dynamicParamValues["MetamagicCount"] = count - 1;
                        openDropdownParam = null;
                        return;
                    }
                }
                GUILayout.EndHorizontal();

                if (currentlyOpenParam == key)
                {
                    GUILayout.BeginVertical(GUI.skin.box);
                    for (int j = 0; j < availableNames.Count; j++)
                    {
                        string optName = availableNames[j];
                        string displayOpt = Helpers.GetString("ui_enum_" + optName, optName);
                        if (CButton(displayOpt)) { dynamicParamValues[key] = availableValues[j]; openDropdownParam = null; }
                    }
                    GUILayout.EndVertical();
                }
                GUILayout.EndVertical();
                GUILayout.Space(10 * scale);
            }

            var allMetamagics = Enum.GetValues(typeof(Kingmaker.UnitLogic.Abilities.Metamagic)).Cast<int>().Where(v => v != 0).ToList();
            int maxPossibleMetamagics = allMetamagics.Count;

            if (count < maxPossibleMetamagics && CButton("+ " + Helpers.GetString("ui_btn_add_metamagic", "Add Metamagic"), GUILayout.Width(200 * scale)))
            {
                // Trouver la première métamagie non déjà utilisée
                int nextValidMetamagic = 1; // Empower par défaut

                foreach (var v in allMetamagics)
                {
                    if (!selectedMetamagics.Contains(v))
                    {
                        nextValidMetamagic = v;
                        break;
                    }
                }

                dynamicParamValues["Metamagic_" + count] = nextValidMetamagic;
                dynamicParamValues["MetamagicCount"] = count + 1;
            }
        }
        private void BuyItem(string guid, int cost, bool toInventory)
        {
            if (Game.Instance.Player.Money >= cost)
            {
                var bp = ResourcesLibrary.TryGetBlueprint(BlueprintGuid.Parse(guid)) as BlueprintItem;
                if (bp != null)
                {
                    Game.Instance.Player.Money -= cost;
                    var entity = bp.CreateEntity();

                    if (toInventory)
                    {
                        Game.Instance.Player.Inventory.Add(entity);
                        feedbackMessage = string.Format(Helpers.GetString("ui_success_purchased_inv", "<color=green>Succès !</color> {0} ajouté à l'inventaire."), entity.Name);
                    }
                    else
                    {
                        DeferredInventoryOpener.CraftingBox.Add(entity);
                        feedbackMessage = string.Format(Helpers.GetString("ui_success_purchased_box", "<color=green>Succès !</color> {0} ajouté à l'établi."), entity.Name);
                    }
                }
            }
            else
            {
                feedbackMessage = string.Format(Helpers.GetString("ui_err_not_enough_gold_need", "<color=red>Or insuffisant !</color> (Besoin de {0} PO)"), cost);
            }
        }

        private void DrawRectBorder(Rect rect, float thickness, Color color)
        {
            float scale = CraftingSettings.Instance.ScalePercent / 100f;
            if (scale <= 0.05f) scale = 1f;
            float actualThickness = thickness / scale;
            Color oldColor = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, actualThickness), Texture2D.whiteTexture); // Haut
            GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - actualThickness, rect.width, actualThickness), Texture2D.whiteTexture); // Bas
            GUI.DrawTexture(new Rect(rect.x, rect.y, actualThickness, rect.height), Texture2D.whiteTexture); // Gauche
            GUI.DrawTexture(new Rect(rect.x + rect.width - actualThickness, rect.y, actualThickness, rect.height), Texture2D.whiteTexture); // Droite
            GUI.color = oldColor;
        }
        void DrawDescriptionEditor(int id)
        {
            float scale = CraftingSettings.Instance.ScaleModifier;
            GUILayout.BeginArea(new Rect(15, 15, 800f - 30, 600f - 30));
            GUILayout.BeginVertical(GUI.skin.box);

            GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = (int)(FONT_LARGE * scale),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            GUILayout.Label(Helpers.GetString("ui_title_edit_description", "Edit Item Description"), titleStyle);
            GUILayout.Space(10 * scale);

            GUIStyle areaStyle = new GUIStyle(GUI.skin.textArea)
            {
                fontSize = (int)(FONT_NORMAL * scale),
                wordWrap = true
            };

            descriptionScrollPosition = GUILayout.BeginScrollView(descriptionScrollPosition, GUILayout.ExpandHeight(true));
            editedDescription = GUILayout.TextArea(editedDescription, areaStyle, GUILayout.ExpandHeight(true));
            GUILayout.EndScrollView();

            GUILayout.Space(10 * scale);
            GUILayout.BeginHorizontal();

            if (CButton(Helpers.GetString("ui_btn_save", "Save"), GUILayout.Height(40 * scale)))
            {
                ItemRenamer.ChangeDescription(selectedItem, editedDescription);
                showDescriptionEditor = false;
                feedbackMessage = Helpers.GetString("ui_feedback_description_changed", "Description updated!");
            }

            GUILayout.Space(10 * scale);

            if (CButton(Helpers.GetString("ui_btn_cancel", "Cancel"), GUILayout.Height(40 * scale)))
            {
                showDescriptionEditor = false;
            }

            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }
    }
}
