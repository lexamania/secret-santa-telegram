import { createRoom, deleteRoom, getRooms, joinRoom, searchRoom } from "../api/rooms.js";
import { renderRooms } from "./rooms.js";
import { roomsErrorMessage, setStatus } from "./status.js";

const boundRoomLists = new WeakSet();
const boundSearchInputs = new WeakSet();
const boundCreateRoomButtons = new WeakSet();
let roomSearchTimer;

export async function showRoomsPage(telegram, localization) {
  bindRoomSearch(telegram, localization);
  bindCreateRoomButton(telegram, localization);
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

function bindCreateRoomButton(telegram, localization) {
  const button = document.querySelector("#create-room-toggle");
  if (!button || boundCreateRoomButtons.has(button)) {
    return;
  }
  boundCreateRoomButtons.add(button);
  button.addEventListener("click", () => {
    let card = document.querySelector(".room-create-card");
    if (!card) {
      card = createRoomCard(telegram, localization, button);
      document.querySelector("#rooms-list").prepend(card);
    }
    card.querySelector('[name="title"]').focus();
  });
}

function createRoomCard(telegram, localization, createButton) {
  const card = document.createElement("article");
  card.className = "room-card room-create-card";

  const heading = document.createElement("h3");
  heading.textContent = localization.createRoomTitle;

  const form = document.createElement("form");
  form.className = "room-create-form";

  appendRoomField(form, "title", localization.roomTitleLabel, "input");
  appendRoomField(form, "description", localization.roomDescriptionLabel, "textarea");
  appendRoomField(form, "adminName", localization.adminRoomNameLabel, "input");

  const actions = document.createElement("div");
  actions.className = "room-create-actions";

  const submitButton = document.createElement("button");
  submitButton.className = "room-create-submit";
  submitButton.type = "submit";
  submitButton.textContent = localization.createRoomButton;

  const cancelButton = document.createElement("button");
  cancelButton.className = "room-create-cancel";
  cancelButton.type = "button";
  cancelButton.textContent = localization.cancel;
  cancelButton.addEventListener("click", () => {
    card.remove();
    createButton.focus();
  });

  actions.append(submitButton, cancelButton);
  form.append(actions);
  card.append(heading, form);

  form.addEventListener("submit", async (event) => {
    event.preventDefault();
    const values = new FormData(form);
    submitButton.disabled = true;
    cancelButton.disabled = true;
    setStatus(localization.statusCreatingRoom);

    try {
      await createRoom(
        values.get("title").trim(),
        values.get("description").trim(),
        values.get("adminName").trim(),
        telegram?.initData,
      );
      card.remove();
      await showRoomsPage(telegram, localization);
      setStatus(localization.statusRoomCreated);
    } catch (error) {
      setStatus([401, 503].includes(error.status)
        ? roomsErrorMessage(error, telegram, localization)
        : error instanceof TypeError
          ? localization.statusConnectionError
          : localization.statusRoomCreateError);
      submitButton.disabled = false;
      cancelButton.disabled = false;
      form.querySelector('[name="title"]').focus();
    }
  });

  return card;
}

function appendRoomField(form, name, labelText, elementName) {
  const fieldId = `room-create-${name}`;
  const label = document.createElement("label");
  label.htmlFor = fieldId;
  label.textContent = labelText;

  const field = document.createElement(elementName);
  field.id = fieldId;
  field.name = name;
  field.maxLength = 4096;
  field.required = true;
  if (elementName === "textarea") {
    field.rows = 3;
  } else {
    field.type = "text";
    field.autocomplete = name === "adminName" ? "name" : "off";
  }

  form.append(label, field);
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

function bindRoomSearch(telegram, localization) {
  const input = document.querySelector("#room-search-input");
  if (!input || boundSearchInputs.has(input)) {
    return;
  }
  boundSearchInputs.add(input);

  input.addEventListener("input", () => {
    window.clearTimeout(roomSearchTimer);
    const query = input.value.trim();
    if (!query) {
      void showRoomsPage(telegram, localization);
      return;
    }
    roomSearchTimer = window.setTimeout(() => {
      void performRoomSearch(query, telegram, localization);
    }, 250);
  });

  input.addEventListener("search", () => {
    if (!input.value) {
      void showRoomsPage(telegram, localization);
    }
  });
}

async function performRoomSearch(query, telegram, localization) {
  const roomId = extractRoomId(query);
  if (!roomId) {
    setStatus(localization.roomSearchInvalid);
    return;
  }

  setStatus(localization.statusLoadingRoom);
  try {
    const room = await searchRoom(roomId, telegram?.initData);
    renderSearchRoom(room, telegram, localization);
    setStatus(localization.statusRoomReady);
  } catch (error) {
    setStatus(error.status === 404
      ? localization.statusRoomNotFound
      : localization.statusRoomError);
  }
}

function extractRoomId(query) {
  const guid = /[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}/i;
  const direct = query.match(guid);
  if (direct) return direct[0];

  try {
    const url = new URL(query);
    const start = url.searchParams.get("start") ?? url.searchParams.get("room");
    return start && /^[0-9a-f-]{36}$/i.test(start) ? start : null;
  } catch {
    return /^[0-9a-f-]{36}$/i.test(query) ? query : null;
  }
}

function renderSearchRoom(room, telegram, localization) {
  const roomsList = document.querySelector("#rooms-list");
  const emptyRooms = document.querySelector("#empty-rooms");
  const roomCount = document.querySelector("#room-count");
  roomsList.replaceChildren(emptyRooms);
  emptyRooms.hidden = true;
  roomCount.textContent = "1";
  roomCount.setAttribute("aria-label", `1 ${localization.roomsCountOne}`);

  const card = document.createElement("article");
  card.className = "room-card room-card-search";
  card.dataset.roomId = room.id;

  const content = document.createElement(room.isParticipant ? "a" : "div");
  content.className = "room-card-link";
  if (room.isParticipant) {
    content.href = `?room=${encodeURIComponent(room.id)}`;
  }

  const header = document.createElement("div");
  header.className = "room-card-header";
  const title = document.createElement("h3");
  title.textContent = room.title;
  header.append(title);
  content.append(header);

  if (room.description) {
    const description = document.createElement("p");
    description.className = "room-description";
    description.textContent = room.description;
    content.append(description);
  }

  const metadata = document.createElement("div");
  metadata.className = "room-meta";
  metadata.append(createSearchBadge(`${room.participantCount} ${getSearchCountLabel(room.participantCount, localization)}`));
  if (room.isAdmin) metadata.append(createSearchBadge(localization.admin));
  if (room.drawStarted) metadata.append(createSearchBadge(localization.drawComplete, "drawn"));
  content.append(metadata);
  card.append(content);

  if (!room.isParticipant) {
    const confirmation = document.createElement("div");
    confirmation.className = "room-search-confirmation";

    const question = document.createElement("p");
    question.textContent = localization.joinRoomQuestion;

    const form = document.createElement("form");
    form.className = "room-search-join-form";
    const input = document.createElement("input");
    input.type = "text";
    input.required = true;
    input.maxLength = 4096;
    input.name = "roomName";
    input.placeholder = localization.joinRoomNamePlaceholder;

    const joinButton = document.createElement("button");
    joinButton.type = "submit";
    joinButton.className = "room-search-join-button";
    joinButton.textContent = localization.joinRoom;

    form.append(input, joinButton);
    confirmation.append(question, form);
    card.append(confirmation);

    card.addEventListener("click", (event) => {
      if (event.target.closest("form") || event.target.closest("button")) return;
      card.classList.toggle("room-card-joining");
      if (card.classList.contains("room-card-joining")) input.focus();
    });

    form.addEventListener("submit", async (event) => {
      event.preventDefault();
      joinButton.disabled = true;
      try {
        await joinRoom(room.id, input.value, telegram?.initData);
        const searchInput = document.querySelector("#room-search-input");
        if (searchInput) searchInput.value = "";
        await showRoomsPage(telegram, localization);
        setStatus(localization.statusRoomJoined);
      } catch (error) {
        setStatus(error.status === 409
          ? localization.statusRoomAlreadyParticipant
          : localization.statusRoomJoinError);
        joinButton.disabled = false;
      }
    });
  }

  roomsList.append(card);
}

function createSearchBadge(label, modifier = "") {
  const badge = document.createElement("span");
  badge.className = modifier ? `room-badge ${modifier}` : "room-badge";
  badge.textContent = label;
  return badge;
}

function getSearchCountLabel(count, localization) {
  const pluralCategory = new Intl.PluralRules(localization.language).select(count);
  return localization[`participantsCount${pluralCategory[0].toUpperCase()}${pluralCategory.slice(1)}`];
}

function manageRoomErrorMessage(error, telegram, localization) {
  if ([401, 404, 503].includes(error.status) || error instanceof TypeError) {
    return roomsErrorMessage(error, telegram, localization);
  }
  return localization.statusRoomManageError;
}
