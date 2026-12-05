export function renderRooms(rooms, localization) {
  const roomsList = document.querySelector("#rooms-list");
  const roomCount = document.querySelector("#room-count");
  const emptyRooms = document.querySelector("#empty-rooms");

  roomsList.replaceChildren(emptyRooms);
  emptyRooms.hidden = rooms.length > 0;
  roomCount.textContent = String(rooms.length);
  roomCount.setAttribute(
    "aria-label",
    `${rooms.length} ${getCountLabel(rooms.length, localization, "roomsCount")}`,
  );
  if (rooms.length === 0) {
    return;
  }

  for (const room of rooms) {
    const card = document.createElement("article");
    card.className = "room-card";
    card.dataset.roomId = room.id;

    const link = document.createElement("a");
    link.className = "room-card-link";
    link.href = `?room=${encodeURIComponent(room.id)}`;

    const header = document.createElement("div");
    header.className = "room-card-header";
    const title = document.createElement("h3");
    title.textContent = room.title;
    header.append(title);
    link.append(header);

    if (room.description) {
      const description = document.createElement("p");
      description.className = "room-description";
      description.textContent = room.description;
      link.append(description);
    }

    const metadata = document.createElement("div");
    metadata.className = "room-meta";
    metadata.append(createBadge(
      `${room.participantCount} ${getCountLabel(
        room.participantCount,
        localization,
        "participantsCount",
      )}`,
    ));

    if (room.isAdmin) {
      metadata.append(createBadge(localization.admin));
    }

    if (room.drawStarted) {
      metadata.append(createBadge(localization.drawComplete, "drawn"));
    }

    link.append(metadata);
    card.append(link);
    if (room.isAdmin) {
      card.append(createDeleteButton(localization));
      card.append(createDeleteConfirmation(localization));
    }
    roomsList.append(card);
  }
}

function createDeleteButton(localization) {
  const deleteButton = document.createElement("button");
  deleteButton.className = "room-delete-button";
  deleteButton.type = "button";
  deleteButton.dataset.roomAction = "delete";
  deleteButton.setAttribute("aria-label", localization.removeRoom);
  deleteButton.title = localization.removeRoom;
  const icon = document.createElementNS("http://www.w3.org/2000/svg", "svg");
  icon.setAttribute("viewBox", "0 0 24 24");
  icon.setAttribute("aria-hidden", "true");
  icon.setAttribute("focusable", "false");
  icon.classList.add("room-delete-icon");

  const paths = [
    "M4 7h16",
    "M10 11v6",
    "M14 11v6",
    "M5 7l1 14h12l1-14",
    "M9 7V4h6v3",
  ];
  for (const pathData of paths) {
    const path = document.createElementNS("http://www.w3.org/2000/svg", "path");
    path.setAttribute("d", pathData);
    icon.append(path);
  }
  deleteButton.append(icon);
  return deleteButton;
}

function createDeleteConfirmation(localization) {
  const confirmation = document.createElement("div");
  confirmation.className = "room-delete-confirmation";
  confirmation.hidden = true;

  const message = document.createElement("p");
  message.textContent = localization.confirmRemoveRoom;

  const actions = document.createElement("div");
  actions.className = "room-delete-confirmation-actions";

  const cancelButton = document.createElement("button");
  cancelButton.className = "text-button";
  cancelButton.type = "button";
  cancelButton.dataset.roomAction = "cancel-delete";
  cancelButton.textContent = localization.cancel;

  const confirmButton = document.createElement("button");
  confirmButton.className = "room-delete-confirm-button";
  confirmButton.type = "button";
  confirmButton.dataset.roomAction = "confirm-delete";
  confirmButton.textContent = localization.removeRoom;

  actions.append(confirmButton, cancelButton);
  confirmation.append(message, actions);
  return confirmation;
}

function getCountLabel(count, localization, keyPrefix) {
  const pluralCategory = new Intl.PluralRules(localization.language).select(count);
  return localization[`${keyPrefix}${pluralCategory[0].toUpperCase()}${pluralCategory.slice(1)}`];
}

function createBadge(label, modifier = "") {
  const badge = document.createElement("span");
  badge.className = modifier ? `room-badge ${modifier}` : "room-badge";
  badge.textContent = label;
  return badge;
}
