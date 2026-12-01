import { getImage } from "../api/user.js";

const imageObjectUrls = new Set();
let profileCards;

export async function initializeProfileCards(localization) {
  const response = await fetch(new URL("../views/profile-card.html", import.meta.url));
  if (!response.ok) {
    throw new Error(`Could not load profile card template (${response.status}).`);
  }

  const templateDocument = new DOMParser().parseFromString(await response.text(), "text/html");
  const template = templateDocument.querySelector("#profile-card-template");
  if (!(template instanceof HTMLTemplateElement)) {
    throw new Error("The profile card template is missing or invalid.");
  }

  profileCards = {};
  const container = document.querySelector("#profile-cards");
  container.replaceChildren();

  for (const [key, titleKey, wishesTitleKey] of [
    ["me", "myProfileTitle", "myWishesTitle"],
    ["target", "myTargetTitle", "targetWishesTitle"],
  ]) {
    const card = template.content.firstElementChild.cloneNode(true);
    card.dataset.profileCard = key;
    card.querySelector("[data-profile-title]").textContent = localization[titleKey];
    card.querySelector("[data-profile-wishes-title]").textContent = localization[wishesTitleKey];

    for (const element of card.querySelectorAll("[data-i18n]")) {
      element.textContent = localization[element.dataset.i18n];
    }
    for (const element of card.querySelectorAll("[data-i18n-placeholder]")) {
      element.placeholder = localization[element.dataset.i18nPlaceholder];
    }

    if (key === "me") {
      const messageId = "profile-me-message";
      const imagesId = "profile-me-images";
      card.querySelector("[data-profile-message]").id = messageId;
      card.querySelector("[data-profile-message-label]").htmlFor = messageId;
      card.querySelector("[data-profile-images]").id = imagesId;
      card.querySelector("[data-profile-image-label]").htmlFor = imagesId;
    } else {
      card.querySelector("[data-profile-read-only]").remove();
      card.querySelector("[data-profile-wish-form]").remove();
    }
    profileCards[key] = card;
    container.append(card);
  }
}

export function showRoomDetailsView() {
  document.querySelector("#room-details").hidden = false;
}

export async function renderRoomDetails(room, localization, initData) {
  revokeWishImageUrls();
  renderRoomHeader(room);
  renderAdminPanel(room, localization);
  renderProfiles(room);
  renderRoomMetadata(room, localization);
  renderParticipants(room, localization);

  const myWishesFailed = await renderMyWishes(room, localization, initData);
  const targetWishesFailed = await renderTargetWishes(room, localization, initData);
  return myWishesFailed || targetWishesFailed;
}

function revokeWishImageUrls() {
  for (const objectUrl of imageObjectUrls) {
    URL.revokeObjectURL(objectUrl);
  }
  imageObjectUrls.clear();
}

function renderRoomHeader(room) {
  document.querySelector("#room-title").textContent = room.title;
  document.querySelector("#room-description").textContent = room.description;
  document.querySelector("#room-participant-count").textContent = String(room.participants.length);
}

function renderAdminPanel(room, localization) {
  const adminPanel = document.querySelector("#room-admin-panel");
  adminPanel.hidden = !room.isAdmin;
  if (!room.isAdmin) {
    return;
  }

  const exclusionsButton = document.querySelector("#manage-exclusions-button");
  const exclusionsSection = document.querySelector("#room-admin-exclusions");
  const exclusionsSectionIsOpen = !exclusionsSection.hidden;
  renderExcludedPairs(room, localization);
  exclusionsSection.hidden = !exclusionsSectionIsOpen;
  exclusionsButton.hidden = exclusionsSectionIsOpen;
  const form = document.querySelector("#room-edit-form");
  const editButton = document.querySelector("#edit-room-button");
  form.elements.title.defaultValue = room.title;
  form.elements.description.defaultValue = room.description;
  form.elements.title.value = room.title;
  form.elements.description.value = room.description;
  form.hidden = true;
  editButton.hidden = false;

  const startButton = document.querySelector("#start-santa-button");
  const startConfirmation = document.querySelector("#start-santa-confirmation");
  const notEnoughParticipants = document.querySelector("#start-santa-note");
  const alreadyStarted = document.querySelector("#santa-started-note");
  startButton.hidden = room.drawStarted;
  startButton.disabled = room.participants.length < 2;
  startConfirmation.hidden = true;
  notEnoughParticipants.hidden = room.drawStarted || room.participants.length >= 2;
  alreadyStarted.hidden = !room.drawStarted;
}

