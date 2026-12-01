import {
    addExcludedPair,
    getRoom,
    removeExcludedPair,
    removeParticipant,
    startSanta,
    updateRoom,
} from "../api/rooms.js";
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
  const exclusionsButton = document.querySelector("#manage-exclusions-button");
  const exclusionsSection = document.querySelector("#room-admin-exclusions");
  const backFromExclusionsButton = document.querySelector("#back-from-exclusions-button");
  const excludedPairForm = document.querySelector("#excluded-pair-form");
  const excludedPairsList = document.querySelector("#excluded-pairs-list");
  const participantsList = document.querySelector("#participants-list");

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

  exclusionsButton.addEventListener("click", () => {
    exclusionsButton.hidden = true;
    exclusionsSection.hidden = false;
    excludedPairForm.elements.firstParticipant.focus();
  });

  backFromExclusionsButton.addEventListener("click", () => {
    exclusionsSection.hidden = true;
    exclusionsButton.hidden = false;
    exclusionsButton.focus();
  });

  excludedPairForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const addButton = excludedPairForm.querySelector('[type="submit"]');
    const firstParticipantId = excludedPairForm.elements.firstParticipant.value;
    const secondParticipantId = excludedPairForm.elements.secondParticipant.value;
    if (firstParticipantId === secondParticipantId) {
      setStatus(localization.chooseDifferentParticipants);
      return;
    }
    addButton.disabled = true;
    try {
      await addExcludedPair(roomId, firstParticipantId, secondParticipantId, telegram?.initData);
      await refreshRoom(roomId, telegram, localization);
      setStatus(localization.statusExcludedPairAdded);
    } catch (error) {
      setStatus(manageRoomErrorMessage(error, telegram, localization, false));
    } finally {
      addButton.disabled = false;
    }
  });

  excludedPairsList.addEventListener("click", async (event) => {
    const removeButton = event.target.closest("[data-remove-excluded-pair]");
    if (!removeButton) {
      return;
    }

    removeButton.disabled = true;
    try {
      await removeExcludedPair(
        roomId,
        removeButton.dataset.firstParticipantId,
        removeButton.dataset.secondParticipantId,
        telegram?.initData,
      );
      await refreshRoom(roomId, telegram, localization);
      setStatus(localization.statusExcludedPairRemoved);
    } catch (error) {
      setStatus(manageRoomErrorMessage(error, telegram, localization, false));
    } finally {
      removeButton.disabled = false;
    }
  });

  participantsList.addEventListener("click", async (event) => {
    const button = event.target.closest(
      "[data-remove-participant], [data-confirm-remove-participant], [data-cancel-remove-participant]",
    );
    if (!button) {
      return;
    }

    const item = button.closest(".participant-item");
    if (button.hasAttribute("data-remove-participant")) {
      item.classList.add("participant-item-confirming-remove");
      item.querySelector(".participant-info").hidden = true;
      button.hidden = true;
      const confirmation = item.querySelector(".participant-remove-confirmation");
      confirmation.hidden = false;
      confirmation.querySelector("[data-confirm-remove-participant]").focus();
      return;
    }

    if (button.hasAttribute("data-cancel-remove-participant")) {
      item.classList.remove("participant-item-confirming-remove");
      item.querySelector(".participant-info").hidden = false;
      item.querySelector("[data-remove-participant]").hidden = false;
      item.querySelector(".participant-remove-confirmation").hidden = true;
      item.querySelector("[data-remove-participant]").focus();
      return;
    }

    button.disabled = true;
    try {
      await removeParticipant(
        roomId,
        button.dataset.participantTelegramUserId,
        telegram?.initData,
      );
      await refreshRoom(roomId, telegram, localization);
      setStatus(localization.statusParticipantRemoved);
    } catch (error) {
      setStatus(error.status === 400
        ? localization.removeParticipantError
        : manageRoomErrorMessage(error, telegram, localization, false));
    } finally {
      button.disabled = false;
    }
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
  if (error.status === 409) {
    return localization.santaAlreadyStarted;
  }
  if (isStartingSanta && error.status === 400) {
    return Number(document.querySelector("#room-participant-count").textContent) < 2
      ? localization.santaNotEnoughParticipants
      : localization.santaImpossible;
  }
  return localization.statusRoomManageError;
}
