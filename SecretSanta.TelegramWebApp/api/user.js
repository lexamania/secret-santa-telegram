import { requestApi } from "./request.js";

export async function registerSession(initData) {
  if (!initData) {
    return;
  }

  const response = await requestApi("/api/session", {
    method: "POST",
    initData,
  });
  return response.json();
}

export async function updateLanguage(initData, language) {
  await requestApi("/api/session/language", {
    method: "PUT",
    initData,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ language }),
  });
}

export async function addWish(roomId, initData, message, images) {
  const formData = new FormData();
  if (message) {
    formData.set("message", message);
  }
  for (const image of images) {
    formData.append("images", image);
  }

  await requestApi(
    `/api/rooms/${encodeURIComponent(roomId)}/me/wishes`,
    {
      method: "POST",
      initData,
      body: formData,
    },
  );
}

export async function removeWish(roomId, initData, wishIndex) {
  await requestApi(
    `/api/rooms/${encodeURIComponent(roomId)}/me/wishes/${wishIndex}`,
    {
      method: "DELETE",
      initData,
    },
  );
}

export async function getImage(fileId, initData) {
  const query = new URLSearchParams({ fileId });
  const response = await requestApi(`/api/session/image?${query}`, { initData });
  return response.blob();
}
