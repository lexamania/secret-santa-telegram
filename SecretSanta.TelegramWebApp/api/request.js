export class ApiError extends Error {
  constructor(status) {
    super(`API request failed with status ${status}.`);
    this.name = "ApiError";
    this.status = status;
  }
}

export async function requestApi(path, { initData, ...options } = {}) {
  const headers = new Headers(options.headers);
  if (initData) {
    headers.set("X-Telegram-Init-Data", initData);
  }

  const response = await fetch(path, {
    ...options,
    headers,
  });

  if (!response.ok) {
    throw new ApiError(response.status);
  }

  return response;
}