function renderExcludedPairs(room, localization) {
  const form = document.querySelector("#excluded-pair-form");
  const firstSelect = form.elements.firstParticipant;
  const secondSelect = form.elements.secondParticipant;
  const pairsList = document.querySelector("#excluded-pairs-list");
  const emptyMessage = document.querySelector("#excluded-pairs-empty");

  for (const select of [firstSelect, secondSelect]) {
    const previousValue = select.value;
    select.replaceChildren();
    for (const participant of room.participants) {
      const option = document.createElement("option");
      option.value = String(participant.telegramUserId);
      option.textContent = participant.name;
      select.append(option);
    }
    if (room.participants.some(participant => String(participant.telegramUserId) === previousValue)) {
      select.value = previousValue;
    }
    select.disabled = room.drawStarted || room.participants.length < 2;
  }

  form.querySelector('[type="submit"]').disabled =
    room.drawStarted || room.participants.length < 2;
  pairsList.replaceChildren();
  for (const pair of room.excludedPairs ?? []) {
    const item = document.createElement("li");
    item.className = "excluded-pair-item";

    const names = document.createElement("span");
    names.textContent = `${pair.firstParticipantName} ↔ ${pair.secondParticipantName}`;
    item.append(names);

    const removeButton = document.createElement("button");
    removeButton.className = "excluded-pair-remove";
    removeButton.type = "button";
    removeButton.textContent = "×";
    removeButton.setAttribute("aria-label", localization.removeExcludedPair);
    removeButton.dataset.removeExcludedPair = "";
    removeButton.dataset.firstParticipantId = String(pair.firstParticipantId);
    removeButton.dataset.secondParticipantId = String(pair.secondParticipantId);
    removeButton.disabled = room.drawStarted;
    item.append(removeButton);
    pairsList.append(item);
  }

  emptyMessage.hidden = pairsList.childElementCount > 0;
  emptyMessage.textContent = localization.excludedPairsEmpty;
}

function renderProfiles(room) {
  renderProfile(profileCards.me, room.me);
  profileCards.target.hidden = !room.myTarget;
  if (room.myTarget) {
    renderProfile(profileCards.target, room.myTarget);
  }
}

function renderRoomMetadata(room, localization) {
  const metadata = document.querySelector("#room-details-meta");
  metadata.replaceChildren();
  if (room.isAdmin) {
    metadata.append(createBadge(localization.admin));
  }
  if (room.drawStarted) {
    metadata.append(createBadge(localization.drawComplete, "drawn"));
  }
}

function renderParticipants(room, localization) {
  const participants = document.querySelector("#participants-list");
  participants.replaceChildren();
  for (const participant of room.participants) {
    const item = document.createElement("li");
    item.className = "participant-item";

    const info = document.createElement("div");
    info.className = "participant-info";
    const name = document.createElement("span");
    name.textContent = participant.name;
    info.append(name);

    if (participant.isMe) {
      info.append(createBadge(localization.you));
    }

    if (participant.isAdmin) {
      info.append(createBadge(localization.admin));
    }
    item.append(info);

    if (room.isAdmin && !room.drawStarted && !participant.isAdmin) {
      const removeButton = document.createElement("button");
      removeButton.className = "participant-remove";
      removeButton.type = "button";
      removeButton.textContent = "×";
      removeButton.setAttribute("aria-label", `${localization.removeParticipant}: ${participant.name}`);
      removeButton.dataset.removeParticipant = "";
      removeButton.dataset.participantTelegramUserId = String(participant.telegramUserId);
      item.append(removeButton);

      const confirmation = document.createElement("div");
      confirmation.className = "participant-remove-confirmation";
      confirmation.hidden = true;

      const message = document.createElement("p");
      message.textContent = localization.confirmRemoveParticipant.replace(
        "{0}",
        participant.name,
      );

      const actions = document.createElement("div");
      actions.className = "participant-remove-actions";

      const confirmButton = document.createElement("button");
      confirmButton.className = "participant-remove-confirm-button";
      confirmButton.type = "button";
      confirmButton.textContent = localization.removeParticipant;
      confirmButton.dataset.confirmRemoveParticipant = "";
      confirmButton.dataset.participantTelegramUserId = String(participant.telegramUserId);

      const cancelButton = document.createElement("button");
      cancelButton.className = "text-button";
      cancelButton.type = "button";
      cancelButton.textContent = localization.cancel;
      cancelButton.dataset.cancelRemoveParticipant = "";

      actions.append(confirmButton, cancelButton);
      confirmation.append(message, actions);
      item.append(confirmation);
    }

    participants.append(item);
  }
}

