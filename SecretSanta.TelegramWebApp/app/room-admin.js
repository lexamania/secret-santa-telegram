import { getRoom, updateRoom, startSanta } from "../api/rooms.js";
import { renderRoomDetails } from "./room-details.js";
import { roomErrorMessage, setStatus } from "./status.js";

export async function initializeRoomAdmin(roomId, telegram, localization) {
  const response = await fetch(new URL("../views/room-admin-panel.html", import.meta.url));
  if (!response.ok) {
    throw new Error(`Could not load room admin panel (${response.status}).`);
  }

  const panel = document.querySelector("#room-admin-panel");
  panel.innerHTML = await response.text();
  for (const element of panel.querySelectorAll("[data-i18n]")) {
    element.textContent = localization[element.dataset.i18n];
  }

  const form = document.querySelector("#room-edit-form");
  const editButton = document.querySelector("#edit-room-button");
  const cancelEditButton = document.querySelector("#cancel-edit-room-button");
  const startButton = document.querySelector("#start-santa-button");
  const startConfirmation = document.querySelector("#start-santa-confirmation");
  const confirmStartButton = document.querySelector("#confirm-start-santa-button");
  const cancelStartButton = document.querySelector("#cancel-start-santa-button");

  editButton.addEventListener("click", () => {
    editButton.hidden = true;
    form.hidden = false;
    form.elements.title.focus();
  });

  cancelEditButton.addEventListener("click", () => {
    form.reset();
    form.hidden = true;
    editButton.hidden = false;
    editButton.focus();
  });

  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const saveButton = form.querySelector('[type="submit"]');
    const values = new FormData(form);
    saveButton.disabled = true;
    try {
      await updateRoom(
        roomId,
        values.get("title"),
        values.get("description"),
        telegram?.initData,
      );
      await refreshRoom(roomId, telegram, localization);
      setStatus(localization.statusRoomUpdated);
    } catch (error) {
      setStatus(manageRoomErrorMessage(error, telegram, localization, false));
    } finally {
      saveButton.disabled = false;
    }
  });

  startButton.addEventListener("click", async () => {
    startButton.hidden = true;
    startConfirmation.hidden = false;
    confirmStartButton.focus();
  });

  cancelStartButton.addEventListener("click", () => {
    startConfirmation.hidden = true;
    startButton.hidden = false;
    startButton.focus();
  });

  confirmStartButton.addEventListener("click", async () => {
    confirmStartButton.disabled = true;
    cancelStartButton.disabled = true;
    startButton.disabled = true;
    setStatus(localization.statusStartingSanta);
    try {
      await startSanta(roomId, telegram?.initData);
      await refreshRoom(roomId, telegram, localization);
      setStatus(localization.statusSantaStarted);
    } catch (error) {
      setStatus(manageRoomErrorMessage(error, telegram, localization, true));
    } finally {
      startButton.disabled = false;
      confirmStartButton.disabled = false;
      cancelStartButton.disabled = false;
    }
  });
}

async function refreshRoom(roomId, telegram, localization) {
  const room = await getRoom(roomId, telegram?.initData);
  await renderRoomDetails(room, localization, telegram?.initData);
}

function manageRoomErrorMessage(error, telegram, localization, isStartingSanta) {
  if ([401, 404, 503].includes(error.status) || error instanceof TypeError) {
    return roomErrorMessage(error, telegram, localization);
  }
  if (isStartingSanta && error.status === 409) {
    return localization.santaAlreadyStarted;
  }
  if (isStartingSanta && error.status === 400) {
    return localization.santaNotEnoughParticipants;
  }
  return localization.statusRoomManageError;
}
