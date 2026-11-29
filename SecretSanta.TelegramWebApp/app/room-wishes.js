import { getRoom } from "../api/rooms.js";
import { addWish, removeWish } from "../api/user.js";
import { renderRoomDetails } from "./room-details.js";
import { setStatus, wishErrorMessage } from "./status.js";

export function initializeWishControls(roomId, telegram, localization) {
  let mutationInProgress = false;
  const myCard = document.querySelector('[data-profile-card="me"]');
  const form = myCard.querySelector("[data-profile-wish-form]");
  const wishesList = myCard.querySelector("[data-profile-wishes-list]");

  form.addEventListener("submit", async event => {
    event.preventDefault();
    if (mutationInProgress) {
      return;
    }

    const submitButton = form.querySelector('button[type="submit"]');
    const message = form.elements.message.value.trim();
    const images = Array.from(form.querySelector("[data-profile-images]").files);

    if (!message && images.length === 0) {
      setStatus(localization.statusWishError);
      return;
    }

    mutationInProgress = true;
    submitButton.disabled = true;
    setStatus(localization.statusSavingWish);
    try {
      await addWish(roomId, telegram?.initData, message, images);
      form.reset();
      const room = await getRoom(roomId, telegram?.initData);
      const imageLoadFailed = await renderRoomDetails(room, localization, telegram?.initData);
      const addedStatus = images.length > 0
        ? localization.statusWishImageAdded
        : localization.statusWishAdded;
      setStatus(imageLoadFailed ? localization.statusWishImageError : addedStatus);
    } catch (error) {
      setStatus(wishErrorMessage(error, localization));
    } finally {
      submitButton.disabled = false;
      mutationInProgress = false;
    }
  });

  wishesList.addEventListener("click", async event => {
    const removeButton = event.target.closest("[data-wish-index]");
    if (!removeButton || mutationInProgress) {
      return;
    }

    mutationInProgress = true;
    removeButton.disabled = true;
    try {
      await removeWish(
        roomId,
        telegram?.initData,
        Number(removeButton.dataset.wishIndex),
      );
      const room = await getRoom(roomId, telegram?.initData);
      const imageLoadFailed = await renderRoomDetails(room, localization, telegram?.initData);
      setStatus(imageLoadFailed
        ? localization.statusWishImageError
        : localization.statusWishRemoved);
    } catch (error) {
      setStatus(wishErrorMessage(error, localization));
      removeButton.disabled = false;
    } finally {
      mutationInProgress = false;
    }
  });
}
