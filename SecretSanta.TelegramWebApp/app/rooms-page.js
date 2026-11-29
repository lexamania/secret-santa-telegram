import { deleteRoom, getRooms } from "../api/rooms.js";
import { renderRooms } from "./rooms.js";
import { roomsErrorMessage, setStatus } from "./status.js";

const boundRoomLists = new WeakSet();

export async function showRoomsPage(telegram, localization) {
  setStatus(localization.statusLoadingRooms);

  try {
    const rooms = await getRooms(telegram?.initData);
    renderRooms(rooms, localization);
    bindRoomActions(telegram, localization);
    setStatus(rooms.length
      ? localization.statusRoomsReady
      : localization.statusNoRooms);
  } catch (error) {
    setStatus(roomsErrorMessage(error, telegram, localization));
  }
}

function bindRoomActions(telegram, localization) {
  const roomsList = document.querySelector("#rooms-list");
  if (boundRoomLists.has(roomsList)) {
    return;
  }
  boundRoomLists.add(roomsList);

  roomsList.addEventListener("click", async (event) => {
    const button = event.target instanceof Element
      ? event.target.closest("button[data-room-action]")
      : null;
    if (!button || !roomsList.contains(button)) {
      return;
    }

    const card = button.closest(".room-card");
    if (button.dataset.roomAction === "delete") {
      card.classList.add("room-card-confirming-delete");
      card.querySelector(".room-card-link").hidden = true;
      button.hidden = true;
      card.querySelector(".room-delete-confirmation").hidden = false;
      card.querySelector('[data-room-action="confirm-delete"]').focus();
      return;
    }

    if (button.dataset.roomAction === "cancel-delete") {
      card.classList.remove("room-card-confirming-delete");
      card.querySelector(".room-card-link").hidden = false;
      const deleteButton = card.querySelector(".room-delete-button");
      deleteButton.hidden = false;
      card.querySelector(".room-delete-confirmation").hidden = true;
      deleteButton.focus();
      return;
    }

    button.disabled = true;
    try {
      await deleteRoom(card.dataset.roomId, telegram?.initData);
      await showRoomsPage(telegram, localization);
      setStatus(localization.statusRoomRemoved);
    } catch (error) {
      setStatus(manageRoomErrorMessage(error, telegram, localization));
      button.disabled = false;
    }
  });
}

function manageRoomErrorMessage(error, telegram, localization) {
  if ([401, 404, 503].includes(error.status) || error instanceof TypeError) {
    return roomsErrorMessage(error, telegram, localization);
  }
  return localization.statusRoomManageError;
}
