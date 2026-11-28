export class ApiError extends Error {
  constructor(status) {
    super(`API request failed with status ${status}.`);
    this.name = "ApiError";
    this.status = status;
  }
}

export async function getRooms(initData) {
  const headers = initData
    ? { "X-Telegram-Init-Data": initData }
    : {};
  const response = await fetch("/api/rooms", {
    headers,
  });

  if (!response.ok) {
    throw new ApiError(response.status);
  }

  const rooms = await response.json();
  if (!Array.isArray(rooms)) {
    throw new Error("The server returned an unexpected rooms response.");
  }

  return rooms;
}

export async function getRoom(roomId, initData) {
  const headers = initData
    ? { "X-Telegram-Init-Data": initData }
    : {};
  const response = await fetch(`/api/rooms/${encodeURIComponent(roomId)}`, {
    headers,
  });

  if (!response.ok) {
    throw new ApiError(response.status);
  }

  const room = await response.json();
  if (!room || typeof room !== "object"
      || typeof room.title !== "string"
      || !Array.isArray(room.participants)
      || !room.me
      || typeof room.me.name !== "string"
      || !Array.isArray(room.me.wishes)) {
    throw new Error("The server returned an unexpected room response.");
  }

  return room;
}

export async function addWish(roomId, initData, message, images) {
  const formData = new FormData();
  if (message) {
    formData.set("message", message);
  }
  for (const image of images) {
    formData.append("images", image);
  }

  const response = await fetch(
    `/api/rooms/${encodeURIComponent(roomId)}/me/wishes`,
    {
      method: "POST",
      headers: initData ? { "X-Telegram-Init-Data": initData } : {},
      body: formData,
    },
  );

  if (!response.ok) {
    throw new ApiError(response.status);
  }
}

export async function removeWish(roomId, initData, wishIndex) {
  const response = await fetch(
    `/api/rooms/${encodeURIComponent(roomId)}/me/wishes/${wishIndex}`,
    {
      method: "DELETE",
      headers: initData ? { "X-Telegram-Init-Data": initData } : {},
    },
  );

  if (!response.ok) {
    throw new ApiError(response.status);
  }
}

export async function getWishImage(roomId, wishIndex, imageIndex, initData) {
  const response = await fetch(
    `/api/rooms/${encodeURIComponent(roomId)}/me/wishes/${wishIndex}/images/${imageIndex}`,
    {
      headers: initData ? { "X-Telegram-Init-Data": initData } : {},
    },
  );

  if (!response.ok) {
    throw new ApiError(response.status);
  }

  return response.blob();
}

export async function getLocalization(language) {
  const query = new URLSearchParams({ language });
  const response = await fetch(`/api/localization?${query}`);

  if (!response.ok) {
    throw new ApiError(response.status);
  }

  const localization = await response.json();
  if (!localization || typeof localization !== "object"
      || typeof localization.language !== "string"
      || Object.values(localization).some(value => typeof value !== "string")) {
    throw new Error("The server returned an unexpected localization response.");
  }

  return localization;
}
