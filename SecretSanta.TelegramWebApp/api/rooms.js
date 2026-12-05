import { requestApi } from "./request.js";

export async function getRooms(initData) {
  const response = await requestApi("/api/rooms", { initData });
  const rooms = await response.json();
  if (!Array.isArray(rooms)) {
    throw new Error("The server returned an unexpected rooms response.");
  }

  return rooms;
}

export async function createRoom(title, description, adminName, initData) {
  const response = await requestApi("/api/rooms", {
    method: "POST",
    initData,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ title, description, adminName }),
  });
  return response.json();
}

export async function updateRoom(roomId, title, description, initData) {
  return requestApi(`/api/rooms/${encodeURIComponent(roomId)}`, {
    method: "PUT",
    initData,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ title, description }),
  });
}

export async function searchRoom(roomId, initData) {
  const response = await requestApi(
    `/api/rooms/search/${encodeURIComponent(roomId)}`,
    { initData },
  );
  return response.json();
}

export async function joinRoom(roomId, name, initData) {
  return requestApi(`/api/rooms/${encodeURIComponent(roomId)}/join`, {
    method: "POST",
    initData,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ name }),
  });
}

export async function removeParticipant(roomId, participantTelegramUserId, initData) {
  return requestApi(
    `/api/rooms/${encodeURIComponent(roomId)}/participants/${encodeURIComponent(participantTelegramUserId)}`,
    { method: "DELETE", initData },
  );
}

export async function deleteRoom(roomId, initData) {
  return requestApi(`/api/rooms/${encodeURIComponent(roomId)}`, {
    method: "DELETE",
    initData,
  });
}

export async function startSanta(roomId, initData) {
  return requestApi(`/api/rooms/${encodeURIComponent(roomId)}/start-santa`, {
    method: "POST",
    initData,
  });
}

export async function addExcludedPair(roomId, firstParticipantId, secondParticipantId, initData) {
  return requestApi(`/api/rooms/${encodeURIComponent(roomId)}/excluded-pairs`, {
    method: "POST",
    initData,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      firstParticipantId: Number(firstParticipantId),
      secondParticipantId: Number(secondParticipantId),
    }),
  });
}

export async function removeExcludedPair(roomId, firstParticipantId, secondParticipantId, initData) {
  const query = new URLSearchParams({
    firstParticipantId: String(firstParticipantId),
    secondParticipantId: String(secondParticipantId),
  });

  return requestApi(
    `/api/rooms/${encodeURIComponent(roomId)}/excluded-pairs?${query}`,
    { method: "DELETE", initData },
  );
}

export async function getRoom(roomId, initData) {
  const response = await requestApi(
    `/api/rooms/${encodeURIComponent(roomId)}`,
    { initData },
  );
  const room = await response.json();
  if (!room || typeof room !== "object"
      || typeof room.title !== "string"
      || !Array.isArray(room.participants)
      || !room.me
      || typeof room.me.name !== "string"
      || !Array.isArray(room.me.wishes)
      || !(room.myTarget === null
        || (room.myTarget
          && typeof room.myTarget.name === "string"
          && Array.isArray(room.myTarget.wishes)))) {
    throw new Error("The server returned an unexpected room response.");
  }

  return room;
}
