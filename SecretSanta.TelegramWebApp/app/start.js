import { getLanguages, getLocalization } from "../api/common.js";
import { registerSession } from "../api/user.js";
import { initializeTelegram } from "./telegram.js";
import { applyLocalization } from "./localization.js";
import { showRoomPage } from "./room-page.js";
import { showRoomsPage } from "./rooms-page.js";
import { setStatus } from "./status.js";
import { loadView } from "./views.js";
import { initializeLanguageMenu } from "./language-menu.js";

export async function startApp() {
  const telegram = initializeTelegram();
  let session;
  let localization;
  let languages;

  if (telegram?.initData) {
    try {
      session = await registerSession(telegram.initData);
    } catch {
      setStatus("Не вдалося зареєструвати сесію Telegram.");
    }
  }

  try {
    const browserLanguage = !telegram?.initData
      ? localStorage.getItem("secret-santa-language")
      : null;
    const language = session?.language
      ?? browserLanguage
      ?? telegram?.initDataUnsafe?.user?.language_code
      ?? navigator.language;
    [localization, languages] = await Promise.all([
      getLocalization(language),
      getLanguages(),
    ]);
    setStatus(localization.statusInitializing);
  } catch {
    setStatus("Не вдалося завантажити переклади. Перевірте підключення та спробуйте ще раз.");
    return;
  }

  const roomId = new URLSearchParams(location.search).get("room");
  const isRoomPage = Boolean(roomId);
  try {
    await loadView(isRoomPage ? "room-details" : "rooms");
    applyLocalization(localization);
    initializeLanguageMenu(telegram, localization, languages);
  } catch {
    setStatus(isRoomPage ? localization.statusRoomError : localization.statusRoomsError);
    return;
  }

  if (roomId) {
    await showRoomPage(roomId, telegram, localization);
    return;
  }

  await showRoomsPage(telegram, localization);
}
