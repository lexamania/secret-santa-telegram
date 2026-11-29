import { requestApi } from "./request.js";

export async function getRooms(initData) {
  const response = await requestApi("/api/rooms", { initData });
  const rooms = await response.json();
  if (!Array.isArray(rooms)) {
    throw new Error("The server returned an unexpected rooms response.");
  }

  return rooms;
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
