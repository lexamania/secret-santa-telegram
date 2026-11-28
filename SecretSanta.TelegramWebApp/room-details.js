import { getWishImage } from "./api.js";

const detailsSection = document.querySelector("#room-details");
const roomsSection = document.querySelector("#rooms-section");
const welcomeSection = document.querySelector(".welcome");
const imageObjectUrls = new Set();

export function showRoomDetailsView() {
  welcomeSection.hidden = true;
  roomsSection.hidden = true;
  detailsSection.hidden = false;
}

export async function renderRoomDetails(room, localization, roomId, initData) {
  for (const objectUrl of imageObjectUrls) {
    URL.revokeObjectURL(objectUrl);
  }
  imageObjectUrls.clear();

  document.querySelector("#room-title").textContent = room.title;
  document.querySelector("#room-description").textContent = room.description;
  document.querySelector("#room-participant-count").textContent = String(room.participants.length);
  document.querySelector("#my-profile-name").textContent = room.me.name;

  const username = document.querySelector("#my-profile-username");
  const usernameValue = document.querySelector("#my-profile-username-value");
  if (room.me.username) {
    usernameValue.textContent = `@${room.me.username}`;
    username.hidden = false;
  } else {
    usernameValue.textContent = "";
    username.hidden = true;
  }

  const metadata = document.querySelector("#room-details-meta");
  metadata.replaceChildren();
  if (room.isAdmin) {
    metadata.append(createBadge(localization.admin));
  }
  if (room.drawStarted) {
    metadata.append(createBadge(localization.drawComplete, "drawn"));
  }

  const participants = document.querySelector("#participants-list");
  participants.replaceChildren();
  for (const participant of room.participants) {
    const item = document.createElement("li");
    item.className = "participant-item";

    const name = document.createElement("span");
    name.textContent = participant.name;
    item.append(name);

    if (participant.isMe) {
      item.append(createBadge(localization.you));
    }

    if (participant.isAdmin) {
      item.append(createBadge(localization.admin));
    }

    participants.append(item);
  }

  const wishes = document.querySelector("#wishes-list");
  const emptyWishes = document.querySelector("#wishes-empty");
  const wishForm = document.querySelector("#wish-form");
  const readOnlyMessage = document.querySelector("#wishes-read-only");
  wishes.replaceChildren();
  emptyWishes.textContent = localization.wishesEmpty;
  emptyWishes.hidden = room.me.wishes.length > 0;
  wishForm.hidden = !room.canManageWishes;
  readOnlyMessage.textContent = localization.wishesReadOnly;
  readOnlyMessage.hidden = room.canManageWishes;

  let imageLoadFailed = false;
  for (const [wishIndex, wish] of room.me.wishes.entries()) {
    const item = document.createElement("li");
    item.className = "wish-item";

    if (wish.message) {
      const message = document.createElement("p");
      message.className = "wish-message";
      message.textContent = wish.message;
      item.append(message);
    }

    for (let imageIndex = 0; imageIndex < wish.imageCount; imageIndex += 1) {
      const image = document.createElement("img");
      image.className = "wish-image";
      image.alt = `${localization.wishImageAlt} ${imageIndex + 1}`;
      item.append(image);

      try {
        const blob = await getWishImage(roomId, wishIndex, imageIndex, initData);
        const objectUrl = URL.createObjectURL(blob);
        imageObjectUrls.add(objectUrl);
        image.src = objectUrl;
      } catch {
        imageLoadFailed = true;
        image.alt = localization.statusWishImageError;
      }
    }

    if (room.canManageWishes) {
      const removeButton = document.createElement("button");
      removeButton.className = "text-button";
      removeButton.type = "button";
      removeButton.textContent = localization.removeWishButton;
      removeButton.setAttribute("aria-label", `${localization.removeWishButton}: ${wish.message ?? localization.wishImageAlt}`);
      removeButton.dataset.wishIndex = String(wishIndex);
      item.append(removeButton);
    }
    wishes.append(item);
  }

  return imageLoadFailed;
}

function createBadge(label, modifier = "") {
  const badge = document.createElement("span");
  badge.className = modifier ? `room-badge ${modifier}` : "room-badge";
  badge.textContent = label;
  return badge;
}
