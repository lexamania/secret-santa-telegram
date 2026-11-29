import { getRooms } from "../api/rooms.js";
import { renderRooms } from "./rooms.js";
import { roomsErrorMessage, setStatus } from "./status.js";

export async function showRoomsPage(telegram, localization) {
  setStatus(localization.statusLoadingRooms);

  try {
    const rooms = await getRooms(telegram?.initData);
    renderRooms(rooms, localization);
    setStatus(rooms.length
      ? localization.statusRoomsReady
      : localization.statusNoRooms);
  } catch (error) {
    setStatus(roomsErrorMessage(error, telegram, localization));
  }
}
