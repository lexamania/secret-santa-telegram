const detailsSection = document.querySelector("#room-details");
const roomsSection = document.querySelector("#rooms-section");
const welcomeSection = document.querySelector(".welcome");

export function showRoomDetailsView() {
  welcomeSection.hidden = true;
  roomsSection.hidden = true;
  detailsSection.hidden = false;
}

export function renderRoomDetails(room, localization) {
  document.querySelector("#room-title").textContent = room.title;
  document.querySelector("#room-description").textContent = room.description;
  document.querySelector("#room-participant-count").textContent = String(room.participants.length);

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

    if (participant.isAdmin) {
      item.append(createBadge(localization.admin));
    }

    participants.append(item);
  }
}

function createBadge(label, modifier = "") {
  const badge = document.createElement("span");
  badge.className = modifier ? `room-badge ${modifier}` : "room-badge";
  badge.textContent = label;
  return badge;
}
