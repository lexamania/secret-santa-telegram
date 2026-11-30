using Microsoft.Extensions.Localization;

using SecretSanta.Localization.Services;

namespace SecretSanta.Localization.Localizers;

public sealed class WebAppLocalizer(
    IStringLocalizer<WebAppContent> localizer,
    CultureSwitcher cultureSwitcher)
{
    public IReadOnlyDictionary<string, string> GetStrings(string? requestedLanguage)
    {
        var language = LanguageManager.GetSupportedLanguage(requestedLanguage);

        using (cultureSwitcher.UseCulture(language))
        {
            return new Dictionary<string, string>
            {
                ["language"] = language,
                ["brand"] = localizer["webapp_brand"].Value,
                ["brandHome"] = localizer["webapp_brand_home"].Value,
                ["languageMenuLabel"] = localizer["webapp_language_menu_label"].Value,
                ["season"] = localizer["webapp_season"].Value,
                ["heroEyebrow"] = localizer["webapp_hero_eyebrow"].Value,
                ["heroTitleFirstLine"] = localizer["webapp_hero_title_first_line"].Value,
                ["heroTitleSecondLine"] = localizer["webapp_hero_title_second_line"].Value,
                ["welcomeCopy"] = localizer["webapp_welcome_copy"].Value,
                ["roomsEyebrow"] = localizer["webapp_rooms_eyebrow"].Value,
                ["roomsTitle"] = localizer["webapp_rooms_title"].Value,
                ["roomSearchPlaceholder"] = localizer["webapp_room_search_placeholder"].Value,
                ["roomSearchInvalid"] = localizer["webapp_room_search_invalid"].Value,
                ["joinRoomQuestion"] = localizer["webapp_join_room_question"].Value,
                ["joinRoomNamePlaceholder"] = localizer["webapp_join_room_name_placeholder"].Value,
                ["joinRoom"] = localizer["webapp_join_room"].Value,
                ["statusRoomJoined"] = localizer["webapp_status_room_joined"].Value,
                ["statusRoomAlreadyParticipant"] = localizer["webapp_status_room_already_participant"].Value,
                ["statusRoomJoinError"] = localizer["webapp_status_room_join_error"].Value,
                ["emptyTitle"] = localizer["webapp_empty_title"].Value,
                ["emptyDescription"] = localizer["webapp_empty_description"].Value,
                ["footer"] = localizer["webapp_footer"].Value,
                ["statusInitializing"] = localizer["webapp_status_initializing"].Value,
                ["statusOpenInTelegram"] = localizer["webapp_status_open_in_telegram"].Value,
                ["statusLoadingRooms"] = localizer["webapp_status_loading_rooms"].Value,
                ["statusRoomsReady"] = localizer["webapp_status_rooms_ready"].Value,
                ["statusNoRooms"] = localizer["webapp_status_no_rooms"].Value,
                ["statusInvalidTelegram"] = localizer["webapp_status_invalid_telegram"].Value,
                ["statusServerNotConfigured"] = localizer["webapp_status_server_not_configured"].Value,
                ["statusConnectionError"] = localizer["webapp_status_connection_error"].Value,
                ["statusLanguageUpdateError"] = localizer["webapp_status_language_update_error"].Value,
                ["statusRoomsError"] = localizer["webapp_status_rooms_error"].Value,
                ["roomsCountOne"] = localizer["webapp_rooms_count_one"].Value,
                ["roomsCountFew"] = localizer["webapp_rooms_count_few"].Value,
                ["roomsCountMany"] = localizer["webapp_rooms_count_many"].Value,
                ["participantsCountOne"] = localizer["webapp_participants_count_one"].Value,
                ["participantsCountFew"] = localizer["webapp_participants_count_few"].Value,
                ["participantsCountMany"] = localizer["webapp_participants_count_many"].Value,
                ["admin"] = localizer["webapp_admin"].Value,
                ["adminPanelTitle"] = localizer["webapp_admin_panel_title"].Value,
                ["editRoom"] = localizer["webapp_edit_room"].Value,
                ["removeRoom"] = localizer["webapp_remove_room"].Value,
                ["roomTitleLabel"] = localizer["webapp_room_title_label"].Value,
                ["roomDescriptionLabel"] = localizer["webapp_room_description_label"].Value,
                ["updateRoom"] = localizer["webapp_update_room"].Value,
                ["cancel"] = localizer["webapp_cancel"].Value,
                ["confirm"] = localizer["webapp_confirm"].Value,
                ["confirmRemoveRoom"] = localizer["webapp_confirm_remove_room"].Value,
                ["statusRoomUpdated"] = localizer["webapp_status_room_updated"].Value,
                ["statusRoomRemoved"] = localizer["webapp_status_room_removed"].Value,
                ["statusRoomManageError"] = localizer["webapp_status_room_manage_error"].Value,
                ["startSanta"] = localizer["webapp_start_santa"].Value,
                ["confirmStartSanta"] = localizer["webapp_confirm_start_santa"].Value,
                ["statusStartingSanta"] = localizer["webapp_status_starting_santa"].Value,
                ["statusSantaStarted"] = localizer["webapp_status_santa_started"].Value,
                ["santaAlreadyStarted"] = localizer["webapp_santa_already_started"].Value,
                ["santaNotEnoughParticipants"] = localizer["webapp_santa_not_enough_participants"].Value,
                ["santaNotificationIntro"] = localizer["webapp_santa_notification_intro"].Value,
                ["santaNotificationWishes"] = localizer["webapp_santa_notification_wishes"].Value,
                ["drawComplete"] = localizer["webapp_draw_complete"].Value,
                ["backToRooms"] = localizer["webapp_back_to_rooms"].Value,
                ["roomDetailsEyebrow"] = localizer["webapp_room_details_eyebrow"].Value,
                ["participantsTitle"] = localizer["webapp_participants_title"].Value,
                ["myProfileTitle"] = localizer["webapp_my_profile_title"].Value,
                ["myTargetTitle"] = localizer["webapp_my_target_title"].Value,
                ["you"] = localizer["webapp_you"].Value,
                ["usernameLabel"] = localizer["webapp_username_label"].Value,
                ["myWishesTitle"] = localizer["webapp_my_wishes_title"].Value,
                ["wishesEmpty"] = localizer["webapp_wishes_empty"].Value,
                ["targetWishesTitle"] = localizer["webapp_target_wishes_title"].Value,
                ["targetWishesEmpty"] = localizer["webapp_target_wishes_empty"].Value,
                ["wishesReadOnly"] = localizer["webapp_wishes_read_only"].Value,
                ["wishTextLabel"] = localizer["webapp_wish_text_label"].Value,
                ["wishTextPlaceholder"] = localizer["webapp_wish_text_placeholder"].Value,
                ["wishImageLabel"] = localizer["webapp_wish_image_label"].Value,
                ["addWishButton"] = localizer["webapp_add_wish_button"].Value,
                ["removeWishButton"] = localizer["webapp_remove_wish_button"].Value,
                ["wishImageAlt"] = localizer["webapp_wish_image_alt"].Value,
                ["statusLoadingRoom"] = localizer["webapp_status_loading_room"].Value,
                ["statusRoomReady"] = localizer["webapp_status_room_ready"].Value,
                ["statusRoomNotFound"] = localizer["webapp_status_room_not_found"].Value,
                ["statusRoomError"] = localizer["webapp_status_room_error"].Value,
                ["statusWishAdded"] = localizer["webapp_status_wish_added"].Value,
                ["statusWishImageAdded"] = localizer["webapp_status_wish_image_added"].Value,
                ["statusWishRemoved"] = localizer["webapp_status_wish_removed"].Value,
                ["statusSavingWish"] = localizer["webapp_status_saving_wish"].Value,
                ["statusWishError"] = localizer["webapp_status_wish_error"].Value,
                ["statusWishImageError"] = localizer["webapp_status_wish_image_error"].Value
            };
        }
    }
}
