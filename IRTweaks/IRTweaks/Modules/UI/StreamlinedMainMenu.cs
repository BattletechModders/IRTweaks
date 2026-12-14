using HBS;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IRTweaks.Modules.UI
{
    public static class StreamlinedMainMenu
    {

        [HarmonyPatch(typeof(SGContractsWidget), "Init")]
        [HarmonyPatch([typeof(SimGameState), typeof(Action<bool>)])]
        public static class SGContractsWidget_Init
        {
            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SGContractsWidget __instance)
            {
                Mod.Log.Trace?.Log("SGContractsWidget:Init - entered.");

                RectTransform clRT = __instance.ContractList.GetComponent<RectTransform>();
                if (clRT != null)
                {
                    Vector3 ns = clRT.sizeDelta;
                    ns.y += 260;
                    clRT.sizeDelta = ns;
                }
                else
                {
                    Mod.Log.Info?.Log("ContractList rectTransform is null!");
                }
            }
        }

        [HarmonyPatch(typeof(SGNavigationButton), "ResetFlyoutsToPrefab")]
        public static class SGNavigationButton_ResetFlyoutsToPrefab
        {
            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SGNavigationButton __instance)
            {
                Mod.Log.Trace?.Log($"SGNavigationButton:ResetFlyoutsToPrefab - entered button {__instance?.text?.GetParsedText()} with {__instance?.flyoutButtonCount} flyout buttons for ID: {__instance?.ID}");
                if (__instance.ID != DropshipLocation.CPT_QUARTER && !__instance.text.text.Contains("CMD Staff"))
                {
                    foreach (SGNavFlyoutButton flyoutButton in __instance.FlyoutButtonList)
                    {
                        flyoutButton.gameObject.SetActive(false);
                    }
                }
            }
        }

        [HarmonyPatch(typeof(SGNavigationButton), "SetStateAccordingToSimDropship")]
        public static class SGNavigationButton_SetStateAccordingToSimDropship
        {
            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SGNavigationButton __instance, DropshipType shipType)
            {
                Mod.Log.Trace?.Log($"SGNavigationButton:SetStateAccordingToSimDropship - entered shipType:{shipType} for ID: {__instance?.ID}");
                if (__instance.ID != DropshipLocation.CPT_QUARTER && !__instance.text.text.Contains("CMD Staff"))
                {
                    foreach (SGNavFlyoutButton flyoutButton in __instance.FlyoutButtonList)
                    {
                        flyoutButton.gameObject.SetActive(false);
                    }
                }
            }
        }

        [HarmonyPatch(typeof(SGNavigationButton), "OnPointerEnter")]
        public static class SGNavigationButton_OnPointerEnter
        {
            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SGNavigationButton __instance, PointerEventData eventData)
            {
                Mod.Log.Trace?.Log($"SGNavigationButton:OnPointerEnter - entered.");
                if (__instance.ID != DropshipLocation.CPT_QUARTER && !__instance.text.text.Contains("CMD Staff"))
                {
                    foreach (SGNavFlyoutButton flyoutButton in __instance.FlyoutButtonList)
                    {
                        flyoutButton.gameObject.SetActive(false);
                    }
                }
            }
        }

        [HarmonyPatch(typeof(SGNavigationButton), "OnClick")]
        public static class SGNavigationButton_OnClick
        {
            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SGNavigationButton __instance)
            {
                Mod.Log.Trace?.Log($"SGNavigationButton:OnClick - button clicked for ID: {__instance?.ID}  text: '{__instance?.text?.text}'");
                SimGameState simulation = UnityGameInstance.BattleTechGame.Simulation;

                switch (__instance.ID)
                {
                    case DropshipLocation.CMD_CENTER:
                        QueueOrForceActivation(DropshipMenuType.Contract, __instance.ID, __instance.buttonParent.navParent, simulation);
                        if (SGNavigationButton_FlyoutClicked.ClickedID != DropshipMenuType.INVALID_UNSET)
                        {
                            if (String.Equals(__instance.text.text, ModConsts.BUTTON_CMD_STAFF_LABEL, StringComparison.InvariantCulture))
                            {
                                switch (SGNavigationButton_FlyoutClicked.ClickedID)
                                {
                                    case DropshipMenuType.Darius:
                                    case DropshipMenuType.Alexander:
                                        if (simulation.CurRoomState != DropshipLocation.CMD_CENTER)
                                        {
                                            Mod.Log.Debug?.Log("Queuing transiton to CMD Center screen.");
                                            QueueOrForceActivation(SGNavigationButton_FlyoutClicked.ClickedID, DropshipLocation.CMD_CENTER, __instance.buttonParent.navParent, simulation);
                                        }
                                        break;
                                    case DropshipMenuType.Yang:
                                        if (simulation.CurRoomState != DropshipLocation.MECH_BAY)
                                        {
                                            Mod.Log.Debug?.Log("Queuing transiton to Mech Bay screen.");
                                            QueueOrForceActivation(SGNavigationButton_FlyoutClicked.ClickedID, DropshipLocation.MECH_BAY, __instance.buttonParent.navParent, simulation);
                                        }
                                        break;
                                    case DropshipMenuType.Sumire:
                                        if (simulation.CurRoomState != DropshipLocation.NAVIGATION)
                                        {
                                            Mod.Log.Debug?.Log("Queuing transiton to Navigation screen.");
                                            QueueOrForceActivation(SGNavigationButton_FlyoutClicked.ClickedID, DropshipLocation.NAVIGATION, __instance.buttonParent.navParent, simulation);
                                        }
                                        break;
                                    case DropshipMenuType.Farah:
                                        if (simulation.CurRoomState != DropshipLocation.ENGINEERING)
                                        {
                                            Mod.Log.Debug?.Log("Queuing transiton to Engineering screen.");
                                            QueueOrForceActivation(SGNavigationButton_FlyoutClicked.ClickedID, DropshipLocation.ENGINEERING, __instance.buttonParent.navParent, simulation);
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }
                            SGNavigationButton_FlyoutClicked.ClickedID = DropshipMenuType.INVALID_UNSET;
                        }
                        break;
                    case DropshipLocation.BARRACKS:
                        Mod.Log.Debug?.Log("Queuing transiton to BARRACKS screen.");
                        DropshipMenuType menuType = DropshipMenuType.Mechwarrior;
                        if (String.Equals(__instance.text.text, ModConsts.BUTTON_MEMORIAL_LABEL))
                        {
                            menuType = DropshipMenuType.MemorialWall;
                        }
                        QueueOrForceActivation(menuType, __instance.ID, __instance.buttonParent.navParent, simulation);
                        break;
                    case DropshipLocation.ENGINEERING:
                        Mod.Log.Debug?.Log("Queuing transiton to ENGINEERING screen.");
                        QueueOrForceActivation(DropshipMenuType.ShipUpgrade, __instance.ID, __instance.buttonParent.navParent, simulation);
                        break;
                    case DropshipLocation.MECH_BAY:
                        Mod.Log.Debug?.Log("Queuing transiton to MECH_BAY screen.");
                        QueueOrForceActivation(DropshipMenuType.MechBay, __instance.ID, __instance.buttonParent.navParent, simulation);
                        break;
                    case DropshipLocation.NAVIGATION:
                        Mod.Log.Debug?.Log("Queuing transiton to NAVIGATION screen.");
                        QueueOrForceActivation(DropshipMenuType.Navigation, __instance.ID, __instance.buttonParent.navParent, simulation);
                        break;
                    case DropshipLocation.HIRING:
                        Mod.Log.Debug?.Log("Queuing transiton to HIRING_HALL screen.");
                        QueueOrForceActivation(DropshipMenuType.HiringHall, __instance.ID, __instance.buttonParent.navParent, simulation);
                        break;
                    case DropshipLocation.SHOP:
                        Mod.Log.Debug?.Log("Queuing transiton to SHOP screen.");
                        QueueOrForceActivation(DropshipMenuType.Shop, __instance.ID, __instance.buttonParent.navParent, simulation); break;
                    default:
                        break;
                }
            }

            private static void QueueOrForceActivation(DropshipMenuType menuType, DropshipLocation location, SGNavigationWidgetLeft sgnwl, SimGameState sgs)
            {
                if (sgs.CameraController.betweenRoomTransitionTime == 0f && sgs.CameraController.inRoomTransitionTime == 0f)
                {
                    // Check for a 0 animation time on SGRoomManager; if set, BTPerfFix is active and we need to force a transition
                    Mod.Log.Info?.Log($"DEBUG - calling SetSubroom for location:{location} and menuType:{menuType}!");
                    sgs.RoomManager.ChangeRoom(location);
                    sgs.RoomManager.SetSubRoom(location, menuType);
                }
                else
                {
                    // Let the animation happen via the queued activation
                    Mod.Log.Info?.Log("DEBUG - calling SetQueuedUIActivationID!");
                    sgnwl.SetQueuedUIActivationID(menuType, location);
                }
            }
        }

        [HarmonyPatch(typeof(SGNavigationWidgetLeft), "Init")]
        [HarmonyPatch([typeof(SimGameState), typeof(SGRoomManager)])]
        public static class SGNavigationWidgetLeft_Init
        {
            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SGNavigationWidgetLeft __instance)
            {
                Mod.Log.Trace?.Log($"SGNavigationWidgetLeft:Init:Postfix entered with instanceType: {__instance.GetType()}.");

                __instance.shipMap.gameObject.SetActive(false);

                Mod.Log.Debug?.Log(" - Shifting Left Menu Elements");

                Vector3 startPos = __instance.financialForecast.transform.position;
                startPos.y += 10;
                __instance.financialForecast.transform.position = startPos;

                startPos = __instance.theMoraleBar.transform.position;
                startPos.y += 12;
                __instance.theMoraleBar.transform.position = startPos;

                startPos = __instance.theMedTechs.transform.position;
                startPos.y += 10;
                __instance.theMedTechs.transform.position = startPos;

                startPos = __instance.theMechTechs.transform.position;
                startPos.y += 10;
                __instance.theMechTechs.transform.position = startPos;

                startPos = __instance.locationList.transform.position;
                startPos.y += 245;
                __instance.locationList.transform.position = startPos;
            }
        }

        [HarmonyPatch(typeof(SGNavigationButton), "FlyoutClicked")]
        public static class SGNavigationButton_FlyoutClicked
        {
            public static DropshipMenuType ClickedID = DropshipMenuType.INVALID_UNSET;

            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Prefix(ref bool __runOriginal, SGNavigationButton __instance, DropshipMenuType buttonID)
            {
                if (!__runOriginal) return;

                Mod.Log.Trace?.Log("SGNavigationButton::FlyoutClicked::Prefix - entered.");

                Mod.Log.Debug?.Log($"SGNB:FC - button clicked for ID: {__instance.ID} for menuType:{buttonID} with transition:{SimGameCameraController.TransitionInProgress}");
                // Skip if there's already a transition in progress
                if (SimGameCameraController.TransitionInProgress) { return; }

                ClickedID = buttonID;
            }

        }

        [HarmonyPatch(typeof(SGNavigationList), "RefreshButtonStates")]
        public static class SGNavigationList_RefreshButtonStates
        {
            // WARNING: CustomShops patches this method to override it for RTO and other uses. 
            // TODO: Create an API for this instead of forcing it through.
            public static bool IsShopActive(SimGameState simState)
            {
                FactionValue owner = simState.CurSystem.OwnerValue;
                int reputation = (int)simState.GetReputation(owner);
                Mod.Log.Debug?.Log($"For system: '{simState.CurSystem}' current reputation is: {reputation}. If LOATHED (-3) store and hiring hall are disabled.");
                return reputation > (int)SimGameReputation.LOATHED;
            }

            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SimGameState simState)
            {
                Mod.Log.Trace?.Log("SGNavigationList::RefreshButtonStates::Postfix - entered.");

                if (simState == null || simState.CurSystem == null) return; // Nothing to do
                if (SGNavigationList_Start.storeButton == null || SGNavigationList_Start.hiringHallButton == null) return; // Should not happen

                bool isActive = IsShopActive(simState);
                Mod.Log.Debug?.Log($"For system: '{simState.CurSystem}' spending money isActive: {isActive}");
                if (isActive)
                {
                    SGNavigationList_Start.storeButton.SetState(ButtonState.Enabled);
                    SGNavigationList_Start.storeButton.text.color = Color.white;
                    SGNavigationList_Start.hiringHallButton.SetState(ButtonState.Enabled);
                    SGNavigationList_Start.hiringHallButton.text.color = Color.white;
                }
                else
                {
                    SGNavigationList_Start.storeButton.SetState(ButtonState.Unavailable);
                    SGNavigationList_Start.storeButton.text.color = Color.gray;
                    SGNavigationList_Start.hiringHallButton.SetState(ButtonState.Unavailable);
                    SGNavigationList_Start.hiringHallButton.text.color = Color.gray;
                }
            }
        }

        [HarmonyPatch(typeof(SGNavigationList), "Start")]
        public static class SGNavigationList_Start
        {

            public static SGNavigationButton storeButton;
            public static SGNavigationButton hiringHallButton;
            public static SGNavigationButton staffButton;
            public static SGNavigationButton memorialButton;

            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SGNavigationList __instance)
            {
                Mod.Log.Trace?.Log("SGNavigationList::Start::Postfix - entered.");

                if (__instance.navParent != null)
                {
                    Mod.Log.Info?.Log($"SGNL:Start - adding new button.");
                    SimGameState simulation = UnityGameInstance.BattleTechGame.Simulation;

                    try
                    {
                        // Create the store button
                        Mod.Log.Debug?.Log(" - Creating store button");
                        GameObject storeButtonGO = GameObject.Instantiate(__instance.argoButton.gameObject);
                        storeButtonGO.SetActive(true);
                        storeButtonGO.transform.position = __instance.argoButton.gameObject.transform.position;
                        storeButtonGO.transform.SetParent(__instance.argoButton.gameObject.transform.parent);
                        storeButtonGO.transform.localScale = Vector3.one;
                        storeButtonGO.transform.SetSiblingIndex(1);

                        storeButton = storeButtonGO.GetComponent<SGNavigationButton>();
                        storeButton.id = DropshipLocation.SHOP;
                        storeButton.SetupElement(__instance, __instance.radioSet, ModConsts.BUTTON_STORE_LABEL,
                            LazySingletonBehavior<UIManager>.Instance.UILookAndColorConstants.DropshipRoomCaptainsQuartersIcon, simulation);

                        // Create the hiringHall button
                        Mod.Log.Debug?.Log(" - Creating hiring hall button");
                        GameObject hiringHallButtonGO = GameObject.Instantiate(__instance.argoButton.gameObject);
                        hiringHallButtonGO.SetActive(true);
                        hiringHallButtonGO.transform.position = __instance.argoButton.gameObject.transform.position;
                        hiringHallButtonGO.transform.SetParent(__instance.argoButton.gameObject.transform.parent);
                        hiringHallButtonGO.transform.localScale = Vector3.one;
                        hiringHallButtonGO.transform.SetSiblingIndex(2);

                        hiringHallButton = hiringHallButtonGO.GetComponent<SGNavigationButton>();
                        hiringHallButton.id = DropshipLocation.HIRING;
                        hiringHallButton.SetupElement(__instance, __instance.radioSet, ModConsts.BUTTON_HIRING_HALL_LABEL,
                            LazySingletonBehavior<UIManager>.Instance.UILookAndColorConstants.DropshipRoomBarracksIcon, simulation);

                        // Create the staff button
                        Mod.Log.Debug?.Log(" - Creating staff button");
                        GameObject staffButtonGO = GameObject.Instantiate(__instance.argoButton.gameObject);
                        staffButtonGO.SetActive(true);
                        staffButtonGO.transform.position = __instance.argoButton.gameObject.transform.position;
                        staffButtonGO.transform.SetParent(__instance.argoButton.gameObject.transform.parent);
                        staffButtonGO.transform.localScale = Vector3.one;
                        staffButtonGO.transform.SetSiblingIndex(8);

                        staffButton = staffButtonGO.GetComponent<SGNavigationButton>();
                        staffButton.id = DropshipLocation.CMD_CENTER;

                        staffButton.SetupElement(__instance, __instance.radioSet, ModConsts.BUTTON_CMD_STAFF_LABEL,
                            LazySingletonBehavior<UIManager>.Instance.UILookAndColorConstants.DropshipRoomCommandCenterIcon, simulation);
                        staffButton.AddFlyoutButton("Darius", DropshipMenuType.Darius);
                        staffButton.AddFlyoutButton("Yang", DropshipMenuType.Yang);
                        staffButton.AddFlyoutButton("Sumire", DropshipMenuType.Sumire);
                        staffButton.AddFlyoutButton("Farah", DropshipMenuType.Farah);
                        if (simulation.GetCharacterStatus(SimGameState.SimGameCharacterType.ALEXANDER))
                        {
                            staffButton.AddFlyoutButton("Alexander", DropshipMenuType.Alexander);
                        }

                        // Create the memorial button
                        Mod.Log.Debug?.Log(" - Creating memorial button");
                        GameObject memorialButtonGO = GameObject.Instantiate(__instance.argoButton.gameObject);
                        memorialButtonGO.SetActive(true);
                        memorialButtonGO.transform.position = __instance.argoButton.gameObject.transform.position;
                        memorialButtonGO.transform.SetParent(__instance.argoButton.gameObject.transform.parent);
                        memorialButtonGO.transform.localScale = Vector3.one;
                        memorialButtonGO.transform.SetSiblingIndex(9);

                        memorialButton = memorialButtonGO.GetComponent<SGNavigationButton>();
                        memorialButton.id = DropshipLocation.BARRACKS;

                        memorialButton.SetupElement(__instance, __instance.radioSet, ModConsts.BUTTON_MEMORIAL_LABEL,
                            LazySingletonBehavior<UIManager>.Instance.UILookAndColorConstants.DropshipRoomBarracksIcon, simulation);

                    }
                    catch (Exception e)
                    {
                        Mod.Log.Warning?.Log("Error constructing new button, ", e);
                    }

                }
            }
        }

        [HarmonyPatch(typeof(SGLocationWidget), "RefreshLocation")]
        public static class SGLocationWidget_RefreshLocation
        {

            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu && Mod.Config.Fixes.StreamlinedMainMenu_DisableRightNavStores; }

            static void Postfix(SGLocationWidget __instance)
            {
                Mod.Log.Trace?.Log("SGLocationWidget::RefreshLocation::Postfix - entered.");

                if (__instance.simState == null) return; // nothing to do
                __instance.storeButton.gameObject.SetActive(false);
                __instance.hiringButton.gameObject.SetActive(false);
                GameObject locationActionsGO = __instance.storeButton.transform.parent.gameObject;
                locationActionsGO.SetActive(false);
            }
        }

        [HarmonyPatch(typeof(SGLocationWidget), "ManageHiringButtonState")]
        public static class SGLocationWidget_ManageHiringButtonState
        {

            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SGLocationWidget __instance)
            {
                Mod.Log.Trace?.Log("SGLocationWidget::ManageHiringButtonState::Postfix - entered.");

                if (__instance.simState == null) return; // nothing to do

                if (SGNavigationList_RefreshButtonStates.IsShopActive(__instance.simState))
                {
                    __instance.LowRepHiringOverlay.SetActive(value: false);
                    __instance.NothingToBuyHiringOverlay.SetActive(value: false);
                    __instance.hiringButton.SetState(ButtonState.Enabled);
                }
                else
                {
                    __instance.LowRepHiringOverlay.SetActive(value: true);
                    __instance.NothingToBuyHiringOverlay.SetActive(value: false);
                    __instance.hiringButton.SetState(ButtonState.Disabled);
                }
                
            }
        }

        [HarmonyPatch(typeof(SGLocationWidget), "ManageShopButtonState")]
        public static class SGLocationWidget_ManageShopButtonState
        {

            static bool Prepare() { return Mod.Config.Fixes.StreamlinedMainMenu; }

            static void Postfix(SGLocationWidget __instance)
            {
                Mod.Log.Trace?.Log("SGLocationWidget::ManageShopButtonState::Postfix - entered.");

                if (__instance.simState == null) return; // nothing to do

                if (SGNavigationList_RefreshButtonStates.IsShopActive(__instance.simState))
                {
                    __instance.LowRepStoreOverlay.SetActive(value: false);
                    __instance.NothingToBuyStoreOverlay.SetActive(value: false);
                    __instance.storeButton.SetState(ButtonState.Enabled);
                }
                else
                {
                    __instance.LowRepStoreOverlay.SetActive(value: true);
                    __instance.NothingToBuyStoreOverlay.SetActive(value: false);
                    __instance.storeButton.SetState(ButtonState.Disabled);
                }

            }
        }
    }
}
