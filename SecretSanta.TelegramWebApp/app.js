import {
  addWish,
  getLocalization,
  getRoom,
  getRooms,
  removeWish,
} from "./api.js";
import { initializeTelegram } from "./telegram.js";
import { renderRooms } from "./rooms.js";
import {
  initializeProfileCards,
  renderRoomDetails,
  showRoomDetailsView,
} from "./room-details.js";

const statusMessage = document.querySelector("#app-status");

function applyLocalization(localization) {
  document.documentElement.lang = localization.language;
  document.title = localization.brand;
  document.querySelector('meta[name="description"]').content = localization.welcomeCopy;
  document.querySelector(".brand").setAttribute("aria-label", localization.brandHome);

  for (const element of document.querySelectorAll("[data-i18n]")) {
    element.textContent = localization[element.dataset.i18n];
  }
  for (const element of document.querySelectorAll("[data-i18n-placeholder]")) {
    element.placeholder = localization[element.dataset.i18nPlaceholder];
  }
}

function setStatus(message) {
  statusMessage.textContent = message;
}

function statusForWishError(error, localization) {
  if (error.status === 401) {
    return localization.statusInvalidTelegram;
  }
  if (error instanceof TypeError) {
    return localization.statusConnectionError;
  }
  return localization.statusWishError;
}

async function startApp() {
  const telegram = initializeTelegram();
  let localization;

  try {
    const language = telegram?.initDataUnsafe?.user?.language_code ?? navigator.language;
    localization = await getLocalization(language);
    applyLocalization(localization);
    setStatus(localization.statusInitializing);
  } catch {
    setStatus("Не вдалося завантажити переклади. Перевірте підключення та спробуйте ще раз.");
    return;
  }

  const roomId = new URLSearchParams(location.search).get("room");
  if (roomId) {
    let wishMutationInProgress = false;
    try {
      await initializeProfileCards(localization);
    } catch {
      setStatus(localization.statusRoomError);
      return;
    }

    showRoomDetailsView();
    setStatus(localization.statusLoadingRoom);

    try {
      const room = await getRoom(roomId, telegram?.initData);
      const imageLoadFailed = await renderRoomDetails(
        room,
        localization,
        telegram?.initData,
      );
      setStatus(imageLoadFailed
        ? localization.statusWishImageError
        : localization.statusRoomReady);
    } catch (error) {
      if (error.status === 401) {
        setStatus(telegram?.initData
          ? localization.statusInvalidTelegram
          : localization.statusOpenInTelegram);
      } else if (error.status === 404) {
        setStatus(localization.statusRoomNotFound);
      } else if (error.status === 503) {
        setStatus(localization.statusServerNotConfigured);
      } else if (error instanceof TypeError) {
        setStatus(localization.statusConnectionError);
      } else {
        setStatus(localization.statusRoomError);
      }
    }

    document.querySelector('[data-profile-card="me"] [data-profile-wish-form]')
      .addEventListener("submit", async event => {
        event.preventDefault();
        if (wishMutationInProgress) {
          return;
        }

        const form = event.currentTarget;
        const submitButton = form.querySelector('button[type="submit"]');
        const message = form.elements.message.value.trim();
        const images = Array.from(form.querySelector("[data-profile-images]").files);

        if (!message && images.length === 0) {
          setStatus(localization.statusWishError);
          return;
        }

        wishMutationInProgress = true;
        submitButton.disabled = true;
        setStatus(localization.statusSavingWish);
        try {
          await addWish(roomId, telegram?.initData, message, images);
          form.reset();
          const updatedRoom = await getRoom(roomId, telegram?.initData);
          const imageLoadFailed = await renderRoomDetails(
            updatedRoom,
            localization,
            telegram?.initData,
          );
          const addedStatus = images.length > 0
            ? localization.statusWishImageAdded
            : localization.statusWishAdded;
          setStatus(imageLoadFailed ? localization.statusWishImageError : addedStatus);
        } catch (error) {
          setStatus(statusForWishError(error, localization));
        } finally {
          submitButton.disabled = false;
          wishMutationInProgress = false;
        }
      });

    document.querySelector('[data-profile-card="me"] [data-profile-wishes-list]')
      .addEventListener("click", async event => {
        const removeButton = event.target.closest("[data-wish-index]");
        if (!removeButton || wishMutationInProgress) {
          return;
        }

        wishMutationInProgress = true;
        removeButton.disabled = true;
        try {
          await removeWish(
            roomId,
            telegram?.initData,
            Number(removeButton.dataset.wishIndex),
          );
          const updatedRoom = await getRoom(roomId, telegram?.initData);
          const imageLoadFailed = await renderRoomDetails(updatedRoom, localization, telegram?.initData);
          setStatus(imageLoadFailed
            ? localization.statusWishImageError
            : localization.statusWishRemoved);
        } catch (error) {
          setStatus(statusForWishError(error, localization));
          removeButton.disabled = false;
        } finally {
          wishMutationInProgress = false;
        }
      });
    return;
  }

  setStatus(localization.statusLoadingRooms);

  try {
    const rooms = await getRooms(telegram?.initData);
    renderRooms(rooms, localization);
    setStatus(rooms.length
      ? localization.statusRoomsReady
      : localization.statusNoRooms);
  } catch (error) {
    if (error.status === 401) {
      setStatus(telegram?.initData
        ? localization.statusInvalidTelegram
        : localization.statusOpenInTelegram);
    } else if (error.status === 503) {
      setStatus(localization.statusServerNotConfigured);
    } else if (error instanceof TypeError) {
      setStatus(localization.statusConnectionError);
    } else {
      setStatus(localization.statusRoomsError);
    }
  }
}

void startApp();
