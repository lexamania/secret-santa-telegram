import { getLocalization } from "../api/common.js";
import { registerSession } from "../api/user.js";
import { initializeTelegram } from "./telegram.js";
import { applyLocalization } from "./localization.js";
import { showRoomPage } from "./room-page.js";
import { showRoomsPage } from "./rooms-page.js";
import { setStatus } from "./status.js";
import { loadView } from "./views.js";

export async function startApp() {
  const telegram = initializeTelegram();
  let localization;

  if (telegram?.initData) {
    try {
      await registerSession(telegram.initData);
    } catch {
      setStatus("Не вдалося зареєструвати сесію Telegram.");
    }
  }

  try {
    const language = telegram?.initDataUnsafe?.user?.language_code ?? navigator.language;
    localization = await getLocalization(language);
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
