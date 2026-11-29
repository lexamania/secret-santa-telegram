import { getRoom } from "../api/rooms.js";
import {
  initializeProfileCards,
  renderRoomDetails,
  showRoomDetailsView,
} from "./room-details.js";
import { initializeWishControls } from "./room-wishes.js";
import { initializeRoomAdmin } from "./room-admin.js";
import { roomErrorMessage, setStatus } from "./status.js";

export async function showRoomPage(roomId, telegram, localization) {
  try {
    await initializeProfileCards(localization);
    await initializeRoomAdmin(roomId, telegram, localization);
  } catch {
    setStatus(localization.statusRoomError);
    return;
  }

  showRoomDetailsView();
  setStatus(localization.statusLoadingRoom);

  try {
    const room = await getRoom(roomId, telegram?.initData);
    const imageLoadFailed = await renderRoomDetails(room, localization, telegram?.initData);
    setStatus(imageLoadFailed
      ? localization.statusWishImageError
      : localization.statusRoomReady);
  } catch (error) {
    setStatus(roomErrorMessage(error, telegram, localization));
  }

  initializeWishControls(roomId, telegram, localization);
}