async function renderMyWishes(room, localization, initData) {
  const myCard = profileCards.me;
  const wishes = myCard.querySelector("[data-profile-wishes-list]");
  const emptyWishes = myCard.querySelector("[data-profile-empty]");
  const wishForm = myCard.querySelector("[data-profile-wish-form]");
  const readOnlyMessage = myCard.querySelector("[data-profile-read-only]");
  emptyWishes.textContent = localization.wishesEmpty;
  emptyWishes.hidden = room.me.wishes.length > 0;
  wishForm.hidden = !room.canManageWishes;
  readOnlyMessage.textContent = localization.wishesReadOnly;
  readOnlyMessage.hidden = room.canManageWishes;

  return renderWishes(
    wishes,
    emptyWishes,
    room.me.wishes,
    localization.wishesEmpty,
    initData,
    localization,
    room.canManageWishes,
  );
}

async function renderTargetWishes(room, localization, initData) {
  const targetWishes = profileCards.target.querySelector("[data-profile-wishes-list]");
  const targetWishesEmpty = profileCards.target.querySelector("[data-profile-empty]");
  if (!room.myTarget) {
    targetWishes.replaceChildren();
    targetWishesEmpty.hidden = true;
    return false;
  }

  return renderWishes(
    targetWishes,
    targetWishesEmpty,
    room.myTarget.wishes,
    localization.targetWishesEmpty,
    initData,
    localization,
  );
}

async function renderWishes(
  list,
  emptyMessage,
  wishItems,
  noWishesText,
  initData,
  localization,
  canRemove = false,
) {
  list.replaceChildren();
  emptyMessage.textContent = noWishesText;
  emptyMessage.hidden = wishItems.length > 0;

  let imageLoadFailed = false;
  for (const [wishIndex, wish] of wishItems.entries()) {
    const item = document.createElement("li");
    item.className = "wish-item";

    if (wish.message) {
      const message = document.createElement("p");
      message.className = "wish-message";
      message.textContent = wish.message;
      item.append(message);
    }

    for (const [imageIndex, fileId] of wish.imageIds.entries()) {
      const image = document.createElement("img");
      image.className = "wish-image";
      image.alt = `${localization.wishImageAlt} ${imageIndex + 1}`;
      item.append(image);

      try {
        const blob = await getImage(fileId, initData);
        const objectUrl = URL.createObjectURL(blob);
        imageObjectUrls.add(objectUrl);
        image.src = objectUrl;
      } catch {
        imageLoadFailed = true;
        image.alt = localization.statusWishImageError;
      }
    }

    if (canRemove) {
      const removeButton = document.createElement("button");
      removeButton.className = "text-button";
      removeButton.type = "button";
      removeButton.textContent = localization.removeWishButton;
      removeButton.setAttribute("aria-label", `${localization.removeWishButton}: ${wish.message ?? localization.wishImageAlt}`);
      removeButton.dataset.wishIndex = String(wishIndex);
      item.append(removeButton);
    }
    list.append(item);
  }

  return imageLoadFailed;
}

function renderUsername(container, value, username) {
  if (username) {
    value.textContent = `@${username}`;
    container.hidden = false;
  } else {
    value.textContent = "";
    container.hidden = true;
  }
}

function renderProfile(card, profile) {
  card.querySelector("[data-profile-name]").textContent = profile.name;
  renderUsername(
    card.querySelector("[data-profile-username]"),
    card.querySelector("[data-profile-username-value]"),
    profile.username,
  );
}

function createBadge(label, modifier = "") {
  const badge = document.createElement("span");
  badge.className = modifier ? `room-badge ${modifier}` : "room-badge";
  badge.textContent = label;
  return badge;
}
